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
                    SincronizarPermisosUsuario(usuario);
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
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            SincronizarPermisosUsuario(usuario);
            return usuario;
        }

        /// <summary>
        /// Obtiene todos los usuarios activos.
        /// </summary>
        public List<UsuarioBE> ObtenerActivos()
        {
            var usuarios = _usuarioMPP.ObtenerTodos().Where(u => u.Activo).ToList();
            foreach (var usuario in usuarios)
                SincronizarPermisosUsuario(usuario);

            return usuarios;
        }

        /// <summary>
        /// Obtiene todos los usuarios (incluyendo inactivos).
        /// </summary>
        public List<UsuarioBE> ObtenerTodos()
        {
            var usuarios = _usuarioMPP.ObtenerTodos();
            foreach (var usuario in usuarios)
                SincronizarPermisosUsuario(usuario);

            return usuarios;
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
        }

        /// <summary>
        /// Obtiene la contraseña desencriptada de un usuario (solo para demostración).
        /// </summary>
        public string ObtenerClaveDesencriptada(int usuarioId, int usuarioSolicitante)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            return usuario.ObtenerClaveDesencriptada();
        }

        public List<Rol> ObtenerRoles()
        {
            var rolesCatalogo = _permisoMPP.ObtenerRoles();
            var permisosCatalogo = _permisoMPP.ObtenerPermisos();

            return rolesCatalogo
                .Select(rol => ClonarRolResuelto(rol, rolesCatalogo, permisosCatalogo))
                .ToList();
        }

        public List<PermisoSimple> ObtenerPermisos()
        {
            return _permisoMPP.ObtenerPermisos();
        }

        public List<PermisoComponent> ObtenerPermisosDelRol(int rolId)
        {
            var rol = _permisoMPP.ObtenerRolPorId(rolId);
            return SincronizarRolConCatalogo(rol)?.ObtenerPermisos() ?? new List<PermisoComponent>();
        }

        public List<PermisoComponent> ObtenerPermisosDelUsuario(int usuarioId)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            SincronizarPermisosUsuario(usuario);
            return usuario?.Permisos ?? new List<PermisoComponent>();
        }

        public void CrearRol(string nombreRol, int usuarioAdmin)
        {
            if (string.IsNullOrWhiteSpace(nombreRol))
                throw new InvalidOperationException("El nombre del rol es requerido.");

            var roles = _permisoMPP.ObtenerRoles();
            var rol = new Rol(nombreRol) { Id = roles.Any() ? roles.Max(r => r.Id) + 1 : 1 };
            _permisoMPP.GuardarRol(rol);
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
        }

        public void EliminarRol(int rolId, int usuarioAdmin)
        {
            _permisoMPP.EliminarRol(rolId);
        }

        public void CrearPermiso(string nombrePermiso, int usuarioAdmin)
        {
            if (string.IsNullOrWhiteSpace(nombrePermiso))
                throw new InvalidOperationException("El nombre del permiso es requerido.");

            var permisos = _permisoMPP.ObtenerPermisos();
            var permiso = new PermisoSimple(nombrePermiso) { Id = permisos.Any() ? permisos.Max(p => p.Id) + 1 : 1 };
            _permisoMPP.GuardarPermiso(permiso);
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
        }

        public void EliminarPermiso(int permisoId, int usuarioAdmin)
        {
            _permisoMPP.EliminarPermiso(permisoId);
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
        }

        public void AgregarRolARol(int rolPadreId, int rolHijoId, int usuarioAdmin)
        {
            if (rolPadreId == rolHijoId)
                throw new InvalidOperationException("Un rol no puede asociarse a sí mismo.");

            var rolPadre = _permisoMPP.ObtenerRolPorId(rolPadreId);
            var rolHijo = _permisoMPP.ObtenerRolPorId(rolHijoId);

            if (rolPadre == null)
                throw new InvalidOperationException("Rol padre no encontrado.");
            if (rolHijo == null)
                throw new InvalidOperationException("Rol hijo no encontrado.");

            if (RolContieneRol(rolHijo, rolPadreId))
                throw new InvalidOperationException("No se puede generar una relación circular entre roles.");

            rolPadre.AgregarPermiso(rolHijo);
            _permisoMPP.ActualizarRol(rolPadre);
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
        }

        public void EliminarRolDeRol(int rolPadreId, int rolHijoId, int usuarioAdmin)
        {
            var rolPadre = _permisoMPP.ObtenerRolPorId(rolPadreId);
            var rolHijo = _permisoMPP.ObtenerRolPorId(rolHijoId);

            if (rolPadre == null)
                throw new InvalidOperationException("Rol padre no encontrado.");
            if (rolHijo == null)
                throw new InvalidOperationException("Rol hijo no encontrado.");

            rolPadre.EliminarPermiso(rolHijo);
            _permisoMPP.ActualizarRol(rolPadre);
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
        }

        private void SincronizarPermisosUsuario(UsuarioBE usuario)
        {
            if (usuario?.Permisos == null)
                return;

            var rolesCatalogo = _permisoMPP.ObtenerRoles();
            var permisosCatalogo = _permisoMPP.ObtenerPermisos();
            usuario.Permisos = usuario.Permisos
                .Select(componente => ClonarComponenteResuelto(componente, rolesCatalogo, permisosCatalogo))
                .Where(componente => componente != null)
                .ToList();
        }

        private Rol SincronizarRolConCatalogo(Rol rol)
        {
            return ClonarRolResuelto(rol, _permisoMPP.ObtenerRoles(), _permisoMPP.ObtenerPermisos());
        }

        private PermisoComponent ClonarComponenteResuelto(
            PermisoComponent componente,
            List<Rol> rolesCatalogo,
            List<PermisoSimple> permisosCatalogo)
        {
            if (componente is Rol rol)
                return ClonarRolResuelto(rol, rolesCatalogo, permisosCatalogo);

            if (componente is PermisoSimple permiso)
                return ClonarPermisoResuelto(permiso, permisosCatalogo);

            return null;
        }

        private Rol ClonarRolResuelto(Rol rol, List<Rol> rolesCatalogo, List<PermisoSimple> permisosCatalogo)
        {
            if (rol == null)
                return null;

            var rolCatalogo = rolesCatalogo
                .FirstOrDefault(r => r.Id == rol.Id
                    || string.Equals(r.Nombre, rol.Nombre, StringComparison.OrdinalIgnoreCase));

            var origen = rolCatalogo ?? rol;
            var copia = new Rol(origen.Nombre) { Id = origen.Id };

            foreach (var permiso in origen.ObtenerPermisos())
            {
                PermisoComponent componente = permiso is Rol rolHijo
                    ? ClonarRolLocal(rolHijo, rolesCatalogo, permisosCatalogo, new HashSet<int> { copia.Id })
                    : ClonarPermisoResuelto(permiso as PermisoSimple, permisosCatalogo);

                if (componente != null)
                    copia.AgregarPermiso(componente);
            }

            return copia;
        }

        private Rol ClonarRolLocal(
            Rol rol,
            List<Rol> rolesCatalogo,
            List<PermisoSimple> permisosCatalogo,
            HashSet<int> rolesVisitados)
        {
            if (rol == null)
                return null;

            if (rolesVisitados.Contains(rol.Id))
                return new Rol(rol.Nombre) { Id = rol.Id };

            var nuevaRuta = new HashSet<int>(rolesVisitados) { rol.Id };
            var rolCatalogo = rolesCatalogo
                .FirstOrDefault(r => r.Id == rol.Id
                    || string.Equals(r.Nombre, rol.Nombre, StringComparison.OrdinalIgnoreCase));
            var origen = rolCatalogo ?? rol;
            var copia = new Rol(origen.Nombre) { Id = origen.Id };

            foreach (var permiso in origen.ObtenerPermisos())
            {
                PermisoComponent componente = permiso is Rol rolHijo
                    ? ClonarRolLocal(rolHijo, rolesCatalogo, permisosCatalogo, nuevaRuta)
                    : ClonarPermisoResuelto(permiso as PermisoSimple, permisosCatalogo);

                if (componente != null)
                    copia.AgregarPermiso(componente);
            }

            return copia;
        }

        private PermisoSimple ClonarPermisoResuelto(PermisoSimple permiso, List<PermisoSimple> permisosCatalogo)
        {
            if (permiso == null)
                return null;

            var permisoCatalogo = permisosCatalogo
                .FirstOrDefault(p => p.Id == permiso.Id
                    || string.Equals(p.Nombre, permiso.Nombre, StringComparison.OrdinalIgnoreCase));

            var origen = permisoCatalogo ?? permiso;
            return new PermisoSimple(origen.Nombre) { Id = origen.Id };
        }

        private static bool RolContieneRol(Rol rol, int rolBuscadoId)
        {
            if (rol == null)
                return false;

            foreach (var componente in rol.ObtenerPermisos())
            {
                if (componente is not Rol rolHijo)
                    continue;

                if (rolHijo.Id == rolBuscadoId || RolContieneRol(rolHijo, rolBuscadoId))
                    return true;
            }

            return false;
        }
    }
}
