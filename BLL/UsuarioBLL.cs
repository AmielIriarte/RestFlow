using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;
using Services;

namespace BLL
{
    /// <summary>
    /// Capa de l�gica de negocio para gesti�n de usuarios.
    /// Maneja login, validaci�n de credenciales y gesti�n de permisos.
    /// </summary>
    public class UsuarioBLL
    {
        private readonly UsuarioMPP _usuarioMPP;
        private readonly PermisoMPP _permisoMPP;
        private readonly BitacoraBLL _bitacoraBLL;

        public UsuarioBLL()
        {
            _usuarioMPP = new UsuarioMPP();
            _permisoMPP = new PermisoMPP();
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
                var usuario = usuarios.FirstOrDefault(u =>
                    string.Equals(u.Nombre, nombreUsuario, StringComparison.OrdinalIgnoreCase) && u.Activo);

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
        /// Crea un nuevo usuario con contrase�a encriptada.
        /// </summary>
        public void CrearUsuario(UsuarioBE usuario, int usuarioAdmin)
        {
            if (string.IsNullOrEmpty(usuario.Nombre) || string.IsNullOrEmpty(usuario.Clave))
                throw new InvalidOperationException("El nombre y la contrase�a son requeridos.");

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
        /// Desactiva un usuario (baja l�gica).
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
        /// Cambia la contrase�a de un usuario.
        /// </summary>
        public void CambiarClave(int usuarioId, string claveActual, string claveNueva, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            if (!usuario.ValidarClave(claveActual))
                throw new InvalidOperationException("La contrase�a actual es incorrecta.");

            usuario.Clave = claveNueva;
            usuario.ClaveEncriptada = false;
            usuario.EncriptarClave();
            _usuarioMPP.Actualizar(usuario);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Usuario", $"Cambio de contrase�a para {usuario.Nombre}");
        }

        /// <summary>
        /// Resetea la contrase�a de un usuario (solo admin).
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
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Usuario", $"Reseteo de contrase�a para {usuario.Nombre}");
        }

        /// <summary>
        /// Obtiene la contrase�a desencriptada de un usuario (solo para demostraci�n).
        /// </summary>
        public string ObtenerClaveDesencriptada(int usuarioId, int usuarioSolicitante)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            _bitacoraBLL.RegistrarModificacion(usuarioSolicitante, "Usuario", $"Desencriptaci�n de contrase�a para {usuario.Nombre}");
            return usuario.ObtenerClaveDesencriptada();
        }

        public List<Rol> ObtenerRoles()
        {
            return _permisoMPP.ObtenerRoles();
        }

        public List<PermisoSimple> ObtenerPermisos()
        {
            return _permisoMPP.ObtenerPermisos();
        }

        public List<PermisoComponent> ObtenerPermisosDelRol(int rolId)
        {
            var rol = _permisoMPP.ObtenerRolPorId(rolId);
            return rol?.ObtenerPermisos() ?? new List<PermisoComponent>();
        }

        public List<PermisoComponent> ObtenerPermisosDelUsuario(int usuarioId)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            return usuario?.Permisos ?? new List<PermisoComponent>();
        }

        public void CrearRol(string nombreRol, int usuarioAdmin)
        {
            if (string.IsNullOrWhiteSpace(nombreRol))
                throw new InvalidOperationException("El nombre del rol es requerido.");

            var roles = _permisoMPP.ObtenerRoles();
            var rol = new Rol(nombreRol) { Id = roles.Any() ? roles.Max(r => r.Id) + 1 : 1 };
            _permisoMPP.GuardarRol(rol);
            _bitacoraBLL.RegistrarAlta(usuarioAdmin, "Rol", rol.Nombre);
        }

        public void ActualizarRol(int rolId, string nombreRol, int usuarioAdmin)
        {
            if (string.IsNullOrWhiteSpace(nombreRol))
                throw new InvalidOperationException("El nombre del rol es requerido.");

            var rol = _permisoMPP.ObtenerRolPorId(rolId);
            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");

            rol.Nombre = nombreRol;
            _permisoMPP.ActualizarRol(rol);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Rol", rol.Nombre);
        }

        public void EliminarRol(int rolId, int usuarioAdmin)
        {
            _permisoMPP.EliminarRol(rolId);
            _bitacoraBLL.RegistrarBaja(usuarioAdmin, "Rol", $"Id {rolId}");
        }

