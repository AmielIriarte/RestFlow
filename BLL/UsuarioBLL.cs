using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    /// <summary>
    /// Capa de lógica de negocio para gestión de usuarios.
    /// Maneja login, validación de credenciales y gestión de permisos.
    /// </summary>
    public class UsuarioBLL
    {
        private readonly UsuarioMPP _usuarioMPP;
        private readonly BitacoraBLL _bitacoraBLL;

        public UsuarioBLL()
        {
            _usuarioMPP = new UsuarioMPP();
            _bitacoraBLL = new BitacoraBLL();
        }

        /// <summary>
        /// Valida las credenciales de un usuario.
        /// </summary>
        public UsuarioBE ValidarCredenciales(string nombreUsuario, string clave)
        {
            try
            {
                var usuarios = _usuarioMPP.ObtenerTodos();
                var usuario = usuarios.FirstOrDefault(u => u.Nombre == nombreUsuario && u.Activo);

                if (usuario == null)
                    return null;

                if (usuario.ValidarClave(clave))
                {
                    _bitacoraBLL.RegistrarLogin(usuario.Id, usuario.Nombre);
                    return usuario;
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al validar credenciales.", ex);
            }
        }

        /// <summary>
        /// Obtiene un usuario por ID.
        /// </summary>
        public UsuarioBE ObtenerPorId(int usuarioId)
        {
            return _usuarioMPP.ObtenerPorId(usuarioId);
        }

        /// <summary>
        /// Obtiene todos los usuarios activos.
        /// </summary>
        public List<UsuarioBE> ObtenerActivos()
        {
            return _usuarioMPP.ObtenerTodos().Where(u => u.Activo).ToList();
        }

        /// <summary>
        /// Obtiene todos los usuarios (incluyendo inactivos).
        /// </summary>
        public List<UsuarioBE> ObtenerTodos()
        {
            return _usuarioMPP.ObtenerTodos();
        }

        /// <summary>
        /// Crea un nuevo usuario con contraseña encriptada.
        /// </summary>
        public void CrearUsuario(UsuarioBE usuario, int usuarioAdmin)
        {
            if (string.IsNullOrEmpty(usuario.Nombre) || string.IsNullOrEmpty(usuario.Clave))
                throw new InvalidOperationException("El nombre y la contraseña son requeridos.");

            usuario.EncriptarClave();
            _usuarioMPP.Crear(usuario);
            _bitacoraBLL.RegistrarAlta(usuarioAdmin, "Usuario", $"{usuario.Nombre}");
        }

        /// <summary>
        /// Actualiza un usuario existente.
        /// </summary>
        public void ActualizarUsuario(UsuarioBE usuario, int usuarioAdmin)
        {
            if (usuario.ClaveEncriptada == false && !string.IsNullOrEmpty(usuario.Clave))
            {
                usuario.EncriptarClave();
            }

            _usuarioMPP.Actualizar(usuario);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Usuario", $"{usuario.Nombre}");
        }

        /// <summary>
        /// Desactiva un usuario (baja lógica).
        /// </summary>
        public void DesactivarUsuario(int usuarioId, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario != null)
            {
                usuario.Activo = false;
                _usuarioMPP.Actualizar(usuario);
                _bitacoraBLL.RegistrarBaja(usuarioAdmin, "Usuario", $"{usuario.Nombre}");
            }
        }

        /// <summary>
        /// Reactiva un usuario desactivado.
        /// </summary>
        public void ReactivarUsuario(int usuarioId, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario != null)
            {
                usuario.Activo = true;
                _usuarioMPP.Actualizar(usuario);
                _bitacoraBLL.RegistrarAlta(usuarioAdmin, "Usuario (reactivado)", $"{usuario.Nombre}");
            }
        }

        /// <summary>
        /// Cambia la contraseña de un usuario.
        /// </summary>
        public void CambiarClave(int usuarioId, string claveActual, string claveNueva, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            if (!usuario.ValidarClave(claveActual))
                throw new InvalidOperationException("La contraseña actual es incorrecta.");

            usuario.Clave = claveNueva;
            usuario.ClaveEncriptada = false;
            usuario.EncriptarClave();
            _usuarioMPP.Actualizar(usuario);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Usuario", $"Cambio de contraseña para {usuario.Nombre}");
        }

        /// <summary>
        /// Resetea la contraseña de un usuario (solo admin).
        /// </summary>
        public void ResetearClave(int usuarioId, string claveNueva, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            usuario.Clave = claveNueva;
            usuario.ClaveEncriptada = false;
            usuario.EncriptarClave();
            _usuarioMPP.Actualizar(usuario);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Usuario", $"Reseteo de contraseña para {usuario.Nombre}");
        }

        /// <summary>
        /// Obtiene la contraseña desencriptada de un usuario (solo para demostración).
        /// </summary>
        public string ObtenerClaveDesencriptada(int usuarioId, int usuarioSolicitante)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            _bitacoraBLL.RegistrarModificacion(usuarioSolicitante, "Usuario", $"Desencriptación de contraseña para {usuario.Nombre}");
            return usuario.ObtenerClaveDesencriptada();
        }
    }
}
