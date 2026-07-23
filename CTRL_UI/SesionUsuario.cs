using System;
using BE;

namespace CTRL_UI
{
    public static class SesionUsuario
    {
        private static UsuarioBE _usuarioActual;

        public static UsuarioBE UsuarioActual
        {
            get
            {
                return _usuarioActual
                    ?? throw new InvalidOperationException("No hay un usuario logueado en la sesión actual.");
            }
        }

        public static void Iniciar(UsuarioBE usuario)
        {
            _usuarioActual = usuario ?? throw new ArgumentNullException(nameof(usuario));
        }

        public static void Cerrar()
        {
            _usuarioActual = null;
        }
    }
}
