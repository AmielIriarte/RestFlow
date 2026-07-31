using System;
using BE;

namespace CTRL_UI
{
    /// <summary>
    /// Clase estática para gestionar la sesión del usuario actual en la aplicación.
    /// </summary>
    public static class CtrlSesionUsuario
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
        {   // Inicializa la sesión con el usuario proporcionado
            _usuarioActual = usuario ?? throw new ArgumentNullException(nameof(usuario));
        }
    }
}
