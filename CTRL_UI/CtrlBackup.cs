using BLL;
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
        private readonly BackupBLL _backupBLL;

        public CtrlBackup()
        {
            _backupBLL = new BackupBLL();
        }

        /// <summary>
        /// Crea un nuevo backup
        /// </summary>
        public BackupVistaDTO CrearBackupNuevo(string descripcion = "")
        {
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                descripcion = "Backup sin descripci�n";
            }

            return MapearBackup(_backupBLL.CrearBackupNuevo(descripcion));
        }

        /// <summary>
        /// Obtiene lista de todos los backups
        /// </summary>
        public List<BackupVistaDTO> ObtenerListaBackups()
        {
            return _backupBLL.ObtenerListaBackups()
                .Select(MapearBackup)
                .ToList();
        }

        /// <summary>
        /// Restaura un backup espec�fico
        /// </summary>
        public void RestaurarBackupSeleccionado(string nombreBackup)
        {
            if (string.IsNullOrWhiteSpace(nombreBackup))
            {
                throw new ArgumentException("Debe seleccionar un backup para restaurar");
            }

            _backupBLL.RestaurarBackupSeleccionado(nombreBackup);
        }

        public void RestaurarDatosDePrueba()
        {
            _backupBLL.RestaurarDatosDePrueba();
        }

        /// <summary>
        /// Elimina un backup espec�fico
        /// </summary>
        public void EliminarBackupSeleccionado(string nombreBackup)
        {
            if (string.IsNullOrWhiteSpace(nombreBackup))
            {
                throw new ArgumentException("Debe seleccionar un backup para eliminar");
            }

            _backupBLL.EliminarBackupSeleccionado(nombreBackup);
        }

        /// <summary>
        /// Obtiene los archivos de un backup
        /// </summary>
        public List<BackupArchivoDTO> ObtenerArchivosDelBackup(string nombreBackup)
        {
            if (string.IsNullOrWhiteSpace(nombreBackup))
            {
                throw new ArgumentException("Debe seleccionar un backup");
            }

            return _backupBLL.ObtenerArchivosDelBackup(nombreBackup)
                .Select(MapearArchivo)
                .ToList();
        }

        /// <summary>
        /// Limpia backups antiguos
        /// </summary>
        public int LimpiarBackupsAntiguos(int diasRetencion)
        {
            if (diasRetencion < 1)
            {
                throw new ArgumentException("D�as de retenci�n debe ser al menos 1");
            }

            return _backupBLL.LimpiarBackupsAntiguos(diasRetencion);
        }

        /// <summary>
        /// Formatea tama�o en bytes a formato legible
        /// </summary>
        public string FormatearTamanio(long bytes)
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

        private BackupVistaDTO MapearBackup(BackupInfo backup)
        {
            return new BackupVistaDTO
            {
                Id = backup.Id,
                Nombre = backup.Nombre,
                FechaCreacion = backup.FechaCreacion,
                Descripcion = backup.Descripcion,
                CantidadArchivos = backup.CantidadArchivos,
                TamanioTotal = backup.TamanioTotal,
                TamanioTotalFormateado = backup.TamanioTotalFormateado
            };
        }

        private BackupArchivoDTO MapearArchivo(BackupFileInfo archivo)
        {
            return new BackupArchivoDTO
            {
                Nombre = archivo.Nombre,
                Tamanio = archivo.Tamanio,
                FechaModificacion = archivo.FechaModificacion,
                TamanioFormateado = archivo.TamanioFormateado
            };
        }
    }
}
