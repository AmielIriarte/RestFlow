using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CTRL_UI
{
    public class CtrlPagos
    {
        private readonly FacturaBLL _facturaBLL;
        private readonly ClienteBLL _clienteBLL;
        private readonly MetodoPagoBLL _metodoPagoBLL;
        private readonly PagoBLL _pagoBLL;
        private readonly UsuarioBE _usuarioAdmin;
        private List<ClienteBE> _clientesCache;
        private List<FacturaBE> _facturasCache;
        private List<FacturaBE> _facturasActivasCache;
        private List<MetodoPagoBE> _metodosPagoCache;

        public CtrlPagos()
            : this(SesionUsuario.UsuarioActual)
        {
        }

        public CtrlPagos(UsuarioBE usuarioAdmin)
        {
            _facturaBLL = new FacturaBLL();
            _clienteBLL = new ClienteBLL();
            _metodoPagoBLL = new MetodoPagoBLL();
            _pagoBLL = new PagoBLL();
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
        }

        public FacturaBE ObtenerPorId(int facturaId)
        {
            return _facturaBLL.ObtenerPorId(facturaId);
        }

        public void GenerarPdfRecibo(int facturaId, int pagoId, string ruta)
        {
            _pagoBLL.GenerarPdfRecibo(facturaId, pagoId, ruta, _usuarioAdmin.Id);
        }

        public List<ClienteBE> ObtenerClientes()
        {
            if (_clientesCache == null)
                _clientesCache = _clienteBLL.ObtenerTodos();

            return _clientesCache;
        }

        public List<FacturaBE> ObtenerPendientesDePago()
        {
            return ObtenerFacturasActivas()
                .Where(f => _facturaBLL.CalcularSaldoPendiente(f) > 0)
                .ToList();
        }

        public List<PagoHistorialDTO> ObtenerHistorialPagos(DateTime desde, DateTime hasta, int clienteId = 0)
        {
            var inicio = desde.Date;
            var fin = hasta.Date.AddDays(1).AddTicks(-1);

            return ObtenerFacturas()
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
            if (_metodosPagoCache == null)
                _metodosPagoCache = _metodoPagoBLL.ObtenerTodos();

            return _metodosPagoCache;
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
            var metodoPago = ObtenerMetodosPago().FirstOrDefault(m => m.Id == metodoPagoId)
                ?? _metodoPagoBLL.ObtenerPorId(metodoPagoId);
            var pago = _facturaBLL.RegistrarPago(facturaId, metodoPago, montoRecibido, _usuarioAdmin.Id);
            InvalidarCachesCobro();
            return pago;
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

        private List<FacturaBE> ObtenerFacturas()
        {
            if (_facturasCache == null)
                _facturasCache = _facturaBLL.ObtenerTodas();

            return _facturasCache;
        }

        private List<FacturaBE> ObtenerFacturasActivas()
        {
            if (_facturasActivasCache == null)
                _facturasActivasCache = _facturaBLL.ObtenerActivas();

            return _facturasActivasCache;
        }

        private void InvalidarCachesCobro()
        {
            _facturasCache = null;
            _facturasActivasCache = null;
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
