using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Services
{
    /// <summary>
    /// Gestiona los backups de los archivos de datos XML
    /// </summary>
    public class BackupManager
    {
        private readonly string _dataDirectory;
        private readonly string _backupDirectory;
        private const string BACKUP_FOLDER_NAME = "backups";

        public BackupManager(string dataDirectory = "data")
        {
            _dataDirectory = dataDirectory;
            _backupDirectory = Path.Combine(dataDirectory, BACKUP_FOLDER_NAME);

            // Crear carpeta de backups si no existe
            if (!Directory.Exists(_backupDirectory))
            {
                Directory.CreateDirectory(_backupDirectory);
            }
        }

        /// <summary>
        /// Genera un backup de todos los archivos XML en la carpeta data
        /// </summary>
        public BackupInfo CrearBackup(string descripcion = "")
        {
            try
            {
                // Crear carpeta con timestamp
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string backupFolderName = $"backup_{timestamp}";
                string backupPath = Path.Combine(_backupDirectory, backupFolderName);

                Directory.CreateDirectory(backupPath);

                // Copiar todos los XML
                string[] xmlFiles = Directory.GetFiles(_dataDirectory, "*.xml");

                if (xmlFiles.Length == 0)
                {
                    throw new Exception("No se encontraron archivos XML para respaldar");
                }

                foreach (string xmlFile in xmlFiles)
                {
                    string fileName = Path.GetFileName(xmlFile);
                    string destFile = Path.Combine(backupPath, fileName);
                    File.Copy(xmlFile, destFile, true);
                }

                // Crear archivo de información del backup
                string infoFileName = Path.Combine(backupPath, "backup_info.txt");
                string infoContent = $"Backup creado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n" +
                                   $"Descripción: {descripcion}\n" +
                                   $"Archivos respaldados: {xmlFiles.Length}\n" +
                                   $"Archivos:\n";

                foreach (string file in xmlFiles)
                {
                    FileInfo fileInfo = new FileInfo(file);
                    infoContent += $"  - {Path.GetFileName(file)} ({fileInfo.Length} bytes)\n";
                }

                File.WriteAllText(infoFileName, infoContent);

                // Retornar información del backup
                return new BackupInfo
                {
                    Id = Guid.NewGuid().ToString(),
                    Nombre = backupFolderName,
                    Ruta = backupPath,
                    FechaCreacion = DateTime.Now,
                    Descripcion = descripcion,
                    CantidadArchivos = xmlFiles.Length,
                    TamanoTotal = xmlFiles.Sum(f => new FileInfo(f).Length)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear el backup: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Obtiene lista de todos los backups disponibles
        /// </summary>
        public List<BackupInfo> ObtenerBackups()
        {
            try
            {
                List<BackupInfo> backups = new List<BackupInfo>();

                if (!Directory.Exists(_backupDirectory))
                    return backups;

                string[] backupFolders = Directory.GetDirectories(_backupDirectory);

                foreach (string backupFolder in backupFolders.OrderByDescending(x => x))
                {
                    try
                    {
                        string folderName = Path.GetFileName(backupFolder);
                        DirectoryInfo dirInfo = new DirectoryInfo(backupFolder);

                        // Obtener información del archivo info
                        string infoFile = Path.Combine(backupFolder, "backup_info.txt");
                        string descripcion = "";
                        int cantidadArchivos = 0;
                        long tamanioTotal = 0;

                        if (File.Exists(infoFile))
                        {
                            string infoContent = File.ReadAllText(infoFile);
                            descripcion = ExtraerDescripcion(infoContent);
                            cantidadArchivos = ExtraerCantidadArchivos(infoContent);
                        }

                        // Calcular tamaño total
                        string[] xmlFiles = Directory.GetFiles(backupFolder, "*.xml");
                        tamanioTotal = xmlFiles.Sum(f => new FileInfo(f).Length);

                        backups.Add(new BackupInfo
                        {
                            Id = Guid.NewGuid().ToString(),
                            Nombre = folderName,
                            Ruta = backupFolder,
                            FechaCreacion = dirInfo.CreationTime,
                            Descripcion = descripcion,
                            CantidadArchivos = cantidadArchivos > 0 ? cantidadArchivos : xmlFiles.Length,
                            TamanoTotal = tamanioTotal
                        });
                    }
                    catch
                    {
                        // Continuar con siguiente backup si hay error
                        continue;
                    }
                }

                return backups;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener backups: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Obtiene un backup específico por su nombre
        /// </summary>
        public BackupInfo ObtenerBackupPorNombre(string nombreBackup)
        {
            string backupPath = Path.Combine(_backupDirectory, nombreBackup);

            if (!Directory.Exists(backupPath))
                throw new Exception($"El backup '{nombreBackup}' no existe");

            DirectoryInfo dirInfo = new DirectoryInfo(backupPath);
            string[] xmlFiles = Directory.GetFiles(backupPath, "*.xml");

            return new BackupInfo
            {
                Nombre = nombreBackup,
                Ruta = backupPath,
                FechaCreacion = dirInfo.CreationTime,
                CantidadArchivos = xmlFiles.Length,
                TamanoTotal = xmlFiles.Sum(f => new FileInfo(f).Length)
            };
        }

        /// <summary>
        /// Restaura un backup completo
        /// </summary>
        public void RestaurarBackup(string nombreBackup)
        {
            try
            {
                string backupPath = Path.Combine(_backupDirectory, nombreBackup);

                if (!Directory.Exists(backupPath))
                    throw new Exception($"El backup '{nombreBackup}' no existe");

                // Obtener archivos XML del backup
                string[] backupFiles = Directory.GetFiles(backupPath, "*.xml");

                if (backupFiles.Length == 0)
                    throw new Exception("El backup no contiene archivos XML para restaurar");

                // Crear backup de los datos actuales antes de restaurar
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string preRestoreBackup = $"pre_restore_{timestamp}";
                string preRestorePath = Path.Combine(_backupDirectory, preRestoreBackup);
                Directory.CreateDirectory(preRestorePath);

                // Backup de los datos actuales
                string[] currentFiles = Directory.GetFiles(_dataDirectory, "*.xml");
                foreach (string file in currentFiles)
                {
                    string fileName = Path.GetFileName(file);
                    string destFile = Path.Combine(preRestorePath, fileName);
                    File.Copy(file, destFile, true);
                }

                // Restaurar archivos del backup
                foreach (string backupFile in backupFiles)
                {
                    string fileName = Path.GetFileName(backupFile);
                    string destFile = Path.Combine(_dataDirectory, fileName);
                    File.Copy(backupFile, destFile, true);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al restaurar el backup: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Elimina un backup específico
        /// </summary>
        public void EliminarBackup(string nombreBackup)
        {
            try
            {
                string backupPath = Path.Combine(_backupDirectory, nombreBackup);

                if (!Directory.Exists(backupPath))
                    throw new Exception($"El backup '{nombreBackup}' no existe");

                Directory.Delete(backupPath, true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar el backup: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Obtiene los archivos XML de un backup específico
        /// </summary>
        public List<BackupFileInfo> ObtenerArchivosDelBackup(string nombreBackup)
        {
            try
            {
                string backupPath = Path.Combine(_backupDirectory, nombreBackup);

                if (!Directory.Exists(backupPath))
                    throw new Exception($"El backup '{nombreBackup}' no existe");

                List<BackupFileInfo> archivos = new List<BackupFileInfo>();
                string[] xmlFiles = Directory.GetFiles(backupPath, "*.xml");

                foreach (string file in xmlFiles)
                {
                    FileInfo fileInfo = new FileInfo(file);
                    archivos.Add(new BackupFileInfo
                    {
                        Nombre = fileInfo.Name,
                        Tamanio = fileInfo.Length,
                        FechaModificacion = fileInfo.LastWriteTime,
                        Ruta = file
                    });
                }

                return archivos;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener archivos del backup: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Obtiene el tamaño total de la carpeta de backups
        /// </summary>
        public long ObtenerTamanoTotalBackups()
        {
            try
            {
                if (!Directory.Exists(_backupDirectory))
                    return 0;

                DirectoryInfo dirInfo = new DirectoryInfo(_backupDirectory);
                return dirInfo.GetFiles("*.xml", SearchOption.AllDirectories).Sum(f => f.Length);
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Limpia backups antiguos (más de X días)
        /// </summary>
        public int LimpiarBackupsAntiguos(int diasRetencion)
        {
            try
            {
                int backupsEliminados = 0;

                if (!Directory.Exists(_backupDirectory))
                    return 0;

                string[] backupFolders = Directory.GetDirectories(_backupDirectory);
                DateTime fechaLimite = DateTime.Now.AddDays(-diasRetencion);

                foreach (string backupFolder in backupFolders)
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(backupFolder);

                    if (dirInfo.CreationTime < fechaLimite)
                    {
                        try
                        {
                            Directory.Delete(backupFolder, true);
                            backupsEliminados++;
                        }
                        catch
                        {
                            // Continuar si no se puede eliminar
                            continue;
                        }
                    }
                }

                return backupsEliminados;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al limpiar backups antiguos: {ex.Message}", ex);
            }
        }

        // ==================== MÉTODOS PRIVADOS ====================

        private string ExtraerDescripcion(string contenido)
        {
            try
            {
                string[] lineas = contenido.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
                foreach (string linea in lineas)
                {
                    if (linea.StartsWith("Descripción:"))
                    {
                        return linea.Replace("Descripción:", "").Trim();
                    }
                }
            }
            catch { }

            return "";
        }

        private int ExtraerCantidadArchivos(string contenido)
        {
            try
            {
                string[] lineas = contenido.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
                foreach (string linea in lineas)
                {
                    if (linea.StartsWith("Archivos respaldados:"))
                    {
                        if (int.TryParse(linea.Replace("Archivos respaldados:", "").Trim(), out int cantidad))
                        {
                            return cantidad;
                        }
                    }
                }
            }
            catch { }

            return 0;
        }
    }

    /// <summary>
    /// Información de un backup
    /// </summary>
    public class BackupInfo
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Ruta { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Descripcion { get; set; }
        public int CantidadArchivos { get; set; }
        public long TamanoTotal { get; set; }

        public string TamanoTotalFormatado
        {
            get
            {
                return FormatearTamano(TamanoTotal);
            }
        }

        private string FormatearTamano(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }
    }

    /// <summary>
    /// Información de un archivo dentro de un backup
    /// </summary>
    public class BackupFileInfo
    {
        public string Nombre { get; set; }
        public long Tamanio { get; set; }
        public DateTime FechaModificacion { get; set; }
        public string Ruta { get; set; }

        public string TamanoFormateado
        {
            get
            {
                string[] sizes = { "B", "KB", "MB", "GB" };
                double len = Tamanio;
                int order = 0;

                while (len >= 1024 && order < sizes.Length - 1)
                {
                    order++;
                    len = len / 1024;
                }

                return $"{len:0.##} {sizes[order]}";
            }
        }
    }
}
