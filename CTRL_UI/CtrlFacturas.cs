using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlFacturas
    {
        private readonly FacturaBLL _facturaBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly UsuarioBE _usuarioAdmin;

        public CtrlFacturas(UsuarioBE usuarioAdmin)
        {
            _facturaBLL = new FacturaBLL();
            _clienteBLL = new ClienteBLL();
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
        }

        public void GenerarFactura(FacturaBE factura)
        {
            _facturaBLL.GenerarFactura(factura, _usuarioAdmin.Id);
        }

        public FacturaBE ObtenerPorId(int facturaId)
        {
            return _facturaBLL.ObtenerPorId(facturaId);
        }

        public List<FacturaBE> ObtenerTodas()
        {
            return _facturaBLL.ObtenerTodas();
        }

        public List<ClienteBE> ObtenerClientes()
        {
            return _clienteBLL.ObtenerTodos();
        }

        public List<FacturaBE> ObtenerActivas()
        {
            return _facturaBLL.ObtenerActivas();
        }

        public List<FacturaBE> ObtenerPendientesDePago()
        {
            return _facturaBLL.ObtenerPendientesDePago();
        }

        public decimal CalcularTotalPagado(FacturaBE factura)
        {
            return _facturaBLL.CalcularTotalPagado(factura);
        }

        public decimal CalcularSaldoPendiente(FacturaBE factura)
        {
            return _facturaBLL.CalcularSaldoPendiente(factura);
        }

        public string ObtenerEstadoPago(FacturaBE factura)
        {
            return _facturaBLL.ObtenerEstadoPago(factura);
        }

        public PagoBE RegistrarPago(int facturaId, MetodoPagoBE metodoPago, decimal montoRecibido)
        {
            return _facturaBLL.RegistrarPago(facturaId, metodoPago, montoRecibido, _usuarioAdmin.Id);
        }

        public void MarcarPagada(int facturaId)
        {
            _facturaBLL.MarcarPagada(facturaId, _usuarioAdmin.Id);
        }

        public void Cancelar(int facturaId)
        {
            _facturaBLL.CancelarFactura(facturaId, _usuarioAdmin.Id);
        }

        public decimal ObtenerTotalPendiente()
        {
            return _facturaBLL.CalcularTotalPendiente();
        }
    }
}
