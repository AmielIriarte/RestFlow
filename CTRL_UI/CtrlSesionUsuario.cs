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
                if (_usuarioActual != null)
                {
                    return _usuarioActual;
                }
                throw new Exception("No hay un usuario logueado en la sesión actual.");
            }
        }

        public static void Iniciar(UsuarioBE usuario)
        {   // Inicializa la sesión con el usuario proporcionado
            if (usuario != null)
            {
                _usuarioActual = usuario;
            } else
            {
                throw new Exception($"Usuario inválido: {nameof(usuario)}");
            }
        }
    }
}
