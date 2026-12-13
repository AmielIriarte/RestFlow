using BE;
using Mapper;
using System.Collections.Generic;

namespace BLL
{
    /// <summary>
    /// Logica de negocio para la bitacora.
    /// </summary>
    public class BitacoraBLL
    {
        private readonly BitacoraMPP _bitacoraMPP;

        public BitacoraBLL()
        {
            _bitacoraMPP = new BitacoraMPP();
        }

        public void RegistrarLogin(int usuarioId, string nombreUsuario)
        {
            _bitacoraMPP.RegistrarEvento("LOGIN", $"Usuario '{nombreUsuario}' inició sesión", usuarioId);
        }

        public void RegistrarLogout(int usuarioId, string nombreUsuario)
        {
            _bitacoraMPP.RegistrarEvento("LOGOUT", $"Usuario '{nombreUsuario}' cerró sesión", usuarioId);
        }

        public void RegistrarBackup(int usuarioId, string ruta)
        {
            _bitacoraMPP.RegistrarEvento("BACKUP", $"Backup realizado en: {ruta}", usuarioId);
        }

        public void RegistrarRestore(int usuarioId, string rutaBackup)
        {
            _bitacoraMPP.RegistrarEvento("RESTORE", $"Restore ejecutado desde: {rutaBackup}", usuarioId);
        }

        public List<BitacoraBE> ObtenerTodos()
        {
            return _bitacoraMPP.ObtenerTodos();
        }
    }
}
