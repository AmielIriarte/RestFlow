using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BE;
using Services;

namespace BLL
{
    /// <summary>
    /// Capa de logica de negocio para gestion de backups.
    /// Coordina la creacion, restauracion y limpieza de respaldos del sistema.
    /// </summary>
    public class BackupBLL
    {
        private readonly string _dataDirectory;
        private readonly string _backupDirectory;

        public BackupBLL()
        {
            _dataDirectory = DirectoryManager.ObtenerDirRepositorio();
            _backupDirectory = DirectoryManager.ObtenerDirBackup();

            if (!Directory.Exists(_backupDirectory))
                Directory.CreateDirectory(_backupDirectory);
        }

        public BackupBE CrearBackupNuevo(string descripcion = "")
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var backupFolderName = $"backup_{timestamp}";
                var backupPath = Path.Combine(_backupDirectory, backupFolderName);

                Directory.CreateDirectory(backupPath);

                var xmlFiles = Directory.GetFiles(_dataDirectory, "*.xml");
                if (xmlFiles.Length == 0)
                    throw new Exception("No se encontraron archivos XML para respaldar");

                foreach (var xmlFile in xmlFiles)
                {
                    var fileName = Path.GetFileName(xmlFile);
                    var destFile = Path.Combine(backupPath, fileName);
                    File.Copy(xmlFile, destFile, true);
                }

                CrearArchivoInfoBackup(backupPath, descripcion, xmlFiles);

                return new BackupBE
                {
                    Id = backupFolderName,
                    Nombre = backupFolderName,
                    Ruta = backupPath,
                    FechaCreacion = DateTime.Now,
                    Descripcion = descripcion ?? string.Empty,
                    CantidadArchivos = xmlFiles.Length,
                    TamanioTotal = xmlFiles.Sum(f => new FileInfo(f).Length)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear el backup: {ex.Message}", ex);
            }
        }

