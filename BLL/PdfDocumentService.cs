using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Services;

namespace BLL
{
    public class PdfDocumentService : IPdfDocumentService
    {
        public void ExportarPdf(string path, string title, IEnumerable<string> lines, string baseFont = "Helvetica")
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new InvalidOperationException("Ruta de PDF invalida.");

            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            var normalizedTitle = NormalizeLine(title).Trim();
            var normalizedLines = (lines ?? Enumerable.Empty<string>())
                .Select(NormalizeLine)
                .ToList();

            if (normalizedLines.Count == 0)
                normalizedLines.Add(string.Empty);

            using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (var document = new Document(PageSize.A4, 40f, 40f, 48f, 40f))
            {
                PdfWriter.GetInstance(document, stream);
                document.AddTitle(normalizedTitle);
                document.Open();

                var titleFont = CreateFont(baseFont, 15f, Font.BOLD);
                var contentFont = CreateFont(baseFont, 9.5f, Font.NORMAL);

                document.Add(new Paragraph(string.IsNullOrWhiteSpace(normalizedTitle) ? "Documento" : normalizedTitle, titleFont)
                {
                    SpacingAfter = 14f
                });

                foreach (var line in normalizedLines)
                {
                    document.Add(new Paragraph(string.IsNullOrEmpty(line) ? " " : line, contentFont)
                    {
                        Leading = 12f,
                        SpacingAfter = 0f
                    });
                }

                document.Close();
            }
        }

        private static Font CreateFont(string baseFont, float size, int style)
        {
            return new Font(MapFontFamily(baseFont), size, style, BaseColor.BLACK);
        }

        private static Font.FontFamily MapFontFamily(string baseFont)
        {
            switch ((baseFont ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "courier":
                case "courier new":
                    return Font.FontFamily.COURIER;
                case "times":
                case "times new roman":
                case "times-roman":
                    return Font.FontFamily.TIMES_ROMAN;
                default:
                    return Font.FontFamily.HELVETICA;
            }
        }

        private static string NormalizeLine(string value)
        {
            return (value ?? string.Empty)
                .Replace("\r", " ")
                .Replace("\n", " ")
                .TrimEnd();
        }
    }
}
