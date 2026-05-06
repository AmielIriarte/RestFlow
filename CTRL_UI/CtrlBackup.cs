using Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CTRL_UI
{
    /// <summary>
    /// Controlador para gestionar backups desde la UI
    /// </summary>
    public class CtrlBackup
    {
        private readonly BackupManager _backupManager;

        public CtrlBackup(string dataDirectory = "data")
        {
            _backupManager = new BackupManager(dataDirectory);
        }

        /// <summary>
        /// Crea un nuevo backup
        /// </summary>
        public BackupInfo CrearBackupNuevo(string descripcion = "")
        {
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                descripcion = "Backup sin descripción";
            }

            return _backupManager.CrearBackup(descripcion);
        }

        /// <summary>
        /// Obtiene lista de todos los backups
        /// </summary>
        public List<BackupInfo> ObtenerListaBackups()
        {
            return _backupManager.ObtenerBackups();
        }

        /// <summary>
        /// Restaura un backup específico
        /// </summary>
        public void RestaurarBackupSeleccionado(string nombreBackup)
        {
            if (string.IsNullOrWhiteSpace(nombreBackup))
            {
                throw new ArgumentException("Debe seleccionar un backup para restaurar");
            }

            _backupManager.RestaurarBackup(nombreBackup);
        }

        /// <summary>
        /// Elimina un backup específico
        /// </summary>
        public void EliminarBackupSeleccionado(string nombreBackup)
        {
            if (string.IsNullOrWhiteSpace(nombreBackup))
            {
                throw new ArgumentException("Debe seleccionar un backup para eliminar");
            }

            _backupManager.EliminarBackup(nombreBackup);
        }

        /// <summary>
        /// Obtiene los archivos de un backup
        /// </summary>
        public List<BackupFileInfo> ObtenerArchivosDelBackup(string nombreBackup)
        {
            if (string.IsNullOrWhiteSpace(nombreBackup))
            {
                throw new ArgumentException("Debe seleccionar un backup");
            }

            return _backupManager.ObtenerArchivosDelBackup(nombreBackup);
        }

        /// <summary>
        /// Obtiene tamaño total de backups
        /// </summary>
        public long ObtenerTamanoTotalBackups()
        {
            return _backupManager.ObtenerTamanoTotalBackups();
        }

        /// <summary>
        /// Limpia backups antiguos
        /// </summary>
        public int LimpiarBackupsAntiguos(int diasRetencion)
        {
            if (diasRetencion < 1)
            {
                throw new ArgumentException("Días de retención debe ser al menos 1");
            }

            return _backupManager.LimpiarBackupsAntiguos(diasRetencion);
        }

        /// <summary>
        /// Formatea tamaño en bytes a formato legible
        /// </summary>
        public string FormatearTamano(long bytes)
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

        /// <summary>
        /// Obtiene información de un backup específico
        /// </summary>
        public BackupInfo ObtenerInformacionBackup(string nombreBackup)
        {
            if (string.IsNullOrWhiteSpace(nombreBackup))
            {
                throw new ArgumentException("Nombre de backup inválido");
            }

            return _backupManager.ObtenerBackupPorNombre(nombreBackup);
        }

        /// <summary>
        /// Verifica si existe un backup con el nombre especificado
        /// </summary>
        public bool ExisteBackup(string nombreBackup)
        {
            try
            {
                var backups = _backupManager.ObtenerBackups();
                return backups.Any(b => b.Nombre == nombreBackup);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene el backup más reciente
        /// </summary>
        public BackupInfo ObtenerBackupMasReciente()
        {
            var backups = _backupManager.ObtenerBackups();
            return backups.OrderByDescending(b => b.FechaCreacion).FirstOrDefault();
        }

        /// <summary>
        /// Obtiene estadísticas de backups
        /// </summary>
        public BackupEstadisticas ObtenerEstadisticas()
        {
            var backups = _backupManager.ObtenerBackups();

            return new BackupEstadisticas
            {
                TotalBackups = backups.Count,
                TamanoTotalMB = Math.Round(_backupManager.ObtenerTamanoTotalBackups() / (1024.0 * 1024.0), 2),
                BackupMasReciente = backups.FirstOrDefault()?.FechaCreacion,
                TotalArchivosRespaldados = backups.Sum(b => b.CantidadArchivos)
            };
        }
    }

    /// <summary>
    /// Estadísticas de backups
    /// </summary>
    public class BackupEstadisticas
    {
        public int TotalBackups { get; set; }
        public double TamanoTotalMB { get; set; }
        public DateTime? BackupMasReciente { get; set; }
        public int TotalArchivosRespaldados { get; set; }
    }
}
