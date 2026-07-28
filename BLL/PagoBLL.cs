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

        public void GenerarPdfRecibo(int facturaId, int pagoId, string ruta, int usuarioId)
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
                SeparadorLineasPdf(),
                $"Recibo: {factura.Numero}-{pago.Id:000}     Factura: {factura.Numero}",
                $"Fecha: {pago.Fecha:dd/MM/yyyy HH:mm}     Estado factura: {_facturaBLL.ObtenerEstadoPago(factura)}",
                string.Empty,
                SeparadorLineasPdf(),
                "DATOS DEL CLIENTE",
                SeparadorLineasPdf(),
                $"Nombre: {factura.Cliente?.Nombre ?? "Consumidor final"}",
                $"Telefono: {factura.Cliente?.Telefono ?? "-"}",
                $"Email: {factura.Cliente?.Email ?? "-"}",
                string.Empty,
                SeparadorLineasPdf(),
                "DATOS DEL PAGO",
                SeparadorLineasPdf(),
                $"Metodo: {pago.MetodoPago?.Nombre ?? "No informado"}",
                $"Registrado por: {pago.UsuarioCobrador?.Nombre ?? "-"}",
                $"{"Monto recibido:",40}    {FormatearImporte(ObtenerMontoRecibido(pago))}",
                $"{"Monto aplicado:",40}    {FormatearImporte(pago.Monto)}",
                $"{"Cambio:",40}            {FormatearImporte(pago.Cambio)}",
                $"{"Saldo pendiente:",40}   {FormatearImporte(_facturaBLL.CalcularSaldoPendiente(factura))}",
                SeparadorLineasPdf(),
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
                throw new InvalidOperationException("Pago o factura no encontrados.");
        }

        private static string SeparadorLineasPdf()
        {
            return new string('-', 74);
        }

        private static string FormatearImporte(decimal importe, int ancho = 12)
        {
            return ("$" + importe.ToString("N2")).PadLeft(ancho);
        }
    }
}