        public List<BackupBE> ObtenerListaBackups()
        {
            try
            {
                var backups = new List<BackupBE>();

                if (!Directory.Exists(_backupDirectory))
                    return backups;

                foreach (var backupFolder in Directory.GetDirectories(_backupDirectory).OrderByDescending(x => x))
                {
                    try
                    {
                        var folderName = Path.GetFileName(backupFolder);
                        var dirInfo = new DirectoryInfo(backupFolder);
                        var xmlFiles = Directory.GetFiles(backupFolder, "*.xml");
                        var infoFile = Path.Combine(backupFolder, "backup_info.txt");
                        var infoContent = File.Exists(infoFile) ? File.ReadAllText(infoFile) : string.Empty;

                        backups.Add(new BackupBE
                        {
                            Id = folderName,
                            Nombre = folderName,
                            Ruta = backupFolder,
                            FechaCreacion = dirInfo.CreationTime,
                            Descripcion = ExtraerDescripcion(infoContent),
                            CantidadArchivos = ExtraerCantidadArchivos(infoContent, xmlFiles.Length),
                            TamanioTotal = xmlFiles.Sum(f => new FileInfo(f).Length)
                        });
                    }
                    catch
                    {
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

        public void RestaurarBackupSeleccionado(string nombreBackup)
        {
            try
            {
                var backupPath = Path.Combine(_backupDirectory, nombreBackup);

                if (!Directory.Exists(backupPath))
                    throw new Exception($"El backup '{nombreBackup}' no existe");

                var backupFiles = Directory.GetFiles(backupPath, "*.xml");
                if (backupFiles.Length == 0)
                    throw new Exception("El backup no contiene archivos XML para restaurar");

                var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                var preRestoreBackup = $"restore_{timestamp}";
                var preRestorePath = Path.Combine(_backupDirectory, preRestoreBackup);
                Directory.CreateDirectory(preRestorePath);
                Directory.CreateDirectory(_dataDirectory);

                foreach (var file in Directory.GetFiles(_dataDirectory, "*.xml"))
                {
                    var fileName = Path.GetFileName(file);
                    var destFile = Path.Combine(preRestorePath, fileName);
                    File.Copy(file, destFile, true);
                }

                foreach (var backupFile in backupFiles)
                {
                    var fileName = NormalizarNombreArchivoDatos(Path.GetFileName(backupFile));
                    var destFile = Path.Combine(_dataDirectory, fileName);
                    File.Copy(backupFile, destFile, true);
                }

                new InicializadorSistemaBLL().InicializarSistema();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al restaurar el backup: {ex.Message}", ex);
            }
        }

        public void RestaurarDatosDePrueba()
        {
            var rootDir = DirectoryManager.ObtenerDirRaiz();
            var sampleDir = Path.Combine(rootDir, "sample_data");

            if (!Directory.Exists(sampleDir))
                throw new InvalidOperationException("No existe la carpeta sample_data.");

            Directory.CreateDirectory(_dataDirectory);

            try
            {
                if (Directory.GetFiles(_dataDirectory, "*.xml").Length > 0)
                    CrearBackupNuevo("Backup automatico antes de restaurar datos de prueba");
            }
            catch (Exception)
            {
                // Si no se puede respaldar, la restauracion de sample_data puede continuar.
            }

            foreach (var archivo in Directory.GetFiles(sampleDir, "*.xml"))
            {
                var destino = Path.Combine(_dataDirectory, NormalizarNombreArchivoDatos(Path.GetFileName(archivo)));
                File.Copy(archivo, destino, true);
            }

            var sampleBackups = Path.Combine(sampleDir, "backups");
            if (Directory.Exists(sampleBackups))
            {
                Directory.CreateDirectory(_backupDirectory);

                foreach (var carpetaBackup in Directory.GetDirectories(sampleBackups))
                {
                    var destinoBackup = Path.Combine(_backupDirectory, Path.GetFileName(carpetaBackup));
                    CopiarDirectorio(carpetaBackup, destinoBackup);
                }
            }

            new InicializadorSistemaBLL().InicializarSistema();
        }

        public void EliminarBackupSeleccionado(string nombreBackup)
        {
            try
            {
                var backupPath = Path.Combine(_backupDirectory, nombreBackup);

                if (!Directory.Exists(backupPath))
                    throw new Exception($"El backup '{nombreBackup}' no existe");

                Directory.Delete(backupPath, true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar el backup: {ex.Message}", ex);
            }
        }

        public List<BackupArchivoBE> ObtenerArchivosDelBackup(string nombreBackup)
        {
            try
            {
                var backupPath = Path.Combine(_backupDirectory, nombreBackup);

                if (!Directory.Exists(backupPath))
                    throw new Exception($"El backup '{nombreBackup}' no existe");

                return Directory.GetFiles(backupPath, "*.xml")
                    .Select(file =>
                    {
                        var fileInfo = new FileInfo(file);
                        return new BackupArchivoBE
                        {
                            Nombre = fileInfo.Name,
                            Ruta = file,
                            Tamanio = fileInfo.Length,
                            FechaModificacion = fileInfo.LastWriteTime
                        };
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener archivos del backup: {ex.Message}", ex);
            }
        }

        public int LimpiarBackupsAntiguos(int diasRetencion)
        {
            try
            {
                if (!Directory.Exists(_backupDirectory))
                    return 0;

                var backupsEliminados = 0;
                var fechaLimite = DateTime.Now.AddDays(-diasRetencion);

                foreach (var backupFolder in Directory.GetDirectories(_backupDirectory))
                {
                    var dirInfo = new DirectoryInfo(backupFolder);

                    if (dirInfo.CreationTime >= fechaLimite)
                        continue;

                    try
                    {
                        Directory.Delete(backupFolder, true);
                        backupsEliminados++;
                    }
                    catch
                    {
                        continue;
                    }
                }

                return backupsEliminados;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al limpiar backups antiguos: {ex.Message}", ex);
            }
        }

        private static void CrearArchivoInfoBackup(string backupPath, string descripcion, IEnumerable<string> xmlFiles)
        {
            var archivos = (xmlFiles ?? Enumerable.Empty<string>()).ToList();
            var infoFileName = Path.Combine(backupPath, "backup_info.txt");
            var infoContent = $"Backup creado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}\n" +
                              $"Descripcion: {descripcion}\n" +
                              $"Archivos respaldados: {archivos.Count}\n" +
                              "Archivos:\n";

            foreach (var file in archivos)
            {
                var fileInfo = new FileInfo(file);
                infoContent += $"  - {Path.GetFileName(file)} ({fileInfo.Length} bytes)\n";
            }

            File.WriteAllText(infoFileName, infoContent);
        }

        private static string ExtraerDescripcion(string contenido)
        {
            foreach (var linea in (contenido ?? string.Empty).Split(new[] { "\n" }, StringSplitOptions.None))
            {
                if (linea.StartsWith("Descripcion:", StringComparison.OrdinalIgnoreCase))
                    return linea.Replace("Descripcion:", string.Empty).Trim();

                if (linea.StartsWith("Descripci", StringComparison.OrdinalIgnoreCase))
                {
                    var indice = linea.IndexOf(':');
                    return indice >= 0 ? linea.Substring(indice + 1).Trim() : string.Empty;
                }
            }

            return string.Empty;
        }

        private static int ExtraerCantidadArchivos(string contenido, int cantidadPredeterminada)
        {
            foreach (var linea in (contenido ?? string.Empty).Split(new[] { "\n" }, StringSplitOptions.None))
            {
                if (!linea.StartsWith("Archivos respaldados:", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (int.TryParse(linea.Replace("Archivos respaldados:", string.Empty).Trim(), out var cantidad))
                    return cantidad;
            }

            return cantidadPredeterminada;
        }

        private static void CopiarDirectorio(string origen, string destino)
        {
            Directory.CreateDirectory(destino);

            foreach (var archivo in Directory.GetFiles(origen))
            {
                var destinoArchivo = Path.Combine(destino, NormalizarNombreArchivoDatos(Path.GetFileName(archivo)));
                File.Copy(archivo, destinoArchivo, true);
            }

            foreach (var subDirectorio in Directory.GetDirectories(origen))
            {
                var destinoSubDirectorio = Path.Combine(destino, Path.GetFileName(subDirectorio));
                CopiarDirectorio(subDirectorio, destinoSubDirectorio);
            }
        }

        private static string NormalizarNombreArchivoDatos(string nombreArchivo)
        {
            if (string.Equals(nombreArchivo, "PermisoSimple.xml", StringComparison.OrdinalIgnoreCase))
                return "PermisoSimpleBE.xml";

            if (string.Equals(nombreArchivo, "Rol.xml", StringComparison.OrdinalIgnoreCase))
                return "RolBE.xml";

            return nombreArchivo;
        }
    }
}
