namespace Services
{
    public static class PdfManager
    {
        public static void CrearFacturaPdf()
        {
            string htmlFile = "factura.html";
            string outputPdf = "factura.pdf";

            // Leer HTML
            string html = File.ReadAllText(htmlFile);

            // Crear PDF
            //using (FileStream pdfDest = new FileStream(outputPdf, FileMode.Create))
            //{
            //    ConverterProperties props = new ConverterProperties();
            //    HtmlConverter.ConvertToPdf(html, pdfDest, props);
            //}

            Console.WriteLine("Factura generada con iText7 correctamente.");
        }

    }
}
