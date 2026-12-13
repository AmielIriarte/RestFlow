using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;
using Services;

namespace BLL
{
    public class PagoBLL
    {
        private readonly FacturaMPP _facturaMPP;
        private readonly FacturaBLL _facturaBLL;
        private readonly IPdfDocumentService _pdfDocument;

        public PagoBLL()
        {
            _facturaMPP = new FacturaMPP();
            _facturaBLL = new FacturaBLL();
            _pdfDocument = new PdfDocumentService();
        }

        public string ConstruirResumenRecibo(FacturaBE factura, PagoBE pago, bool pdfGenerado)
        {
            ValidarFacturaYPago(factura, pago);

            var lineas = new List<string>
            {
                "RECIBO DE PAGO",
                "========================================",
                $"Numero: {factura.Numero}",
                $"Cliente: {factura.Cliente?.Nombre ?? "N/A"}",
                $"Fecha: {pago.Fecha:dd/MM/yyyy HH:mm:ss}",
                $"Metodo: {pago.MetodoPago?.Nombre ?? "N/A"}",
                $"Registrado por: {pago.UsuarioCobrador?.Nombre ?? "N/A"}",
                $"Monto recibido: ${ObtenerMontoRecibido(pago):N2}",
                $"Monto aplicado: ${pago.Monto:N2}"
            };

            if (pago.Cambio > 0)
                lineas.Add($"Cambio: ${pago.Cambio:N2}");

            lineas.Add($"Saldo pendiente: ${_facturaBLL.CalcularSaldoPendiente(factura):N2}");
            lineas.Add("========================================");
            lineas.Add("Gracias por su pago.");

            if (pdfGenerado)
                lineas.Add("PDF generado correctamente.");

            return string.Join(Environment.NewLine, lineas);
        }

        public void GenerarPdfRecibo(int facturaId, int pagoId, string ruta)
        {
            var (factura, pago) = ObtenerFacturaYPago(facturaId, pagoId);
            _pdfDocument.ExportarPdf(ruta, $"Recibo {factura.Numero}-{pago.Id}", ConstruirLineasRecibo(factura, pago), "Courier");
        }

        private (FacturaBE factura, PagoBE pago) ObtenerFacturaYPago(int facturaId, int pagoId)
        {
            var factura = _facturaMPP.ObtenerPorId(facturaId);
            var pago = factura?.Pagos?.FirstOrDefault(p => p.Id == pagoId);
            ValidarFacturaYPago(factura, pago);
            return (factura, pago);
        }

        private List<string> ConstruirLineasRecibo(FacturaBE factura, PagoBE pago)
        {
            return new List<string>
            {
                string.Empty,
                "Razon Social: RESTFLOW",
                "Sistema de gestion gastronomica",
                _pdfDocument.SeparadorLineasPdf(),
                $"Recibo: {factura.Numero}-{pago.Id:000}     Factura: {factura.Numero}",
                $"Fecha: {pago.Fecha:dd/MM/yyyy HH:mm}     Estado factura: {_facturaBLL.ObtenerEstadoPago(factura)}",
                string.Empty,
                _pdfDocument.SeparadorLineasPdf(),
                "DATOS DEL CLIENTE",
                _pdfDocument.SeparadorLineasPdf(),
                $"Nombre: {factura.Cliente?.Nombre ?? "Consumidor final"}",
                $"Telefono: {factura.Cliente?.Telefono ?? "-"}",
                $"Email: {factura.Cliente?.Email ?? "-"}",
                string.Empty,
                _pdfDocument.SeparadorLineasPdf(),
                "DATOS DEL PAGO",
                _pdfDocument.SeparadorLineasPdf(),
                $"Metodo: {pago.MetodoPago?.Nombre ?? "No informado"}",
                $"Registrado por: {pago.UsuarioCobrador?.Nombre ?? "-"}",
                _pdfDocument.SeparadorLineasPdf(),
                $"{"Monto recibido:",58}  {_pdfDocument.FormatearValor(ObtenerMontoRecibido(pago))}",
                $"{"Monto aplicado:",58}  {_pdfDocument.FormatearValor(pago.Monto)}",
                $"{"Cambio:",58}  {_pdfDocument.FormatearValor(pago.Cambio)}",
                $"{"Saldo pendiente:",58}  {_pdfDocument.FormatearValor(_facturaBLL.CalcularSaldoPendiente(factura))}",
                _pdfDocument.SeparadorLineasPdf(),
                "Pago registrado correctamente."
            };
        }

        private static decimal ObtenerMontoRecibido(PagoBE pago)
        {
            return pago.MontoRecibido > 0 ? pago.MontoRecibido : pago.Monto;
        }

        private static void ValidarFacturaYPago(FacturaBE factura, PagoBE pago)
        {
            if (factura == null || pago == null)
            {
                throw new InvalidOperationException("Pago o factura no encontrados.");
            }
        }
    }
}
