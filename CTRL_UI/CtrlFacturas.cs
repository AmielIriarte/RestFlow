using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CTRL_UI
{
    public class CtrlFacturas
    {
        private readonly FacturaBLL _facturaBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly MetodoPagoBLL _metodoPagoBLL;
        private readonly PagoBLL _pagoBLL;
        private readonly UsuarioBE _usuarioAdmin;

        public CtrlFacturas()
            : this(SesionUsuario.UsuarioActual)
        {
        }

        public CtrlFacturas(UsuarioBE usuarioAdmin)
        {
            _facturaBLL = new FacturaBLL();
            _clienteBLL = new ClienteBLL();
            _metodoPagoBLL = new MetodoPagoBLL();
            _pagoBLL = new PagoBLL();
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

        public void GenerarPdf(int facturaId, string ruta)
        {
            _facturaBLL.GenerarPdfFactura(facturaId, ruta, _usuarioAdmin.Id);
        }

        public void GenerarPdfRecibo(int facturaId, int pagoId, string ruta)
        {
            _pagoBLL.GenerarPdfRecibo(facturaId, pagoId, ruta, _usuarioAdmin.Id);
        }

        public List<ClienteBE> ObtenerClientes()
        {
            return _clienteBLL.ObtenerTodos();
        }

        public bool EsClienteFrecuente(ClienteBE cliente)
        {
            return _facturaBLL.EsClienteFrecuente(cliente);
        }

        public decimal CalcularDescuentoClienteFrecuente(ClienteBE cliente, decimal montoBase)
        {
            return _facturaBLL.CalcularDescuentoClienteFrecuente(cliente, montoBase);
        }

        public bool EsDescuentoVigente(DescuentoBE descuento, DateTime fecha)
        {
            return ItemMenuBLL.EsDescuentoVigente(descuento, fecha);
        }

        public List<PedidoBE> ObtenerPedidosFacturables()
        {
            return _facturaBLL.ObtenerPedidosFacturables();
        }

        public List<FacturaBE> ObtenerPendientesDePago()
        {
            return _facturaBLL.ObtenerPendientesDePago();
        }

        public List<PagoHistorialDTO> ObtenerHistorialPagos(DateTime desde, DateTime hasta, int clienteId = 0)
        {
            var inicio = desde.Date;
            var fin = hasta.Date.AddDays(1).AddTicks(-1);

            return _facturaBLL.ObtenerTodas()
                .SelectMany(f => (f.Pagos ?? new List<PagoBE>()).Select(p => new PagoHistorialDTO
                {
                    PagoId = p.Id,
                    FacturaId = f.Id,
                    ClienteId = f.Cliente?.Id ?? 0,
                    Factura = f.Numero,
                    Cliente = f.Cliente?.Nombre ?? "Consumidor final",
                    Metodo = p.MetodoPago?.Nombre ?? "Sin especificar",
                    Monto = p.Monto,
                    FechaPago = p.Fecha,
                    FechaFactura = f.Fecha,
                    EstadoFactura = _facturaBLL.ObtenerEstadoPago(f),
                    RegistradoPor = p.UsuarioCobrador?.Nombre ?? f.UsuarioFacturador?.Nombre ?? string.Empty,
                    Comprobante = p.Comprobante?.Detalle ?? string.Empty
                }))
                .Where(p => clienteId <= 0 || p.ClienteId == clienteId)
                .Where(p => p.FechaPago >= inicio && p.FechaPago <= fin)
                .OrderByDescending(p => p.FechaPago)
                .ToList();
        }

        public List<MetodoPagoBE> ObtenerMetodosPago()
        {
            return _metodoPagoBLL.ObtenerTodos();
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

        public PagoBE RegistrarPago(int facturaId, int metodoPagoId, decimal montoRecibido)
        {
            var metodoPago = _metodoPagoBLL.ObtenerPorId(metodoPagoId);
            return _facturaBLL.RegistrarPago(facturaId, metodoPago, montoRecibido, _usuarioAdmin.Id);
        }

        public string ConstruirResumenRecibo(FacturaBE factura, PagoBE pago, bool pdfGenerado)
        {
            return _pagoBLL.ConstruirResumenRecibo(factura, pago, pdfGenerado);
        }

        public bool TryParseMonto(string texto, out decimal monto)
        {
            return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out monto)
                || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out monto);
        }
    }

    public class PagoHistorialDTO
    {
        public int PagoId { get; set; }
        public int FacturaId { get; set; }
        public int ClienteId { get; set; }
        public string Factura { get; set; }
        public string Cliente { get; set; }
        public string Metodo { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
        public DateTime FechaFactura { get; set; }
        public string EstadoFactura { get; set; }
        public string RegistradoPor { get; set; }
        public string Comprobante { get; set; }
    }
}
