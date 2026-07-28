using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Services;

namespace BLL
{
    public class CsvExportadorService : ICsvExportadorService
    {
        public void Guardar(string ruta, IEnumerable<string[]> filas)
        {
            var contenido = new StringBuilder();

            foreach (var fila in filas)
                contenido.AppendLine(string.Join(";", fila.Select(Escapar)));

            File.WriteAllText(ruta, contenido.ToString(), Encoding.UTF8);
        }

        private static string Escapar(string valor)
        {
            if (string.IsNullOrEmpty(valor))
                return string.Empty;

            var limpio = valor.Replace("\r", " ").Replace("\n", " ");
            var requiereComillas = limpio.Contains(";") || limpio.Contains("\"");

            return requiereComillas
                ? $"\"{limpio.Replace("\"", "\"\"")}\""
                : limpio;
        }
    }
}
