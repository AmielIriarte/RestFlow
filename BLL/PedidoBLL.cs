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
        private readonly UsuarioMPP _usuarioMPP;
        private readonly MesaBLL _mesaBLL;
        private readonly InsumoBLL _insumoBLL;
        private readonly RecetaBLL _recetaBLL;
        private readonly ClienteBLL _clienteBLL;

        public PedidoBLL()
        {
            _pedidoMPP = new PedidoMPP();
            _usuarioMPP = new UsuarioMPP();
            _mesaBLL = new MesaBLL();
            _insumoBLL = new InsumoBLL();
            _recetaBLL = new RecetaBLL();
            _clienteBLL = new ClienteBLL();
        }

        public static bool EsFinalizado(string estado)
        {
            return string.Equals(estado, PedidoBE.EstadoFinalizado, StringComparison.OrdinalIgnoreCase)
                || string.Equals(estado, PedidoBE.EstadoListo, StringComparison.OrdinalIgnoreCase);
        }

        public static bool EsEntregado(string estado)
        {
            return string.Equals(estado, PedidoBE.EstadoEntregado, StringComparison.OrdinalIgnoreCase)
                || string.Equals(estado, PedidoBE.EstadoCompletado, StringComparison.OrdinalIgnoreCase);
        }

        public void CrearPedido(PedidoBE pedido, int usuarioId)
        {
            pedido.Mozo = UsuarioBLL.CrearReferencia(pedido.Mozo) ?? CrearReferenciaUsuario(usuarioId);
            ValidarPedido(pedido);
            PrepararDetalles(pedido);
            ValidarMesaDisponible(pedido);

            pedido.FechaHora = DateTime.Now;
            pedido.Estado = PedidoBE.EstadoPendiente;
            _pedidoMPP.Crear(pedido);

            if (pedido.Mesa?.Id > 0)
                _mesaBLL.AsignarMozo(pedido.Mesa.Id, pedido.Mozo, usuarioId);

            _clienteBLL.SincronizarHistorial(pedido.Cliente?.Id ?? 0);
        }

        private void ValidarMesaDisponible(PedidoBE pedido)
        {
            if (pedido.Mesa?.Id <= 0)
                return;

            var mesa = _mesaBLL.ObtenerPorId(pedido.Mesa.Id);
            if (mesa == null || !mesa.Habilitada)
                throw new InvalidOperationException("La mesa seleccionada no está habilitada.");
            if (!string.Equals(mesa.Estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La mesa seleccionada no está libre.");

            var tienePedidoActivo = _pedidoMPP.ObtenerTodos().Any(p => p.Mesa?.Id == mesa.Id
                && !EsEntregado(p.Estado)
                && !string.Equals(p.Estado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase));
            if (tienePedidoActivo)
                throw new InvalidOperationException("La mesa ya tiene un pedido activo.");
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
                .Where(p => !EsEntregado(p.Estado)
                    && p.Estado != PedidoBE.EstadoCancelado)
                .ToList();
        }

        public void ActualizarEstado(int pedidoId, string nuevoEstado, int usuarioId)
        {
            var pedido = _pedidoMPP.ObtenerPorId(pedidoId);
            if (pedido == null)
                throw new InvalidOperationException("Pedido no encontrado.");

            if (nuevoEstado == PedidoBE.EstadoListo)
                nuevoEstado = PedidoBE.EstadoFinalizado;
            if (nuevoEstado == PedidoBE.EstadoCompletado)
                nuevoEstado = PedidoBE.EstadoEntregado;

            ValidarTransicion(pedido.Estado, nuevoEstado);

            var finalizaPedido = EsFinalizado(nuevoEstado) || EsEntregado(nuevoEstado);
            if (finalizaPedido && !pedido.StockDescontado)
            {
                DescontarStockPorPedido(pedido, usuarioId);
                pedido.StockDescontado = true;
                pedido.FechaFinalizacion = DateTime.Now;
            }

            if (EsEntregado(nuevoEstado))
                pedido.FechaEntrega = DateTime.Now;

            pedido.Estado = nuevoEstado;
            _pedidoMPP.Actualizar(pedido);

            if (string.Equals(nuevoEstado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase)
                && pedido.Mesa?.Id > 0)
                LiberarMesaCancelada(pedido, usuarioId);

            _clienteBLL.SincronizarHistorial(pedido.Cliente?.Id ?? 0);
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
            EntregarPedido(pedidoId, usuarioId);
        }

        public void FinalizarPedido(int pedidoId, int usuarioId)
        {
            ActualizarEstado(pedidoId, PedidoBE.EstadoFinalizado, usuarioId);
        }

        public void EntregarPedido(int pedidoId, int usuarioId)
        {
            ActualizarEstado(pedidoId, PedidoBE.EstadoEntregado, usuarioId);
        }

        private void LiberarMesaCancelada(PedidoBE pedido, int usuarioId)
        {
            var tieneOtroPedidoActivo = _pedidoMPP.ObtenerTodos().Any(p => p.Id != pedido.Id
                && p.Mesa?.Id == pedido.Mesa.Id
                && !EsEntregado(p.Estado)
                && !string.Equals(p.Estado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase));
            if (!tieneOtroPedidoActivo)
                _mesaBLL.ActualizarEstado(pedido.Mesa.Id, MesaBE.EstadoLibre, usuarioId);
        }

        private static void ValidarPedido(PedidoBE pedido)
        {
            if (pedido == null)
                throw new InvalidOperationException("Pedido invalido.");

            if (pedido.Detalles == null || pedido.Detalles.Count == 0)
                throw new InvalidOperationException("El pedido debe tener al menos un item.");

            if (pedido.Mesa?.Id > 0 && (pedido.Mozo == null || pedido.Mozo.Id <= 0))
                throw new InvalidOperationException("El pedido con mesa debe tener un mozo asignado.");
        }

        private static void ValidarTransicion(string estadoActual, string nuevoEstado)
        {
            if (string.Equals(estadoActual, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("No se puede modificar un pedido cancelado.");
            if (EsEntregado(estadoActual))
                throw new InvalidOperationException("El pedido ya fue entregado.");

            if (string.Equals(nuevoEstado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase))
                return;
            if (string.Equals(nuevoEstado, PedidoBE.EstadoEnPreparacion, StringComparison.OrdinalIgnoreCase)
                && string.Equals(estadoActual, PedidoBE.EstadoPendiente, StringComparison.OrdinalIgnoreCase))
                return;
            if (EsFinalizado(nuevoEstado)
                && string.Equals(estadoActual, PedidoBE.EstadoEnPreparacion, StringComparison.OrdinalIgnoreCase))
                return;
            if (EsEntregado(nuevoEstado) && EsFinalizado(estadoActual))
                return;

            throw new InvalidOperationException($"Transición de estado inválida: {estadoActual} -> {nuevoEstado}.");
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

        private UsuarioBE CrearReferenciaUsuario(int usuarioId)
        {
            return UsuarioBLL.CrearReferencia(_usuarioMPP.ObtenerPorId(usuarioId));
        }
    }
}
