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

        public PedidoBLL()
        {
            _pedidoMPP = new PedidoMPP();
            _bitacoraBLL = new BitacoraBLL();
            _mesaBLL = new MesaBLL();
        }

        public void CrearPedido(PedidoBE pedido, int usuarioId)
        {
            ValidarPedido(pedido);
            PrepararDetalles(pedido);

            pedido.FechaHora = DateTime.Now;
            pedido.Estado = "Pendiente";
            _pedidoMPP.Crear(pedido);

            if (pedido.Mesa?.Id > 0)
                _mesaBLL.ActualizarEstado(pedido.Mesa.Id, "Ocupada");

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
                .Where(p => p.Estado != "Completado" && p.Estado != "Cancelado")
                .ToList();
        }

        public void ActualizarEstado(int pedidoId, string nuevoEstado, int usuarioId)
        {
            var pedido = _pedidoMPP.ObtenerPorId(pedidoId);
            if (pedido == null)
                throw new InvalidOperationException("Pedido no encontrado.");

            pedido.Estado = nuevoEstado;
            _pedidoMPP.Actualizar(pedido);

            if ((nuevoEstado == "Completado" || nuevoEstado == "Cancelado") && pedido.Mesa?.Id > 0)
                _mesaBLL.ActualizarEstado(pedido.Mesa.Id, "Libre");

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
            ActualizarEstado(pedidoId, "Cancelado", usuarioId);
        }

        public void CompletarPedido(int pedidoId, int usuarioId)
        {
            ActualizarEstado(pedidoId, "Completado", usuarioId);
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
    }
}
