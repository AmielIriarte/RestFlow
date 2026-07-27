using System;
using System.Configuration;
using System.IO;

namespace Services
{
    public static class DirectoryManager
    {
        private readonly static string desarrollo = ConfigurationManager.AppSettings["Desarrollo"];
        public static string ObtenerDirRaiz()
        {
            // Determino el directorio raíz dependiendo si estoy en desarrollo o producción
            string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            if (desarrollo == "true")
            {
                string rootDirectory = Path.Combine(currentDirectory, "..", "..", "..", "..");
                string fullRootDirectory = Path.GetFullPath(rootDirectory);

                if (File.Exists(Path.Combine(fullRootDirectory, "RestFlow.sln")))
                    return fullRootDirectory;
            }

            return currentDirectory;
        }

        public static string ObtenerDirRepositorio()
        {
            return Path.Combine(ObtenerDirRaiz(), "data");
        }
        public static string ObtenerDirBackup()
        {
            return Path.Combine(ObtenerDirRepositorio(), "backups");
        }
    }
}
