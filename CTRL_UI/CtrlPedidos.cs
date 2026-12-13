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
            _usuarioLogueado = CtrlSesionUsuario.UsuarioActual;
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
            List<ClienteBE> clientes = _clienteBLL.ObtenerTodos();
            if (!clientes.Any())
            {
                clientes.Add(new ClienteBE { Id = 0, Nombre = "Consumidor Final"});
            }
            return clientes;
        }

        public List<ItemMenuBE> ObtenerItemsMenu()
        {
            List<ItemMenuBE> itemsMenu = _itemMenuBLL.ObtenerTodos();
            if (!itemsMenu.Any())
            {
                itemsMenu.Add(new ItemMenuBE { Id = 0, Nombre = "Sin items cargados"});
            }
            return itemsMenu;
        }

        /// <summary>
        /// Clona un objeto DescuentoBE para evitar referencias al objeto original
        /// </summary>
        /// <param name="descuento"></param>
        /// <returns></returns>
        public DescuentoBE ClonarDescuento(DescuentoBE descuento)
        {
            if (descuento == null)
            {
                return null;
            }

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

        public bool EsFinalizado(PedidoBE pedido)
        {
            if (pedido == null) return false;
            return PedidoBLL.EsFinalizado(pedido.Estado);
        }

        public void CambiarEstado(int pedidoId, string nuevoEstado)
        {
            _pedidoBLL.ActualizarEstado(pedidoId, nuevoEstado);
        }

        public void Cancelar(int pedidoId)
        {
            _pedidoBLL.CancelarPedido(pedidoId);
        }

        public void Finalizar(int pedidoId)
        {
            _pedidoBLL.FinalizarPedido(pedidoId);
        }

        public void Entregar(int pedidoId)
        {
            _pedidoBLL.EntregarPedido(pedidoId);
        }
    }
}
