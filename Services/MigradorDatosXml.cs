using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Services
{
    public static class MigradorDatosXml
    {
        private static readonly object Sincronizacion = new object();
        private static bool _migracionCompletada;
        private static readonly IReadOnlyDictionary<string, string> NombresAnteriores =
            new Dictionary<string, string>
            {
                ["BEDetalleFactura"] = "DetalleFacturaBE",
                ["BEDetallePedido"] = "DetallePedidoBE",
                ["BEDetalleOrdenCompra"] = "DetalleOrdenCompraBE"
            };

        public static void NormalizarNombresEntidades()
        {
            lock (Sincronizacion)
            {
                if (_migracionCompletada)
                    return;

                var directorio = DirectoryManager.getDataDirectory();
                Directory.CreateDirectory(directorio);
                SembrarArchivosInicialesSiNoExisten(directorio);

                MigrarArchivoProveedor(directorio);

                foreach (var archivo in Directory.GetFiles(directorio, "*.xml", SearchOption.TopDirectoryOnly))
                    ReemplazarNombresEnArchivo(archivo);

                _migracionCompletada = true;
            }
        }

        private static void SembrarArchivosInicialesSiNoExisten(string directorioDatos)
        {
            var directorioSemilla = Path.Combine(DirectoryManager.getRootDirectory(), "seed_data");
            if (!Directory.Exists(directorioSemilla))
                return;

            foreach (var archivoSemilla in Directory.GetFiles(directorioSemilla, "*.xml", SearchOption.TopDirectoryOnly))
            {
                var destino = Path.Combine(directorioDatos, Path.GetFileName(archivoSemilla));
                if (File.Exists(destino))
                    continue;

                File.Copy(archivoSemilla, destino, false);
            }
        }

        private static void MigrarArchivoProveedor(string directorio)
        {
            var anterior = Path.Combine(directorio, "BEProveedor.xml");
            var actual = Path.Combine(directorio, "ProveedorBE.xml");

            if (!File.Exists(anterior) || File.Exists(actual))
                return;

            var contenido = File.ReadAllText(anterior)
                .Replace("BEProveedors", "ProveedorBEs")
                .Replace("BEProveedor", "ProveedorBE");

            File.WriteAllText(actual, contenido, new UTF8Encoding(false));
            File.Move(anterior, ObtenerRutaLegadoDisponible(anterior));
        }

        private static void ReemplazarNombresEnArchivo(string archivo)
        {
            var contenido = File.ReadAllText(archivo);
            var actualizado = contenido;

            foreach (var nombre in NombresAnteriores)
                actualizado = actualizado.Replace(nombre.Key, nombre.Value);

            if (string.Equals(contenido, actualizado, StringComparison.Ordinal))
                return;

            var temporal = archivo + ".migration.tmp";
            var respaldo = archivo + $".{DateTime.Now:yyyyMMddHHmmssfff}.migration.bak";
            File.WriteAllText(temporal, actualizado, new UTF8Encoding(false));
            File.Copy(archivo, respaldo, false);
            File.Copy(temporal, archivo, true);
            File.Delete(temporal);
        }

        private static string ObtenerRutaLegadoDisponible(string archivo)
        {
            var ruta = archivo + ".legacy";
            return File.Exists(ruta)
                ? archivo + $".{DateTime.Now:yyyyMMddHHmmssfff}.legacy"
                : ruta;
        }
    }
}
