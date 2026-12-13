using BE;
using Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Mapper
{
    public class BackupMPP
    {
        private readonly string _repoDir;
        private readonly string _backupDir;
        private readonly IDirectoryManager _directoryManager;

        public BackupMPP()
        {
            _directoryManager = new DirectoryManagerService();
            _repoDir = _directoryManager.ObtenerDirRepositorio();
            _backupDir = _directoryManager.ObtenerDirBackup();

            // Creo el directorio si no existe
            if (!Directory.Exists(_backupDir))
            {
                Directory.CreateDirectory(_backupDir);
            }
        }

        public BackupBE CrearBackup(out string rutaBackup, string nombreCarpetaBackup, string descripcion = "")
        {
            rutaBackup = Path.Combine(_backupDir, nombreCarpetaBackup);

            Directory.CreateDirectory(rutaBackup);

            // Obtengo todos los archivos XML del repositorio
            string[] archivosXml = Directory.GetFiles(_repoDir, "*.xml");
            if (archivosXml.Length == 0)
            {
                throw new Exception("No se encontraron archivos XML en el respositorio para respaldar");
            }

            // Copio cada archivo XML al directorio de backup
            foreach (string xmlFile in archivosXml)
            {
                string nombreArchivo = Path.GetFileName(xmlFile);
                string rutaDestino = Path.Combine(rutaBackup, nombreArchivo);
                File.Copy(xmlFile, rutaDestino, true);
            }

            // Creo un archivo de informacion del backup
            CrearArchivoInfoBackup(rutaBackup, descripcion, archivosXml);

            return new BackupBE
            {
                Id = nombreCarpetaBackup,
                Nombre = nombreCarpetaBackup,
                FechaCreacion = DateTime.Now,
                Descripcion = descripcion ?? string.Empty,
                CantidadArchivos = archivosXml.Length,
                TamanioTotal = archivosXml.Sum(f => new FileInfo(f).Length)
            };
        }

        private static void CrearArchivoInfoBackup(string rutaBackup, string descripcion, string[] archivosXml)
        {
            string nombreArchivoInfo = Path.Combine(rutaBackup, "backup_info.txt");
            string contenidoInfo = $"Backup creado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n" +
                              $"Descripcion: {descripcion}\n" +
                              $"Archivos respaldados: {archivosXml.Length}\n" +
                              "Archivos:\n";

            // Armo el contenido con la lista de archivos respaldados
            foreach (string archivo in archivosXml)
            {
                FileInfo info = new FileInfo(archivo);
                contenidoInfo += $" - {Path.GetFileName(archivo)} ({info.Length} bytes)\n";
            }

            File.WriteAllText(nombreArchivoInfo, contenidoInfo);
        }

        public List<BackupBE> ObtenerBackups()
        {
            List<BackupBE> backups = new List<BackupBE>();

            if (!Directory.Exists(_backupDir))
            {
                return backups;
            }

            // Recorro cada carpeta de backup y obtengo la info de cada uno
            foreach (string carpetaBackup in Directory.GetDirectories(_backupDir))
            {
                try
                {
                    // Obtengo la informacion de la carpeta de backup
                    string nombreCarpeta = Path.GetFileName(carpetaBackup);
                    DirectoryInfo infoCarpeta = new DirectoryInfo(carpetaBackup);
                    string[] archivosXml = Directory.GetFiles(carpetaBackup, "*.xml");
                    long tamanioTotal = archivosXml.Sum(f => new FileInfo(f).Length);
                    // Leo el archivo de informacion del backup si existe
                    string infoArchivos = Path.Combine(carpetaBackup, "backup_info.txt");
                    string infoContenido = File.Exists(infoArchivos) ? File.ReadAllText(infoArchivos) : string.Empty;

                    backups.Add(new BackupBE
                    {
                        Id = nombreCarpeta,
                        Nombre = nombreCarpeta,
                        FechaCreacion = infoCarpeta.CreationTime,
                        Descripcion = ExtraerDescripcion(infoContenido),
                        CantidadArchivos = archivosXml.Length,
                        TamanioTotal = tamanioTotal
                    });
                }
                catch (Exception)
                { // Continuo con el siguiente backup en caso de error
                    continue;
                }
            }

            return backups;
        }

        /// <summary>
        /// Extrae la descripcion del backup desde el contenido del archivo de info
        /// </summary>
        /// <param name="contenido"></param>
        /// <returns></returns>
        private static string ExtraerDescripcion(string contenido)
        {
            if (contenido == null) return string.Empty;

            string[] separador = new string[] { "\n" };
            foreach (string linea in (contenido).Split(separador, StringSplitOptions.None))
            {
                if (linea.StartsWith("Descripcion:", StringComparison.OrdinalIgnoreCase))
                {
                    return linea.Replace("Descripcion:", string.Empty).Trim();
                }
            }

            return string.Empty;
        }

        public string RestaurarBackup(string nombreBackup)
        {
            // Obtengo el directorio del backup a restaurar y valido que exista y tenga archivos XML
            string rutaBackup = Path.Combine(_backupDir, nombreBackup);

            if (!Directory.Exists(rutaBackup))
            {
                throw new Exception($"El backup '{nombreBackup}' no existe en el repositorio.");
            }

            // Valido que el backup a restaurar contenga archivos XML
            string[] archivosBackup = Directory.GetFiles(rutaBackup, "*.xml");
            if (archivosBackup.Length == 0)
            {
                throw new Exception("El backup no contiene archivos XML para restaurar.");
            }

            string[] archivosActuales = Directory.GetFiles(_repoDir, "*.xml");
            if (archivosActuales.Length != 0)
            {
                // Vacío todos los archivos
                foreach (string archivoActual in archivosActuales)
                {
                    File.Delete(archivoActual);
                }
            }

            foreach (string archivoBackup in archivosBackup)
            {
                string nombreArchivo = Path.GetFileName(archivoBackup);
                string archivoDestino = Path.Combine(_repoDir, nombreArchivo);
                File.Copy(archivoBackup, archivoDestino, true);
            }

            return rutaBackup;
        }

        public void EliminarBackup(string nombreBackup)
        {
            string rutaBackup = Path.Combine(_backupDir, nombreBackup);

            if (!Directory.Exists(rutaBackup))
            {
                throw new Exception($"El backup '{nombreBackup}' no existe");
            }

            Directory.Delete(rutaBackup, true);
        }
    }
}
