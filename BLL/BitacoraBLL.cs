using System;
using System.Collections.Generic;
using BE;
using Mapper;

namespace BLL
{
    /// <summary>
    /// Capa de lógica de negocio para la bitácora.
    /// Centraliza la gestión de eventos del sistema.
    /// </summary>
    public class BitacoraBLL
    {
        private readonly BitacoraMPP _bitacoraMPP;

        public BitacoraBLL()
        {
            _bitacoraMPP = new BitacoraMPP();
        }

        /// <summary>
        /// Registra un login en la bitácora.
        /// </summary>
        public void RegistrarLogin(int usuarioId, string nombreUsuario)
        {
            _bitacoraMPP.RegistrarEvento("LOGIN", $"Usuario '{nombreUsuario}' inició sesión", usuarioId);
        }

        /// <summary>
        /// Registra un logout en la bitácora.
        /// </summary>
        public void RegistrarLogout(int usuarioId, string nombreUsuario)
        {
            _bitacoraMPP.RegistrarEvento("LOGOUT", $"Usuario '{nombreUsuario}' cerró sesión", usuarioId);
        }

        /// <summary>
        /// Registra un backup en la bitácora.
        /// </summary>
        public void RegistrarBackup(int usuarioId, string ruta)
        {
            _bitacoraMPP.RegistrarEvento("BACKUP", $"Backup realizado en: {ruta}", usuarioId);
        }

        /// <summary>
        /// Registra un restore en la bitácora.
        /// </summary>
        public void RegistrarRestore(int usuarioId, string rutaBackup)
        {
            _bitacoraMPP.RegistrarEvento("RESTORE", $"Restore ejecutado desde: {rutaBackup}", usuarioId);
        }

        /// <summary>
        /// Registra un evento genérico de creación.
        /// </summary>
        public void RegistrarAlta(int usuarioId, string entidad, string descripcion)
        {
            _bitacoraMPP.RegistrarEvento("ALTA", $"{entidad} creado: {descripcion}", usuarioId);
        }

        /// <summary>
        /// Registra un evento genérico de eliminación.
        /// </summary>
        public void RegistrarBaja(int usuarioId, string entidad, string descripcion)
        {
            _bitacoraMPP.RegistrarEvento("BAJA", $"{entidad} eliminado: {descripcion}", usuarioId);
        }

        /// <summary>
        /// Registra un evento genérico de modificación.
        /// </summary>
        public void RegistrarModificacion(int usuarioId, string entidad, string descripcion)
        {
            _bitacoraMPP.RegistrarEvento("MODIFICACION", $"{entidad} modificado: {descripcion}", usuarioId);
        }

        /// <summary>
        /// Obtiene todos los eventos de la bitácora.
        /// </summary>
        public List<BitacoraBE> ObtenerTodos()
        {
            return _bitacoraMPP.ObtenerTodos();
        }

        /// <summary>
        /// Obtiene eventos filtrando por acción.
        /// </summary>
        public List<BitacoraBE> ObtenerPorAccion(string accion)
        {
            return _bitacoraMPP.ObtenerPorAccion(accion);
        }

        /// <summary>
        /// Obtiene eventos de un usuario específico.
        /// </summary>
        public List<BitacoraBE> ObtenerPorUsuario(int usuarioId)
        {
            return _bitacoraMPP.ObtenerPorUsuario(usuarioId);
        }

        /// <summary>
        /// Obtiene eventos en un rango de fechas.
        /// </summary>
        public List<BitacoraBE> ObtenerPorFechas(DateTime desde, DateTime hasta)
        {
            return _bitacoraMPP.ObtenerPorFechas(desde, hasta);
        }
    }
}
