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

        public PedidoBLL()
        {
            _pedidoMPP = new PedidoMPP();
            _bitacoraBLL = new BitacoraBLL();
        }

        public void CrearPedido(PedidoBE pedido, int usuarioId)
        {
            if (pedido.Detalles == null || pedido.Detalles.Count == 0)
                throw new InvalidOperationException("El pedido debe tener al menos un item.");

            pedido.FechaHora = DateTime.Now;
            pedido.Estado = "Pendiente";
            _pedidoMPP.Crear(pedido);
            _bitacoraBLL.RegistrarAlta(usuarioId, "Pedido", $"Pedido #{pedido.Id} creado");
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
            _bitacoraBLL.RegistrarModificacion(usuarioId, "Pedido", $"Pedido #{pedidoId} cambió a {nuevoEstado}");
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
    }
}
