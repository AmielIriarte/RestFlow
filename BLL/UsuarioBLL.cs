using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;
using Services;

namespace BLL
{
    /// <summary>
    /// Capa de lógica de negocio para gestión de usuarios.
    /// Maneja login, validación de credenciales y gestión de permisos.
    /// </summary>
    public class UsuarioBLL
    {
        private const string NombreAdministradorBase = "admin";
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
        /// Crea un nuevo usuario con contraseña encriptada.
        /// </summary>
        public void CrearUsuario(UsuarioBE usuario, int usuarioAdmin)
        {
            if (usuario == null)
                throw new InvalidOperationException("El usuario es invalido.");

            NormalizarDatosUsuario(usuario);

            if (string.IsNullOrWhiteSpace(usuario.Nombre) || string.IsNullOrWhiteSpace(usuario.Clave))
                throw new InvalidOperationException("El nombre y la contrasena son requeridos.");

            ValidarNombreDisponible(usuario.Nombre);

            usuario.ClaveEncriptada = false;
            usuario.EncriptarClave();
            _usuarioMPP.Crear(usuario);
            _bitacoraBLL.RegistrarAlta(usuarioAdmin, "Usuario", $"{usuario.Nombre}");
        }

        /// <summary>
        /// Actualiza un usuario existente.
        /// </summary>
        public void ActualizarUsuario(UsuarioBE usuario, int usuarioAdmin)
        {
            if (usuario == null)
                throw new InvalidOperationException("El usuario es invalido.");

            var usuarioActual = _usuarioMPP.ObtenerPorId(usuario.Id);
            if (usuarioActual == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            NormalizarDatosUsuario(usuario);

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                throw new InvalidOperationException("El nombre es requerido.");

            ValidarNombreDisponible(usuario.Nombre, usuario.Id);
            ValidarUsuarioProtegido(usuarioActual, usuario.Nombre, usuario.Activo, usuarioAdmin);

            if (string.IsNullOrWhiteSpace(usuario.Clave))
            {
                usuario.Clave = usuarioActual.Clave;
                usuario.ClaveEncriptada = usuarioActual.ClaveEncriptada;
            }
            else if (!usuario.ClaveEncriptada)
                usuario.EncriptarClave();

            _usuarioMPP.Actualizar(usuario);
            _bitacoraBLL.RegistrarModificacion(usuarioAdmin, "Usuario", $"{usuario.Nombre}");
        }

        /// <summary>
        /// Desactiva un usuario (baja lógica).
        /// </summary>
        public void DesactivarUsuario(int usuarioId, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            ValidarUsuarioProtegido(usuario, usuario.Nombre, false, usuarioAdmin);

            if (!usuario.Activo)
                throw new InvalidOperationException("El usuario ya se encuentra desactivado.");

            usuario.Activo = false;
            _usuarioMPP.Actualizar(usuario);
            _bitacoraBLL.RegistrarBaja(usuarioAdmin, "Usuario", $"{usuario.Nombre}");
        }

        private void ValidarNombreDisponible(string nombre, int usuarioIdExcluido = 0)
        {
            var existe = _usuarioMPP.ObtenerTodos().Any(u =>
                u.Id != usuarioIdExcluido
                && string.Equals(u.Nombre, nombre, StringComparison.OrdinalIgnoreCase));

            if (existe)
                throw new InvalidOperationException("Ya existe un usuario con ese nombre.");
        }

        private static void NormalizarDatosUsuario(UsuarioBE usuario)
        {
            usuario.Nombre = usuario.Nombre?.Trim();
            usuario.Telefono = usuario.Telefono?.Trim();
            usuario.Permisos = usuario.Permisos ?? new List<PermisoComponent>();
        }

        private static void ValidarUsuarioProtegido(
            UsuarioBE usuarioActual,
            string nombreNuevo,
            bool activo,
            int usuarioAdmin)
        {
            var esAdministradorBase = string.Equals(
                usuarioActual.Nombre,
                NombreAdministradorBase,
                StringComparison.OrdinalIgnoreCase);

            if (esAdministradorBase
                && !string.Equals(nombreNuevo, NombreAdministradorBase, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("El nombre del administrador base no puede modificarse.");

            if (!activo && esAdministradorBase)
                throw new InvalidOperationException("El administrador base no puede desactivarse.");

            if (!activo && usuarioActual.Id == usuarioAdmin)
                throw new InvalidOperationException("No puedes desactivar el usuario con el que iniciaste sesion.");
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
