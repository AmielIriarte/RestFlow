using BE;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BLL
{
    public class PdfDocumentService : IPdfDocumentService
    {
        /// <summary>
        /// Exporta un documento PDF con el título y las líneas de contenido especificadas.
        /// </summary>
        /// <param name="ruta"></param>
        /// <param name="titulo"></param>
        /// <param name="lineas"></param>
        /// <param name="fuenteBase"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void ExportarPdf(string ruta, string titulo, IEnumerable<string> lineas, string fuenteBase = "Helvetica")
        {
            if (string.IsNullOrWhiteSpace(ruta))
                throw new InvalidOperationException("Ruta de PDF invalida.");

            // Aseguro que el directorio exista antes de crear el PDF
            string dir = Path.GetDirectoryName(ruta);
            if (!string.IsNullOrWhiteSpace(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // Normalizo el título y las líneas de contenido
            string tituloNormalizado = NormalizarLinea(titulo).Trim();
            List<string> lineasNormalizadas = (lineas ?? Enumerable.Empty<string>()).Select(NormalizarLinea).ToList();

            if (lineasNormalizadas.Count == 0)
            {
                lineasNormalizadas.Add(string.Empty);
            }

            // Creo el documento PDF
            using (FileStream fs = new FileStream(ruta, FileMode.Create, FileAccess.Write))
            {
                using (Document doc = new Document(PageSize.A4, 40f, 40f, 48f, 40f))
                {
                    PdfWriter.GetInstance(doc, fs);
                    doc.AddTitle(tituloNormalizado);
                    doc.Open();

                    Font titleFont = CrearFuente(fuenteBase, 15f, Font.BOLD);
                    Font contentFont = CrearFuente(fuenteBase, 9.5f, Font.NORMAL);

                    doc.Add(new Paragraph(string.IsNullOrWhiteSpace(tituloNormalizado) ? "Documento" : tituloNormalizado, titleFont)
                    {
                        SpacingAfter = 14f
                    });

                    foreach (string line in lineasNormalizadas)
                    {
                        doc.Add(new Paragraph(string.IsNullOrEmpty(line) ? " " : line, contentFont)
                        {
                            Leading = 12f,
                            SpacingAfter = 0f
                        });
                    }

                    doc.Close();
                }
            }
        }

        private static Font CrearFuente(string fuenteBase, float size, int style)
        {   // Crea una fuente de iTextSharp usando: nombre de la fuente base, tamaño y estilo
            return new Font(MapearFontFamily(fuenteBase), size, style, BaseColor.BLACK);
        }

        private static Font.FontFamily MapearFontFamily(string fuenteBase)
        {   // Mapeo de nombres de fuentes a FontFamily de iTextSharp
            switch ((fuenteBase ?? string.Empty).Trim().ToLowerInvariant())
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

        private static string NormalizarLinea(string value)
        {   // Reemplazo retorno de carro por espacios, saltos de línea y elimino espacios al final
            return (value ?? string.Empty).Replace("\r", " ").Replace("\n", " ").TrimEnd();
        }

        /// <summary>
        /// Crea un separador de línea para el PDF.
        /// </summary>
        /// <returns>Una cadena con 74 guiones.</returns>
        public string SeparadorLineasPdf()
        {
            return new string('-', 74);
        }

        public string FormatearValor(decimal valor, int ancho = 12)
        {
            return ("$" + valor.ToString("N2")).PadLeft(ancho);
        }

        /// <summary>
        /// Acorta una línea específica para el PDF.
        /// </summary>
        /// <param name="valor">El valor a acortar.</param>
        /// <param name="largoMaximo">El largo máximo permitido.</param>
        /// <returns>El valor acortado o un guion si es nulo o vacío.</returns>
        public string AcortarLineaPdf(string valor, int largoMaximo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return "-";

            valor = valor.Trim();
            if (valor.Length <= largoMaximo)
            {
                return valor;
            }
            else
            {
                return valor.Substring(0, largoMaximo - 3) + "...";
            }
        }
    }
}
