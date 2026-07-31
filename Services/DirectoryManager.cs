using System;
using System.Configuration;
using System.IO;

namespace Services
{
    /// <summary>
    /// Clase para gestionar directorios y rutas de archivos en la aplicación
    /// </summary>
    public static class DirectoryManager
    {
        private readonly static string desarrollo = ConfigurationManager.AppSettings["Desarrollo"];
        /// <summary>
        /// Obtiene el directorio raíz de la aplicación.
        /// </summary>
        public static string ObtenerDirRaiz()
        {
            // Determino el directorio raíz dependiendo si estoy en desarrollo o producción
            string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            if (desarrollo == "true")
            {   // Si estoy en desarrollo, subo 4 carpetas
                // (ya que estoy en la ruta "RestFlow\UI\bin\Debug\net48" o parecida)
                string rootDirectory = Path.Combine(currentDirectory, "..", "..", "..", "..");
                string fullRootDirectory = Path.GetFullPath(rootDirectory);

                if (File.Exists(Path.Combine(fullRootDirectory, "RestFlow.sln")))
                    return fullRootDirectory;
            }
            return currentDirectory;
        }

        public static string ObtenerDirRepositorio()
        {   // Directorio de datos
            return Path.Combine(ObtenerDirRaiz(), "data");
        }
        public static string ObtenerDirBackup()
        {   // Directorio de backups
            return Path.Combine(ObtenerDirRepositorio(), "backups");
        }

        public static string ObtenerDirDatosEjemplo()
        {   // Directorio de datos de ejemplo
            return Path.Combine(ObtenerDirRaiz(), "sample_data");
        }
    }
}
