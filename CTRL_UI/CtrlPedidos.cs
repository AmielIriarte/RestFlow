using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CTRL_UI
{
    public class CtrlPedidos
    {
        private readonly PedidoBLL _pedidoBLL;
        private readonly MesaBLL _mesaBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly ItemMenuBLL _itemMenuBLL;
        private readonly ReservaBLL _reservaBLL;
        private readonly UsuarioBE _usuarioLogueado;

        public CtrlPedidos()
        {
            _pedidoBLL = new PedidoBLL();
            _mesaBLL = new MesaBLL();
            _clienteBLL = new ClienteBLL();
            _itemMenuBLL = new ItemMenuBLL();
            _reservaBLL = new ReservaBLL();
            _usuarioLogueado = SesionUsuario.UsuarioActual;
        }

        public void CrearPedido(PedidoBE pedido)
        {
            _pedidoBLL.CrearPedido(pedido, _usuarioLogueado.Id);
        }

        public List<PedidoBE> ObtenerActivos()
        {
            return _pedidoBLL.ObtenerActivos();
        }

        public List<PedidoBE> ObtenerPedidosEnCocina()
        {
            return _pedidoBLL.ObtenerActivos().Where(p => p.Estado == PedidoBE.EstadoPendiente
                    || p.Estado == PedidoBE.EstadoEnPreparacion
                    || PedidoBLL.EsFinalizado(p.Estado))
                .OrderBy(p => p.FechaHora)
                .ToList();
        }

        public List<MesaBE> ObtenerMesasDisponibles()
        {   // Sincroniza los estados de las mesas antes de obtenerlas
            _reservaBLL.SincronizarEstadosActualesMesas();
            return _mesaBLL.ObtenerDisponibles();
        }

        public List<ClienteBE> ObtenerClientes()
        {
            return _clienteBLL.ObtenerTodos();
        }

        public List<ItemMenuBE> ObtenerItemsMenu()
        {
            return _itemMenuBLL.ObtenerTodos();
        }

        /// <summary>
        /// Clona un objeto DescuentoBE para evitar referencias al objeto original
        /// </summary>
        /// <param name="descuento"></param>
        /// <returns></returns>
        public DescuentoBE ClonarDescuento(DescuentoBE descuento)
        {
            if (descuento == null)
                return null;

            return new DescuentoBE
            {
                Id = descuento.Id,
                Condicion = descuento.Condicion,
                Valor = descuento.Valor,
                FechaDesde = descuento.FechaDesde,
                FechaHasta = descuento.FechaHasta
            };
        }

        public decimal CalcularTotal(PedidoBE pedido)
        {
            return (decimal)(pedido.Detalles?.Sum(d => d.PrecioTotal) ?? 0);
        }

        public bool TryParseMonto(string texto, out decimal monto)
        {
            return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out monto)
                || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out monto);
        }

        public void CambiarEstado(int pedidoId, string nuevoEstado)
        {
            _pedidoBLL.ActualizarEstado(pedidoId, nuevoEstado, _usuarioLogueado.Id);
        }

        public void Cancelar(int pedidoId)
        {
            _pedidoBLL.CancelarPedido(pedidoId, _usuarioLogueado.Id);
        }

        public void Finalizar(int pedidoId)
        {
            _pedidoBLL.FinalizarPedido(pedidoId, _usuarioLogueado.Id);
        }

        public void Entregar(int pedidoId)
        {
            _pedidoBLL.EntregarPedido(pedidoId, _usuarioLogueado.Id);
        }
    }
}
