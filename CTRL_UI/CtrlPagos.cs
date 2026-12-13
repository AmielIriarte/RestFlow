using BE;
using BLL;
using iTextSharp.text.pdf.codec.wmf;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CTRL_UI
{
    public class CtrlPagos
    {
        private readonly FacturaBLL _facturaBLL = new FacturaBLL();
        private readonly ClienteBLL _clienteBLL = new ClienteBLL();
        private readonly MetodoPagoBLL _metodoPagoBLL = new MetodoPagoBLL();
        private readonly PagoBLL _pagoBLL = new PagoBLL();
        private readonly UsuarioBE _usuarioLogueado;
        // Atributos temporales para optimizar la obtención de datos
        private List<ClienteBE> _clientesTemp;
        private List<FacturaBE> _facturasTemp;
        private List<FacturaBE> _facturasActivasTemp;
        private List<MetodoPagoBE> _metodosPagoTemp;

        public CtrlPagos()
        {
            _usuarioLogueado = CtrlSesionUsuario.UsuarioActual;
        }

        public FacturaBE ObtenerFacturasPorId(FacturaBE factura)
        {
            if (factura == null)
            {
                throw new Exception("Seleccione una factura.");
            }

            return _facturaBLL.ObtenerPorId(factura.Id);
        }

        public void GenerarPdfRecibo(int facturaId, int pagoId, string ruta)
        {
            _pagoBLL.GenerarPdfRecibo(facturaId, pagoId, ruta);
        }

        public List<FacturaBE> ObtenerFacturasPendientesDePago()
        {
            return ObtenerFacturasActivas().Where(
                f => _facturaBLL.CalcularSaldoPendiente(f) > 0).ToList();
        }

        public List<ClienteBE> CargarComboboxClientes()
        {
            if (_clientesTemp == null)
            {
                _clientesTemp = new List<ClienteBE>() { new ClienteBE { Id = 0, Nombre = "Todos los clientes" } };
                _clientesTemp.AddRange(_clienteBLL.ObtenerTodos());
            }

            return _clientesTemp;
        }

        /// <summary>
        /// Obtiene el historial de pagos realizados en un rango de fechas, opcionalmente filtrando por cliente.
        /// </summary>
        /// <param name="desde"></param>
        /// <param name="hasta"></param>
        /// <param name="clienteId"></param>
        /// <returns></returns>
        public List<PagoHistorialDTO> ObtenerHistorialPagos(DateTime desde, DateTime hasta, int clienteId = 0)
        {
            DateTime inicio = desde.Date;
            DateTime fin = hasta.Date.AddDays(1).AddTicks(-1);

            return ObtenerFacturas().SelectMany(
                f => (f.Pagos ?? new List<PagoBE>()).Select(p => new PagoHistorialDTO
                {
                    PagoId = p.Id,
                    FacturaId = f.Id,
                    ClienteId = f.Cliente?.Id ?? 0,
                    Factura = f.Numero,
                    Cliente = f.Cliente?.Nombre ?? "Consumidor final",
                    Metodo = p.MetodoPago?.Nombre ?? "Sin especificar",
                    Monto = p.Monto,
                    Recibido = p.MontoRecibido,
                    FechaPago = p.Fecha,
                    FechaFactura = f.Fecha,
                    EstadoFactura = _facturaBLL.ObtenerEstadoPago(f),
                    RegistradoPor = p.UsuarioCobrador?.Nombre ?? f.UsuarioFacturador?.Nombre ?? string.Empty,
                    Comprobante = p.Comprobante?.Detalle ?? string.Empty
                })).Where(p => (clienteId <= 0 || p.ClienteId == clienteId) &&
                (p.FechaPago >= inicio && p.FechaPago <= fin)).OrderByDescending(p => p.FechaPago).ToList();
        }

        public List<MetodoPagoBE> ObtenerMetodosPago()
        {
            if (_metodosPagoTemp == null)
            {
                _metodosPagoTemp = _metodoPagoBLL.ObtenerTodos();
            }

            return _metodosPagoTemp;
        }

        public decimal CalcularTotalPagado(FacturaBE factura)
        {
            return _facturaBLL.CalcularTotalPagado(factura);
        }

        public decimal CalcularSaldoPendiente(FacturaBE factura)
        {
            return _facturaBLL.CalcularSaldoPendiente(factura);
        }

        public string ObtenerEstadoPagoDeFactura(FacturaBE factura)
        {   // Obtengo el estado de pago de la factura (Pendiente, Parcial, Pagada o Cancelada)
            return _facturaBLL.ObtenerEstadoPago(factura);
        }

        public PagoBE RegistrarPago(FacturaBE factura, MetodoPagoBE metodoPago, decimal montoRecibido)
        {
            if (factura == null)
            {
                throw new Exception("Seleccione una factura.");
            }

            PagoBE pago = _facturaBLL.RegistrarPago(factura.Id, metodoPago, montoRecibido, _usuarioLogueado.Id);

            _facturasTemp = null;
            _facturasActivasTemp = null;
            return pago;
        }

        public string ConstruirResumenRecibo(FacturaBE factura, PagoBE pago, bool pdfGenerado)
        {
            return _pagoBLL.ConstruirResumenRecibo(factura, pago, pdfGenerado);
        }

        public void ValidarMonto(string texto, out decimal monto)
        {
            bool validado = decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out monto)
                || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out monto);

            if (!(validado))
            {
                throw new Exception("Monto invalido.");
            }

            if (monto <= 0)
            {
                throw new Exception("Monto invalido.");
            }
        }

        private List<FacturaBE> ObtenerFacturas()
        {
            if (_facturasTemp == null)
                _facturasTemp = _facturaBLL.ObtenerTodas();

            return _facturasTemp;
        }

        private List<FacturaBE> ObtenerFacturasActivas()
        {
            if (_facturasActivasTemp == null)
                _facturasActivasTemp = _facturaBLL.ObtenerActivas();

            return _facturasActivasTemp;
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
        public decimal Recibido { get; set; }
        public DateTime FechaPago { get; set; }
        public DateTime FechaFactura { get; set; }
        public string EstadoFactura { get; set; }
        public string RegistradoPor { get; set; }
        public string Comprobante { get; set; }
    }
}
