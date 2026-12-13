using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CTRL_UI
{
    /// <summary>
    /// Controlador para gestionar backups desde la UI.
    /// </summary>
    public class CtrlBackup
    {
        private readonly BackupBLL _backupBLL;
        private readonly UsuarioBE _usuarioLogueado = CtrlSesionUsuario.UsuarioActual;

        public CtrlBackup()
        {
            _backupBLL = new BackupBLL();
        }

        public BackupBE CrearBackupNuevo(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                descripcion = $"Backup {DateTime.Now:dd/MM/yyyy}";
            }

            return _backupBLL.CrearBackup(_usuarioLogueado, descripcion);
        }

        public List<BackupBE> ObtenerListaBackups()
        {
            return _backupBLL.ObtenerBackups().OrderByDescending(b => b.FechaCreacion).ToList();
        }

        public BackupBE RestaurarBackupSeleccionado(BackupBE backup)
        {
            return _backupBLL.RestaurarBackup(_usuarioLogueado, backup);
        }

        public void RestaurarDatosDePrueba()
        {
            _backupBLL.RestaurarDatosDePrueba(_usuarioLogueado);
        }

        public void EliminarBackupSeleccionado(string nombreBackup)
        {
            if (string.IsNullOrWhiteSpace(nombreBackup))
            {
                throw new ArgumentException("Debe seleccionar un backup para eliminar");
            }

            _backupBLL.EliminarBackup(nombreBackup);
        }

        /// <summary>
        /// Obtiene la lista de backups filtrada por el rango de fechas especificado
        /// </summary>
        /// <param name="desde"></param>
        /// <param name="hasta"></param>
        /// <returns></returns>
        public List<BackupBE> ObtenerBackupsFiltroFecha(DateTime desde, DateTime hasta)
        {
            if (desde > hasta)
            {
                DateTime auxiliar = desde;
                desde = hasta;
                hasta = auxiliar;
            }

            DateTime finDelDia = hasta.AddDays(1).AddTicks(-1);

            return ObtenerListaBackups().Where(
                b => b.FechaCreacion >= desde && b.FechaCreacion <= finDelDia).ToList();
        }

        /// <summary>
        /// Arma un label que indica la cantidad de backups mostrados y el total de backups disponibles.
        /// </summary>
        /// <param name="listaBackupsFiltrada"></param>
        /// <param name="listaBackupsCompleta"></param>
        /// <returns></returns>
        public string ArmarLabelTotalBackups(List<BackupBE> listaBackupsFiltrada, List<BackupBE> listaBackupsCompleta)
        {
            if (listaBackupsFiltrada.Count == listaBackupsCompleta.Count)
            {
                return $"Total: {listaBackupsFiltrada.Count} backup(s)";
            }
            else
            {
                return $"Mostrando: {listaBackupsFiltrada.Count} de {listaBackupsCompleta.Count} backup(s)";
            }
        }

        /// <summary>
        /// Calcula el tamaño total de los backups de la lista.
        /// </summary>
        /// <param name="listaBackups"></param>
        /// <returns></returns>
        public long ObtenerTamanioTotalBackups(List<BackupBE> listaBackups)
        {
            long tamanioTotal = 0;
            foreach (BackupBE backup in listaBackups)
            {
                tamanioTotal += backup.TamanioTotal;
            }
            return tamanioTotal;
        }
    }
}
