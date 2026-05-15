using BE;
using BLL;
using Mapper;
using Services;

namespace CTRL_UI
{
    public class CtrlLogin
    {
        private readonly UsuarioBLL _usuarioBLL = new();

        /// <summary>
        /// Valida las credenciales del usuario.
        /// Retorna el usuario si las credenciales son correctas, null en caso contrario.
        /// </summary>
        public UsuarioBE? ValidarLogin(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
            {
                return null;
            }

            return _usuarioBLL.ValidarCredenciales(usuario.Trim(), clave.Trim());
        }
    }
}
