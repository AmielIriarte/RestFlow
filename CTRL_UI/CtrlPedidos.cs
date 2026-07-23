using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlPedidos
    {
        private readonly PedidoBLL _pedidoBLL;
        private readonly MesaBLL _mesaBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly ItemMenuBLL _itemMenuBLL;
        private readonly ReservaBLL _reservaBLL;
        private readonly UsuarioBE _usuarioAdmin;

        public CtrlPedidos()
            : this(SesionUsuario.UsuarioActual)
        {
        }

        public CtrlPedidos(UsuarioBE usuarioAdmin)
        {
            _pedidoBLL = new PedidoBLL();
            _mesaBLL = new MesaBLL();
            _clienteBLL = new ClienteBLL();
            _itemMenuBLL = new ItemMenuBLL();
            _reservaBLL = new ReservaBLL();
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
        }

        public void CrearPedido(PedidoBE pedido)
        {
            _pedidoBLL.CrearPedido(pedido, _usuarioAdmin.Id);
        }

        public PedidoBE ObtenerPorId(int pedidoId)
        {
            return _pedidoBLL.ObtenerPorId(pedidoId);
        }

        public List<PedidoBE> ObtenerTodos()
        {
            return _pedidoBLL.ObtenerTodos();
        }

        public List<PedidoBE> ObtenerActivos()
        {
            return _pedidoBLL.ObtenerActivos();
        }

        public List<MesaBE> ObtenerMesas()
        {
            _reservaBLL.SincronizarEstadosActualesMesas();
            return _mesaBLL.ObtenerDisponibles(1);
        }

        public List<ClienteBE> ObtenerClientes()
        {
            return _clienteBLL.ObtenerTodos();
        }

        public List<ItemMenuBE> ObtenerItemsMenu()
        {
            return _itemMenuBLL.ObtenerTodos();
        }

        public void CambiarEstado(int pedidoId, string nuevoEstado)
        {
            _pedidoBLL.ActualizarEstado(pedidoId, nuevoEstado, _usuarioAdmin.Id);
        }

        public decimal CalcularTotal(int pedidoId)
        {
            return _pedidoBLL.CalcularTotal(pedidoId);
        }

        public void Cancelar(int pedidoId)
        {
            _pedidoBLL.CancelarPedido(pedidoId, _usuarioAdmin.Id);
        }

        public void Completar(int pedidoId)
        {
            _pedidoBLL.CompletarPedido(pedidoId, _usuarioAdmin.Id);
        }

        public void Finalizar(int pedidoId)
        {
            _pedidoBLL.FinalizarPedido(pedidoId, _usuarioAdmin.Id);
        }

        public void Entregar(int pedidoId)
        {
            _pedidoBLL.EntregarPedido(pedidoId, _usuarioAdmin.Id);
        }
    }
}
