using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public static class DirectoryManager
    {
        private readonly static string desarrollo = ConfigurationManager.AppSettings["Desarrollo"];
        public static string getRootDirectory()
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

        public static string getDataDirectory()
        {
            return Path.Combine(getRootDirectory(), "data");
        }
        public static string getBackupsDirectory()
        {
            return Path.Combine(getDataDirectory(), "backups");
        }
    }
}
