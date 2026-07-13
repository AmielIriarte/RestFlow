using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BE;
using Services;

namespace Mapper
{
    /// <summary>
    /// Mapper para persistencia de información de Backups en XML.
    /// Gestiona el registro histórico de backups realizados.
    /// </summary>
    public class BackupMPP
    {
        private readonly XmlManager<BackupBE> _repository;

        public BackupMPP()
        {
            _repository = new XmlManager<BackupBE>();
        }

        /// <summary>
        /// Registra un nuevo backup en el historial.
        /// </summary>
        public void RegistrarBackup(string ruta, int usuarioId, long tamanoBytes, string descripcion = "")
        {
            var backup = new BackupBE
            {
                Id = ObtenerUltimoId() + 1,
                FechaHora = DateTime.Now,
                Ruta = ruta,
                UsuarioId = usuarioId.ToString(),
                TamanoBytes = tamanoBytes,
                Descripcion = descripcion
            };

            _repository.Alta(backup);
        }

        /// <summary>
        /// Obtiene todos los backups registrados.
        /// </summary>
        public List<BackupBE> ObtenerTodos()
        {
            return _repository.ObtenerTodos().OrderByDescending(b => b.FechaHora).ToList();
        }

        /// <summary>
        /// Obtiene un backup por ID.
        /// </summary>
        public BackupBE ObtenerPorId(int backupId)
        {
            return _repository.ObtenerPorId(backupId);
        }

        /// <summary>
        /// Obtiene backups de un usuario específico.
        /// </summary>
        public List<BackupBE> ObtenerPorUsuario(int usuarioId)
        {
            return _repository.ObtenerTodos()
                .Where(b => b.UsuarioId == usuarioId.ToString())
                .OrderByDescending(b => b.FechaHora)
                .ToList();
        }

        /// <summary>
        /// Obtiene backups en un rango de fechas.
        /// </summary>
        public List<BackupBE> ObtenerPorFechas(DateTime desde, DateTime hasta)
        {
            return _repository.ObtenerTodos()
                .Where(b => b.FechaHora >= desde && b.FechaHora <= hasta)
                .OrderByDescending(b => b.FechaHora)
                .ToList();
        }

        /// <summary>
        /// Verifica si un backup existe y es accesible.
        /// </summary>
        public bool ExisteBackup(string ruta)
        {
            return Directory.Exists(ruta);
        }

        /// <summary>
        /// Elimina el registro de un backup (no elimina los archivos físicos).
        /// </summary>
        public void EliminarRegistro(int backupId)
        {
            _repository.Baja(backupId);
        }

        /// <summary>
        /// Obtiene el Último ID registrado en backups.
        /// </summary>
        private int ObtenerUltimoId()
        {
            var backups = _repository.ObtenerTodos();
            return backups.Count == 0 ? 0 : backups.Max(b => b.Id);
        }

        /// <summary>
        /// Limpia registros de backups que ya no existen físicamente.
        /// </summary>
        public void LimpiarRegistrosOrfanos()
        {
            var backups = _repository.ObtenerTodos();
            var backupsAEliminar = backups.Where(b => !ExisteBackup(b.Ruta)).ToList();

            foreach (var backup in backupsAEliminar)
            {
                EliminarRegistro(backup.Id);
            }
        }
    }
}
