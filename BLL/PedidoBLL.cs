using BE;
using Mapper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using static iTextSharp.text.pdf.AcroFields;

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
            var mozo = UsuarioBLL.CrearReferencia(pedido.Mozo);
            // Si el pedido no tiene mozo asignado, se asigna el usuario que está creando el pedido como mozo
            if (mozo != null)
            {
                pedido.Mozo = UsuarioBLL.CrearReferencia(pedido.Mozo);
            } else
            {
                pedido.Mozo = UsuarioBLL.CrearReferencia(_usuarioMPP.ObtenerPorId(usuarioId));
            }
            ValidarPedidoConRecetas(pedido);
            PrepararDetalles(pedido);
            ValidarMesaDisponible(pedido);

            pedido.FechaHora = DateTime.Now;
            pedido.Estado = PedidoBE.EstadoPendiente;
            _pedidoMPP.Crear(pedido);

            // Si el pedido tiene una mesa asignada, se asigna el mozo a la mesa
            if (pedido.Mesa?.Id > 0)
            {
                _mesaBLL.AsignarMozo(pedido.Mesa.Id, pedido.Mozo, usuarioId);
            }

            _clienteBLL.SincronizarHistorial(pedido.Cliente?.Id ?? 0);
        }

        private void ValidarMesaDisponible(PedidoBE pedido)
        {
            if (pedido.Mesa?.Id <= 0)
                return;

            var mesa = _mesaBLL.ObtenerPorId(pedido.Mesa.Id);
            // Validar que la mesa esté habilitada y libre
            if (mesa == null || !mesa.Habilitada)
            {
                throw new InvalidOperationException("La mesa seleccionada no está habilitada.");
            }
            // Validar que la mesa esté libre
            if (!string.Equals(mesa.Estado, MesaBE.EstadoLibre, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("La mesa seleccionada no está libre.");
            }

            // Validar que la mesa no tenga un pedido activo
            var tienePedidoActivo = _pedidoMPP.ObtenerTodos().Any(p => p.Mesa?.Id == mesa.Id
                && !EsEntregado(p.Estado)
                && !string.Equals(p.Estado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase));
            if (tienePedidoActivo)
            {
                throw new InvalidOperationException("La mesa ya tiene un pedido activo.");
            }
        }

        public List<PedidoBE> ObtenerTodos()
        {
            return _pedidoMPP.ObtenerTodos();
        }

        public List<PedidoBE> ObtenerActivos()
        {
            return _pedidoMPP.ObtenerTodos()
                .Where(p => !EsEntregado(p.Estado) && p.Estado != PedidoBE.EstadoCancelado).ToList();
        }

        public void ActualizarEstado(int pedidoId, string nuevoEstado, int usuarioId)
        {
            var pedido = _pedidoMPP.ObtenerPorId(pedidoId);
            if (pedido == null)
                throw new InvalidOperationException("Pedido no encontrado.");

            // Normalizo los estados
            if (nuevoEstado == PedidoBE.EstadoListo)
                nuevoEstado = PedidoBE.EstadoFinalizado;
            if (nuevoEstado == PedidoBE.EstadoCompletado)
                nuevoEstado = PedidoBE.EstadoEntregado;

            // Valido la transición de estado
            ValidarTransicion(pedido.Estado, nuevoEstado);

            // Si el pedido pasa a un estado finalizado o entregado, se descuenta el stock de los insumos automáticamente
            var finalizaPedido = EsFinalizado(nuevoEstado) || EsEntregado(nuevoEstado);
            if (finalizaPedido && !pedido.StockDescontado)
            {
                ValidarPedidoConRecetas(pedido);
                DescontarStockPorPedido(pedido, usuarioId);
                pedido.StockDescontado = true;
                pedido.FechaFinalizacion = DateTime.Now;
            }

            // Si el pedido pasa a un estado entregado, se registra la fecha de entrega
            if (EsEntregado(nuevoEstado))
                pedido.FechaEntrega = DateTime.Now;

            // Actualizo el estado del pedido
            pedido.Estado = nuevoEstado;
            _pedidoMPP.Actualizar(pedido);

            // Si el pedido se cancela y tiene una mesa asignada, se libera la mesa si no hay otros pedidos activos para esa mesa
            if (string.Equals(nuevoEstado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase)
                && pedido.Mesa?.Id > 0)
            {
                this.LiberarMesaCancelada(pedido, usuarioId);
            }

            // Sincronizo el historial del cliente
            _clienteBLL.SincronizarHistorial(pedido.Cliente?.Id ?? 0);
        }

        public void CancelarPedido(int pedidoId, int usuarioId)
        {
            ActualizarEstado(pedidoId, PedidoBE.EstadoCancelado, usuarioId);
        }

        public void FinalizarPedido(int pedidoId, int usuarioId)
        {
            ActualizarEstado(pedidoId, PedidoBE.EstadoFinalizado, usuarioId);
        }

        public void EntregarPedido(int pedidoId, int usuarioId)
        {
            ActualizarEstado(pedidoId, PedidoBE.EstadoEntregado, usuarioId);
        }

        /// <summary>
        /// Libera la mesa relacionada a un pedido cancelado si no hay otros pedidos activos para esa mesa
        /// </summary>
        /// <param name="pedido"></param>
        /// <param name="usuarioId"></param>
        private void LiberarMesaCancelada(PedidoBE pedido, int usuarioId)
        {
            var tieneOtroPedidoActivo = _pedidoMPP.ObtenerTodos().Any(p => p.Id != pedido.Id
                && p.Mesa?.Id == pedido.Mesa.Id
                && !EsEntregado(p.Estado)
                && !string.Equals(p.Estado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase));
            if (!tieneOtroPedidoActivo)
                _mesaBLL.ActualizarEstado(pedido.Mesa, MesaBE.EstadoLibre);
        }

        private static void ValidarPedido(PedidoBE pedido)
        {
            if (pedido == null)
            {
                throw new InvalidOperationException("Pedido invalido.");
            }

            if (pedido.Detalles == null || pedido.Detalles.Count == 0)
            {
                throw new InvalidOperationException("El pedido debe tener al menos un item.");
            }

            if (pedido.Mesa?.Id > 0 && (pedido.Mozo == null || pedido.Mozo.Id <= 0))
            {
                throw new InvalidOperationException("El pedido con mesa debe tener un mozo asignado.");
            }
        }

        /// <summary>
        /// Valida si la transición de estado de un pedido es válida
        /// </summary>
        /// <param name="estadoActual"></param>
        /// <param name="nuevoEstado"></param>
        /// <exception cref="InvalidOperationException"></exception>
        private static void ValidarTransicion(string estadoActual, string nuevoEstado)
        {
            if (string.Equals(estadoActual, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("No se puede modificar un pedido cancelado.");
            }

            if (EsEntregado(estadoActual))
            {
                throw new InvalidOperationException("El pedido ya fue entregado.");
            }

            // Si el nuevo estado es "Cancelado", se permite la transición desde cualquier estado
            if (string.Equals(nuevoEstado, PedidoBE.EstadoCancelado, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Si el nuevo estado es "En Preparación", solo se permite la transición desde "Pendiente"
            if (string.Equals(nuevoEstado, PedidoBE.EstadoEnPreparacion, StringComparison.OrdinalIgnoreCase)
                && string.Equals(estadoActual, PedidoBE.EstadoPendiente, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Si el nuevo estado es "Finalizado", solo se permite la transición desde "En Preparación"
            if (EsFinalizado(nuevoEstado)
                && string.Equals(estadoActual, PedidoBE.EstadoEnPreparacion, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Si el nuevo estado es "Entregado", solo se permite la transición desde "Finalizado"
            if (EsEntregado(nuevoEstado) && EsFinalizado(estadoActual))
            {
                return;
            }

            // Si no complió ninguna de las condiciones anteriores, lanzo excepción
            throw new InvalidOperationException($"Transición de estado inválida: {estadoActual} -> {nuevoEstado}.");
        }

        private static void PrepararDetalles(PedidoBE pedido)
        {   // Recorro los detalles del pedido, calculando el precio total y el tiempo estimado total de cada uno
            for (var i = 0; i < pedido.Detalles.Count; i++)
            {
                var detalle = pedido.Detalles[i];
                if (detalle.Item == null || string.IsNullOrWhiteSpace(detalle.Item.Nombre))
                {
                    throw new InvalidOperationException("Cada detalle debe tener un item.");
                }

                if (detalle.Cantidad <= 0)
                {
                    throw new InvalidOperationException("La cantidad debe ser mayor a 0.");
                }

                // Asigno Id al detalle
                if (detalle.Id == 0)
                {
                    detalle.Id = i + 1;
                } else
                {
                    detalle.Id = detalle.Id;
                }
                detalle.PrecioTotal = detalle.Item.Precio * detalle.Cantidad;
                detalle.TiempoEstimadoTotal = detalle.Item.TiempoPreparacion * detalle.Cantidad;
            }
        }

        /// <summary>
        /// Valida que cada item del pedido tenga una receta cargada, ya que va a ser necesario para descontar el stock de insumos
        /// </summary>
        /// <param name="pedido"></param>
        /// <exception cref="InvalidOperationException"></exception>
        private void ValidarPedidoConRecetas(PedidoBE pedido)
        {
            // Recorro los detalles del pedido
            foreach (var detalle in pedido.Detalles ?? new List<DetallePedidoBE>())
            {
                if (detalle.Item == null)
                {
                    throw new InvalidOperationException("Cada detalle debe tener un item.");
                }

                // Valido que cada item del pedido tenga una receta cargada
                ItemMenuBE item = detalle.Item;
                if (item == null)
                {
                    throw new InvalidOperationException("Item invalido.");
                }

                var receta = _recetaBLL.ObtenerPorItem(item);
                if (receta?.Detalles == null || receta.Detalles.Count == 0)
                {
                    throw new InvalidOperationException(
                        $"El item '{item.Nombre}' debe tener una receta cargada.");
                }
            }
        }

        private void DescontarStockPorPedido(PedidoBE pedido, int usuarioId)
        {
            // Obtengo todos los insumos actuales
            var insumos = _insumoBLL.ObtenerTodos();
            if (insumos.Count == 0 || pedido.Detalles == null)
                return;

            // Calculo los consumos de insumos por receta
            var consumos = CalcularConsumosPorReceta(pedido, insumos, out var detallesSinReceta);

            // Agrupo los consumos por insumo y sumo las cantidades
            consumos = consumos.GroupBy(c => c.Insumo.Id).Select(
                g => new ConsumoInsumo(g.First().Insumo, g.Sum(c => c.Cantidad))).Where(
                c => c.Cantidad > 0).ToList();

            // Valido que haya stock suficiente para todos los consumos
            foreach (var c in consumos)
            {
                if (c.Insumo.StockActual < c.Cantidad)
                {
                    throw new InvalidOperationException(
                        $"Stock insuficiente de {c.Insumo.Nombre}. Disponible: {c.Insumo.StockActual} {c.Insumo.UnidadMedida}.");
                }
            }
            // Descuento el stock de los insumos
            foreach (var c in consumos)
            {
                _insumoBLL.ReducirStock(c.Insumo.Id, c.Cantidad, usuarioId);
            }
        }

        private List<ConsumoInsumo> CalcularConsumosPorReceta(PedidoBE pedido, List<InsumoBE> insumos, out List<DetallePedidoBE> detallesSinReceta)
        {
            var consumos = new List<ConsumoInsumo>();
            detallesSinReceta = new List<DetallePedidoBE>();

            // Recorro los detalles del pedido y busco la receta correspondiente a cada item
            List<DetallePedidoBE> detalles = pedido.Detalles ?? new List<DetallePedidoBE>();
            foreach (DetallePedidoBE d in detalles)
            {
                var receta = _recetaBLL.ObtenerPorItem(d.Item);
                // Si no hay receta o no tiene detalles, agrego el detalle a la lista de detalles sin receta
                if (receta?.Detalles == null || receta.Detalles.Count == 0)
                {
                    detallesSinReceta.Add(d);
                    continue;
                }
                // Si hay receta, calculo el consumo de insumos según la receta y la cantidad del detalle
                var cantidadPedido = Math.Max(1, d.Cantidad);
                foreach (var detalleReceta in receta.Detalles)
                {
                    var insumo = BuscarInsumoActual(insumos, detalleReceta.Insumo);
                    // Si el insumo no existe en la lista de insumos actuales, no se descuenta stock
                    if (insumo != null)
                    {
                        consumos.Add(new ConsumoInsumo(insumo, detalleReceta.Cantidad * cantidadPedido));
                    }
                }
            }

            return consumos;
        }

        private static InsumoBE BuscarInsumoActual(List<InsumoBE> insumos, InsumoBE insumoReceta)
        {
            if (insumoReceta == null) return null;

            var insumoActual = insumos.FirstOrDefault(i => i.Id == insumoReceta.Id);
            // Si no se encuentra por Id, busco por nombre (ignorando mayúsculas y minúsculas)
            if (insumoActual != null) return insumoActual;
            return insumos.FirstOrDefault(i => string.Equals(i.Nombre, insumoReceta.Nombre, StringComparison.OrdinalIgnoreCase));
        }
    }
}