        public void CrearPermiso(string nombrePermiso, int usuarioAdmin)
        {
            if (string.IsNullOrWhiteSpace(nombrePermiso))
                throw new InvalidOperationException("El nombre del permiso es requerido.");

            var permisos = _permisoMPP.ObtenerPermisos();
            var permiso = new PermisoSimple(nombrePermiso) { Id = permisos.Any() ? permisos.Max(p => p.Id) + 1 : 1 };
            _permisoMPP.GuardarPermiso(permiso);
            _bitacoraBLL.RegistrarAlta(usuarioAdmin, "Permiso", permiso.Nombre);
        }

        public void ActualizarPermiso(int permisoId, string nombrePermiso, int usuarioAdmin)
        {
            if (string.IsNullOrWhiteSpace(nombrePermiso))
                throw new InvalidOperationException("El nombre del permiso es requerido.");

            var permiso = _permisoMPP.ObtenerPermisoPorId(permisoId);
            if (permiso == null)
                throw new InvalidOperationException("Permiso no encontrado.");

            permiso.Nombre = nombrePermiso;
            _permisoMPP.ActualizarPermiso(permiso);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Permiso", permiso.Nombre);
        }

        public void EliminarPermiso(int permisoId, int usuarioAdmin)
        {
            _permisoMPP.EliminarPermiso(permisoId);
            _bitacoraBLL.RegistrarBaja(usuarioAdmin, "Permiso", $"Id {permisoId}");
        }

        public void AgregarPermisoARol(int rolId, int permisoId, int usuarioAdmin)
        {
            var rol = _permisoMPP.ObtenerRolPorId(rolId);
            var permiso = _permisoMPP.ObtenerPermisoPorId(permisoId);

            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");
            if (permiso == null)
                throw new InvalidOperationException("Permiso no encontrado.");

            rol.AgregarPermiso(permiso);
            _permisoMPP.ActualizarRol(rol);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Rol", $"Permiso {permiso.Nombre} agregado a {rol.Nombre}");
        }

        public void EliminarPermisoDeRol(int rolId, int permisoId, int usuarioAdmin)
        {
            var rol = _permisoMPP.ObtenerRolPorId(rolId);
            var permiso = _permisoMPP.ObtenerPermisoPorId(permisoId);

            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");
            if (permiso == null)
                throw new InvalidOperationException("Permiso no encontrado.");

            rol.EliminarPermiso(permiso);
            _permisoMPP.ActualizarRol(rol);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Rol", $"Permiso {permiso.Nombre} quitado de {rol.Nombre}");
        }

        public void AsignarRolAUsuario(int usuarioId, int rolId, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            var rol = _permisoMPP.ObtenerRolPorId(rolId);

            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");

            usuario.AgregarPermiso(rol);
            _usuarioMPP.Actualizar(usuario);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Usuario", $"Rol {rol.Nombre} asignado a {usuario.Nombre}");
        }

        public void EliminarRolDeUsuario(int usuarioId, int rolId, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            var rol = _permisoMPP.ObtenerRolPorId(rolId);

            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");

            usuario.EliminarPermiso(rol);
            _usuarioMPP.Actualizar(usuario);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Usuario", $"Rol {rol.Nombre} quitado de {usuario.Nombre}");
        }

        public void AsignarPermisoAUsuario(int usuarioId, int permisoId, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            var permiso = _permisoMPP.ObtenerPermisoPorId(permisoId);

            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
            if (permiso == null)
                throw new InvalidOperationException("Permiso no encontrado.");

            usuario.AgregarPermiso(permiso);
            _usuarioMPP.Actualizar(usuario);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Usuario", $"Permiso {permiso.Nombre} asignado a {usuario.Nombre}");
        }

        public void EliminarPermisoDeUsuario(int usuarioId, int permisoId, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            var permiso = _permisoMPP.ObtenerPermisoPorId(permisoId);

            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
            if (permiso == null)
                throw new InvalidOperationException("Permiso no encontrado.");

            usuario.EliminarPermiso(permiso);
            _usuarioMPP.Actualizar(usuario);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Usuario", $"Permiso {permiso.Nombre} quitado de {usuario.Nombre}");
        }
    }
}
