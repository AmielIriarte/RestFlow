using System.Collections.Generic;

namespace Services
{
    public interface IPdfDocumentService
    {
        public void ExportarPdf(string path, string title, IEnumerable<string> lines, string baseFont = "Helvetica");
        public string SeparadorLineasPdf();
        public string FormatearValor(decimal valor, int ancho = 12);
        public string AcortarLineaPdf(string valor, int largoMaximo);
    }
}
