using System;
using System.Collections.Generic;
using System.IO;
using BE;
using Mapper;
using Services;

namespace BLL
{
    /// <summary>
    /// Capa de lógica de negocio para gestión de backups.
    /// Coordina la creación, restauración y gestión de backups del sistema.
    /// </summary>
    public class BackupBLL
    {
        private readonly BackupMPP _backupMPP;
        private readonly BitacoraBLL _bitacoraBLL;
        private readonly string _backupBaseDir;

        public BackupBLL()
        {
            _backupMPP = new BackupMPP();
            _bitacoraBLL = new BitacoraBLL();

            var rutaBase = AppDomain.CurrentDomain.BaseDirectory;
            _backupBaseDir = Path.Combine(rutaBase, "data", "backups");

            if (!Directory.Exists(_backupBaseDir))
                Directory.CreateDirectory(_backupBaseDir);
        }

        /// <summary>
        /// Realiza un backup completo del sistema.
        /// </summary>
        public string RealizarBackup(int usuarioId, string descripcion = "")
        {
            try
            {
                var rutaBase = AppDomain.CurrentDomain.BaseDirectory;
                var dataDir = Path.Combine(rutaBase, "data");
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var backupDir = Path.Combine(_backupBaseDir, $"backup_{timestamp}");

                // Crear directorio de backup
                Directory.CreateDirectory(backupDir);

                // Copiar archivos XML
                var archivosCopiados = 0;
                foreach (var archivo in Directory.GetFiles(dataDir, "*.xml"))
                {
                    var nombreArchivo = Path.GetFileName(archivo);
                    var destino = Path.Combine(backupDir, nombreArchivo);
                    File.Copy(archivo, destino, true);
                    archivosCopiados++;
                }

                // Calcular tamaño
                var tamanioBytes = CalcularTamanoDirectorio(backupDir);

                // Registrar backup
                _backupMPP.RegistrarBackup(backupDir, usuarioId, tamanioBytes, descripcion);

                // Registrar en bitácora
                _bitacoraBLL.RegistrarBackup(usuarioId, backupDir);

                return backupDir;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al realizar backup.", ex);
            }
        }

        /// <summary>
        /// Restaura un backup anterior.
        /// </summary>
        public void RestaurarBackup(int backupId, int usuarioId)
        {
            try
            {
                var backup = _backupMPP.ObtenerPorId(backupId);
                if (backup == null)
                    throw new InvalidOperationException("Backup no encontrado.");

                if (!Directory.Exists(backup.Ruta))
                    throw new InvalidOperationException("La carpeta de backup no existe.");

                var rutaBase = AppDomain.CurrentDomain.BaseDirectory;
                var dataDir = Path.Combine(rutaBase, "data");

                // Copiar archivos de backup a data
                foreach (var archivo in Directory.GetFiles(backup.Ruta, "*.xml"))
                {
                    var nombreArchivo = Path.GetFileName(archivo);
                    var destino = Path.Combine(dataDir, nombreArchivo);
                    File.Copy(archivo, destino, true);
                }

                // Registrar en bitácora
                _bitacoraBLL.RegistrarRestore(usuarioId, backup.Ruta);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al restaurar backup.", ex);
            }
        }

        /// <summary>
        /// Obtiene todos los backups disponibles.
        /// </summary>
        public List<BackupBE> ObtenerTodosLosBackups()
        {
            return _backupMPP.ObtenerTodos();
        }

        /// <summary>
        /// Obtiene backups de un usuario específico.
        /// </summary>
        public List<BackupBE> ObtenerBackupsDelUsuario(int usuarioId)
        {
            return _backupMPP.ObtenerPorUsuario(usuarioId);
        }

        /// <summary>
        /// Obtiene backups en un rango de fechas.
        /// </summary>
        public List<BackupBE> ObtenerBackupsPorFechas(DateTime desde, DateTime hasta)
        {
            return _backupMPP.ObtenerPorFechas(desde, hasta);
        }

        /// <summary>
        /// Elimina un backup (lo quita del historial y opcionalmente los archivos).
        /// </summary>
        public void EliminarBackup(int backupId, bool eliminarArchivos = false)
        {
            try
            {
                var backup = _backupMPP.ObtenerPorId(backupId);
                if (backup != null)
                {
                    if (eliminarArchivos && Directory.Exists(backup.Ruta))
                    {
                        Directory.Delete(backup.Ruta, true);
                    }

                    _backupMPP.EliminarRegistro(backupId);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al eliminar backup.", ex);
            }
        }

        /// <summary>
        /// Limpia registros de backups que ya no existen.
        /// </summary>
        public void LimpiarBackupsOrfanos()
        {
            _backupMPP.LimpiarRegistrosOrfanos();
        }

        /// <summary>
        /// Calcula el tamaño total de un directorio en bytes.
        /// </summary>
        private long CalcularTamanoDirectorio(string ruta)
        {
            try
            {
                long tamanio = 0;
                var directorio = new DirectoryInfo(ruta);

                foreach (var archivo in directorio.GetFiles())
                {
                    tamanio += archivo.Length;
                }

                foreach (var subDir in directorio.GetDirectories())
                {
                    tamanio += CalcularTamanoDirectorio(subDir.FullName);
                }

                return tamanio;
            }
            catch
            {
                return 0;
            }
        }
    }
}
