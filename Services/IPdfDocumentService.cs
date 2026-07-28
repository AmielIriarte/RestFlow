using System.Collections.Generic;

namespace Services
{
    public interface IPdfDocumentService
    {
        public void ExportarPdf(string path, string title, IEnumerable<string> lines, string baseFont = "Helvetica");
    }
}
