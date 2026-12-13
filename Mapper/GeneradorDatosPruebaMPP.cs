using Services;
using System;
using System.Collections.Generic;
using System.IO;

namespace Mapper
{
    public class GeneradorDatosPruebaMPP
    {
        private IDirectoryManager _directoryManager;
        private static readonly string[] ArchivosDatosPrueba =
        {
            "ClienteBE.xml",
            "FacturaBE.xml",
            "InsumoBE.xml",
            "ItemMenuBE.xml",
            "MesaBE.xml",
            "OrdenCompraBE.xml",
            "PedidoBE.xml",
            "ProveedorBE.xml",
            "RecetaBE.xml",
            "ReservaBE.xml"
        };

        public GeneradorDatosPruebaMPP() 
        {
            _directoryManager = new DirectoryManagerService();
        }

        public void LimpiarArchivosXml()
        {
            string repoDir = _directoryManager.ObtenerDirRepositorio();
            Directory.CreateDirectory(repoDir);

            foreach (string nombreArchivo in ArchivosDatosPrueba)
            {
                string rutaArchivo = Path.Combine(repoDir, nombreArchivo);
                if (File.Exists(rutaArchivo))
                {
                    File.Delete(rutaArchivo);
                }
            }
        }

        public void GuardarXml<T>(List<T> items) where T : class
        {
            XmlRepoService<T> repo = new XmlRepoService<T>();
            repo.GuardarTodos(items ?? new List<T>());
        }
    }
}
