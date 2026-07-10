using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Services
{
    public static class SimplePdfDocument
    {
        private const int LinesPerPage = 42;

        public static void Save(string path, string title, IEnumerable<string> lines, string baseFont = "Helvetica")
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new InvalidOperationException("Ruta de PDF invalida.");

            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            var normalizedLines = (lines ?? Enumerable.Empty<string>())
                .Select(NormalizeLine)
                .ToList();

            if (normalizedLines.Count == 0)
                normalizedLines.Add(string.Empty);

            var pages = normalizedLines
                .Select((line, index) => new { line, index })
                .GroupBy(x => x.index / LinesPerPage)
                .Select(g => g.Select(x => x.line).ToList())
                .ToList();

            WritePdf(path, NormalizeLine(title), pages, string.IsNullOrWhiteSpace(baseFont) ? "Helvetica" : baseFont.Trim());
        }

        private static void WritePdf(string path, string title, List<List<string>> pages, string baseFont)
        {
            var objects = new List<string>();
            var kids = string.Join(" ", Enumerable.Range(0, pages.Count).Select(i => $"{4 + i * 2} 0 R"));

            objects.Add("<< /Type /Catalog /Pages 2 0 R >>");
            objects.Add($"<< /Type /Pages /Kids [{kids}] /Count {pages.Count} >>");
            objects.Add($"<< /Type /Font /Subtype /Type1 /BaseFont /{baseFont} /Encoding /WinAnsiEncoding >>");

            for (var i = 0; i < pages.Count; i++)
            {
                var pageObjectNumber = 4 + i * 2;
                var contentObjectNumber = pageObjectNumber + 1;
                var content = BuildContent(i == 0 ? title : $"{title} (cont.)", pages[i]);
                var contentLength = Encoding.GetEncoding(1252).GetByteCount(content);

                objects.Add($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 3 0 R >> >> /Contents {contentObjectNumber} 0 R >>");
                objects.Add($"<< /Length {contentLength} >>\nstream\n{content}\nendstream");
            }

            WriteObjects(path, objects);
        }

        private static string BuildContent(string title, List<string> lines)
        {
            var builder = new StringBuilder();
            builder.AppendLine("BT");
            builder.AppendLine("/F1 16 Tf");
            builder.AppendLine("50 800 Td");
            builder.AppendLine($"({Escape(title)}) Tj");
            builder.AppendLine("/F1 10 Tf");
            builder.AppendLine("0 -24 Td");

            foreach (var line in lines)
            {
                builder.AppendLine($"({Escape(line)}) Tj");
                builder.AppendLine("0 -14 Td");
            }

            builder.AppendLine("ET");
            return builder.ToString();
        }

        private static void WriteObjects(string path, List<string> objects)
        {
            var encoding = Encoding.GetEncoding(1252);
            var offsets = new List<int> { 0 };

            using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (var writer = new StreamWriter(stream, encoding))
            {
                writer.NewLine = "\n";
                writer.Write("%PDF-1.4\n");

                for (var i = 0; i < objects.Count; i++)
                {
                    writer.Flush();
                    offsets.Add((int)stream.Position);
                    writer.Write($"{i + 1} 0 obj\n");
                    writer.Write(objects[i]);
                    writer.Write("\nendobj\n");
                }

                writer.Flush();
                var xrefPosition = stream.Position;
                writer.Write($"xref\n0 {objects.Count + 1}\n");
                writer.Write("0000000000 65535 f \n");

                foreach (var offset in offsets.Skip(1))
                    writer.Write($"{offset:0000000000} 00000 n \n");

                writer.Write("trailer\n");
                writer.Write($"<< /Size {objects.Count + 1} /Root 1 0 R >>\n");
                writer.Write("startxref\n");
                writer.Write($"{xrefPosition}\n");
                writer.Write("%%EOF");
            }
        }

        private static string NormalizeLine(string value)
        {
            return (value ?? string.Empty)
                .Replace("\r", " ")
                .Replace("\n", " ")
                .Trim();
        }

        private static string Escape(string value)
        {
            return NormalizeLine(value)
                .Replace("\\", "\\\\")
                .Replace("(", "\\(")
                .Replace(")", "\\)");
        }
    }
}
