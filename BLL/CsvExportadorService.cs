using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Services;

namespace BLL
{
    /// <summary>
    /// Exportador de datos a formato CSV
    /// </summary>
    public class CsvExportadorService : ICsvExportadorService
    {
        public void Guardar(string ruta, IEnumerable<string[]> filas)
        {
            var contenido = new StringBuilder();

            foreach (var fila in filas)
            {   // Escapo cada valor de la fila y los uno con punto y coma
                contenido.AppendLine(string.Join(";", fila.Select(EscaparValor)));
            }
            // Escribo el contenido en el archivo usando UTF-8
            File.WriteAllText(ruta, contenido.ToString(), Encoding.UTF8);
        }

        /// <summary>
        /// Escapa un valor para que sea compatible con el formato CSV, reemplazando saltos de línea y comillas según sea necesario
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        private static string EscaparValor(string valor)
        {
            if (string.IsNullOrEmpty(valor))
            {
                return string.Empty;
            }

            var limpio = valor.Replace("\r", " ").Replace("\n", " ");
            var requiereComillas = limpio.Contains(";") || limpio.Contains("\"");
            if (requiereComillas)
            {
                return $"\"{limpio.Replace("\"", "\"\"")}\"";
            }
            return limpio;
        }
    }
}
