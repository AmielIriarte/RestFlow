using System;
using System.Collections.Generic;
using BE;
using Mapper;

namespace BLL
{
    /// <summary>
    /// Capa de logica de negocio para gestion de backups.
    /// Coordina la creacion, restauracion y limpieza de respaldos del sistema.
    /// </summary>
    public class BackupBLL
    {
        private BitacoraBLL _bitacoraBLL;
        private BackupMPP _backupMPP;

        public BackupBLL()
        {
            _bitacoraBLL = new BitacoraBLL();
            _backupMPP = new BackupMPP();
        }

        /// <summary>
        /// Crea un nuevo backup de los archivos XML del sistema.
        /// </summary>
        public BackupBE CrearBackup(UsuarioBE usuario, string descripcion = "")
        {
            try
            {
                // Creo el directorio de backup
                string fechaActual = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
                string nombreCarpetaBackup = $"backup_{fechaActual}";

                BackupBE backup = _backupMPP.CrearBackup(out string rutaBackup, nombreCarpetaBackup, descripcion);

                // Registro el Backup en la bitacora
                _bitacoraBLL.RegistrarBackup(usuario.Id, rutaBackup);

                return backup;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear el backup: {ex.Message}", ex);
            }
        }

        public List<BackupBE> ObtenerBackups()
        {
            try
            {
                return _backupMPP.ObtenerBackups();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener backups: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Restauro un backup especifico, haciendo un backup de los datos actuales y devolviéndolo
        /// </summary>
        ///  <param name="backupParaRestore"></param>
        ///  <exception cref="Exception"></exception>
        public BackupBE RestaurarBackup(UsuarioBE usuario, BackupBE backupParaRestore)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario));
            }

            if (backupParaRestore == null || string.IsNullOrWhiteSpace(backupParaRestore.Nombre))
            {
                throw new ArgumentException("Debe seleccionar un backup válido.", nameof(backupParaRestore));
            }

            BackupBE backupPrevio;
            try
            {
                // Creo un backup antes de restaurar el seleccionado
                string descripcion = $"Backup automático previo al restore de {backupParaRestore.Nombre}";
                backupPrevio = this.CrearBackup(usuario, descripcion);
            }
            catch (Exception ex)
            {
                throw new Exception($"Restore cancelado: error al generar un backup previo", ex);
            }

            string rutaBackupRestaurado;
            try
            {
                // Restauro el backup
                rutaBackupRestaurado = _backupMPP.RestaurarBackup(backupParaRestore.Nombre);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al restaurar el backup: {ex.Message}`", ex);
            }

            try
            {
                // Registro la restauracion en la bitacora
                _bitacoraBLL.RegistrarRestore(usuario.Id, rutaBackupRestaurado);

                // Inicializo el sistema para que cargue los datos default
                InicializadorSistemaBLL.InicializarSistema();
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Se completó el restore, pero falló en registrar la bitácora o inicializar los datos." +
                    $"El backup previo es '{backupPrevio.Nombre}'.", ex);
            }

            return backupPrevio;
        }

        /// <summary>
        /// Restaura los datos de prueba del sistema.
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        public void RestaurarDatosDePrueba(UsuarioBE usuario)
        {
            // Creo un backup automatico antes de restaurar los datos de prueba si hay archivos XML en el repositorio
            try
            {
                CrearBackup(usuario, "Backup automático antes de restaurar datos de prueba");
            }
            catch (Exception)
            {
                // Si no se puede respaldar, la restauracion continua igual
            }

            GeneradorDatosPruebaBLL.GenerarDatosPrueba();

            // Registro el Restore de datos de prueba en la bitacora
            _bitacoraBLL.RegistrarRestore(usuario.Id, "Generación de datos de prueba en data");

            InicializadorSistemaBLL.InicializarSistema();
        }

        /// <summary>
        /// Elimina un backup especifico del sistema.
        /// </summary>
        /// <param name="nombreBackup"></param>
        /// <exception cref="Exception"></exception>
        public void EliminarBackup(string nombreBackup)
        {
            try
            {
                _backupMPP.EliminarBackup(nombreBackup);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar el backup: {ex.Message}", ex);
            }
        }
    }
}
