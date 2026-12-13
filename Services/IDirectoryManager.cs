using System;
using System.Configuration;
using System.IO;

namespace Services
{
    /// <summary>
    /// Clase para gestionar directorios y rutas de archivos en la aplicación
    /// </summary>
    public interface IDirectoryManager
    {
        public string ObtenerDirRaiz();
        public string ObtenerDirRepositorio();
        public string ObtenerDirBackup();
    }
}
