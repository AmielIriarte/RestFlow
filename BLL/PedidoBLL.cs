using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class PedidoBLL
    {
        private readonly PedidoMPP _pedidoMPP;
        private readonly BitacoraBLL _bitacoraBLL;
        private readonly MesaBLL _mesaBLL;
        private readonly InsumoBLL _insumoBLL;
        private readonly RecetaBLL _recetaBLL;

        public PedidoBLL()
        {
            _pedidoMPP = new PedidoMPP();
            _bitacoraBLL = new BitacoraBLL();
            _mesaBLL = new MesaBLL();
            _insumoBLL = new InsumoBLL();
            _recetaBLL = new RecetaBLL();
        }

        public void CrearPedido(PedidoBE pedido, int usuarioId)
        {
            ValidarPedido(pedido);
            PrepararDetalles(pedido);

            pedido.FechaHora = DateTime.Now;
            pedido.Estado = PedidoBE.EstadoPendiente;
            _pedidoMPP.Crear(pedido);

            if (pedido.Mesa?.Id > 0)
                _mesaBLL.ActualizarEstado(pedido.Mesa.Id, MesaBE.EstadoOcupada);

            _bitacoraBLL.RegistrarAlta(usuarioId, "Pedido", $"Pedido Nro {pedido.Id} creado");
        }

        public PedidoBE ObtenerPorId(int pedidoId)
        {
            return _pedidoMPP.ObtenerPorId(pedidoId);
        }

        public List<PedidoBE> ObtenerTodos()
        {
            return _pedidoMPP.ObtenerTodos();
        }

        public List<PedidoBE> ObtenerActivos()
        {
            return _pedidoMPP.ObtenerTodos()
                .Where(p => p.Estado != PedidoBE.EstadoCompletado && p.Estado != PedidoBE.EstadoCancelado)
                .ToList();
        }

        public void ActualizarEstado(int pedidoId, string nuevoEstado, int usuarioId)
        {
            var pedido = _pedidoMPP.ObtenerPorId(pedidoId);
            if (pedido == null)
                throw new InvalidOperationException("Pedido no encontrado.");

            var completaPedido = nuevoEstado == PedidoBE.EstadoCompletado && pedido.Estado != PedidoBE.EstadoCompletado;
            if (completaPedido)
                DescontarStockPorPedido(pedido, usuarioId);

            pedido.Estado = nuevoEstado;
            _pedidoMPP.Actualizar(pedido);

            if ((nuevoEstado == PedidoBE.EstadoCompletado || nuevoEstado == PedidoBE.EstadoCancelado) && pedido.Mesa?.Id > 0)
                _mesaBLL.ActualizarEstado(pedido.Mesa.Id, MesaBE.EstadoLibre);

            _bitacoraBLL.RegistrarModificacion(usuarioId, "Pedido", $"Pedido Nro {pedidoId} cambio a {nuevoEstado}");
        }

        public decimal CalcularTotal(int pedidoId)
        {
            var pedido = _pedidoMPP.ObtenerPorId(pedidoId);
            if (pedido == null) return 0;

            return (decimal)pedido.Detalles.Sum(i => i.PrecioTotal);
        }

        public void CancelarPedido(int pedidoId, int usuarioId)
        {
            ActualizarEstado(pedidoId, PedidoBE.EstadoCancelado, usuarioId);
        }

        public void CompletarPedido(int pedidoId, int usuarioId)
        {
            ActualizarEstado(pedidoId, PedidoBE.EstadoCompletado, usuarioId);
        }

        private static void ValidarPedido(PedidoBE pedido)
        {
            if (pedido == null)
                throw new InvalidOperationException("Pedido invalido.");

            if (pedido.Detalles == null || pedido.Detalles.Count == 0)
                throw new InvalidOperationException("El pedido debe tener al menos un item.");
        }

        private static void PrepararDetalles(PedidoBE pedido)
        {
            for (var i = 0; i < pedido.Detalles.Count; i++)
            {
                var detalle = pedido.Detalles[i];
                if (detalle.Item == null || string.IsNullOrWhiteSpace(detalle.Item.Nombre))
                    throw new InvalidOperationException("Cada detalle debe tener un item.");

                if (detalle.Cantidad <= 0)
                    throw new InvalidOperationException("La cantidad debe ser mayor a 0.");

                detalle.Id = detalle.Id == 0 ? i + 1 : detalle.Id;
                detalle.PrecioTotal = detalle.Item.Precio * detalle.Cantidad;
                detalle.TiempoEstimadoTotal = detalle.Item.TiempoPreparacion * detalle.Cantidad;
                detalle.Pedido = null;
            }
        }

        private void DescontarStockPorPedido(PedidoBE pedido, int usuarioId)
        {
            var insumos = _insumoBLL.ObtenerTodos();
            if (insumos.Count == 0 || pedido.Detalles == null)
                return;

            var consumos = CalcularConsumosPorReceta(pedido, insumos, out var detallesSinReceta);
            consumos.AddRange(CalcularConsumosEstimados(detallesSinReceta, insumos));

            consumos = consumos
                .GroupBy(c => c.Insumo.Id)
                .Select(g => new ConsumoInsumo(g.First().Insumo, g.Sum(c => c.Cantidad)))
                .Where(c => c.Cantidad > 0)
                .ToList();

            foreach (var consumo in consumos)
            {
                if (consumo.Insumo.StockActual < consumo.Cantidad)
                    throw new InvalidOperationException($"Stock insuficiente de {consumo.Insumo.Nombre}. Disponible: {consumo.Insumo.StockActual} {consumo.Insumo.UnidadMedida}.");
            }

            foreach (var consumo in consumos)
                _insumoBLL.ReducirStock(consumo.Insumo.Id, consumo.Cantidad, usuarioId);

            if (consumos.Count > 0)
            {
                var detalle = string.Join(", ", consumos.Select(c => $"{c.Cantidad} {c.Insumo.UnidadMedida} de {c.Insumo.Nombre}"));
                _bitacoraBLL.RegistrarModificacion(usuarioId, "Stock", $"Pedido Nro {pedido.Id}: {detalle}");
            }
        }

        private List<ConsumoInsumo> CalcularConsumosPorReceta(PedidoBE pedido, List<InsumoBE> insumos, out List<DetallePedidoBE> detallesSinReceta)
        {
            var consumos = new List<ConsumoInsumo>();
            detallesSinReceta = new List<DetallePedidoBE>();

            foreach (var detalle in pedido.Detalles ?? new List<DetallePedidoBE>())
            {
                var receta = _recetaBLL.ObtenerPorItem(detalle.Item);
                if (receta?.Detalles == null || receta.Detalles.Count == 0)
                {
                    detallesSinReceta.Add(detalle);
                    continue;
                }

                var cantidadPedido = Math.Max(1, detalle.Cantidad);
                foreach (var detalleReceta in receta.Detalles)
                {
                    var insumo = BuscarInsumoActual(insumos, detalleReceta.Insumo);
                    if (insumo != null)
                        consumos.Add(new ConsumoInsumo(insumo, detalleReceta.Cantidad * cantidadPedido));
                }
            }

            return consumos;
        }

        private static InsumoBE BuscarInsumoActual(List<InsumoBE> insumos, InsumoBE insumoReceta)
        {
            if (insumoReceta == null)
                return null;

            return insumos.FirstOrDefault(i => i.Id == insumoReceta.Id)
                ?? insumos.FirstOrDefault(i => string.Equals(i.Nombre, insumoReceta.Nombre, StringComparison.OrdinalIgnoreCase));
        }

        private static List<ConsumoInsumo> CalcularConsumosEstimados(IEnumerable<DetallePedidoBE> detalles, List<InsumoBE> insumos)
        {
            var consumos = new List<ConsumoInsumo>();

            foreach (var detalle in detalles ?? new List<DetallePedidoBE>())
            {
                var item = detalle.Item?.Nombre ?? string.Empty;
                var cantidad = Math.Max(1, detalle.Cantidad);

                if (Contiene(item, "pizza"))
                {
                    AgregarConsumo(consumos, insumos, "Harina", cantidad);
                    AgregarConsumo(consumos, insumos, "Tomate", cantidad);
                    AgregarConsumo(consumos, insumos, "Queso", cantidad);
                    continue;
                }

                if (Contiene(item, "milanesa") || Contiene(item, "carne") || Contiene(item, "menu"))
                    AgregarConsumo(consumos, insumos, "Carne", cantidad);

                if (Contiene(item, "tomate") || Contiene(item, "ensalada"))
                    AgregarConsumo(consumos, insumos, "Tomate", cantidad);

                if (Contiene(item, "queso"))
                    AgregarConsumo(consumos, insumos, "Queso", cantidad);

                if (Contiene(item, "pasta") || Contiene(item, "raviol") || Contiene(item, "tallar"))
                {
                    AgregarConsumo(consumos, insumos, "Harina", cantidad);
                    AgregarConsumo(consumos, insumos, "Queso", cantidad);
                }
            }

            return consumos;
        }

        private static void AgregarConsumo(List<ConsumoInsumo> consumos, List<InsumoBE> insumos, string nombreInsumo, int cantidad)
        {
            var insumo = insumos.FirstOrDefault(i => Contiene(i.Nombre, nombreInsumo));
            if (insumo != null)
                consumos.Add(new ConsumoInsumo(insumo, cantidad));
        }

        private static bool Contiene(string texto, string valor)
        {
            return (texto ?? string.Empty).IndexOf(valor, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private class ConsumoInsumo
        {
            public ConsumoInsumo(InsumoBE insumo, int cantidad)
            {
                Insumo = insumo;
                Cantidad = cantidad;
            }

            public InsumoBE Insumo { get; }
            public int Cantidad { get; }
        }
    }
}
