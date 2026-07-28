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
        public const string NombreAdministradorBase = "admin";
        private static readonly IEncriptacionService ServicioEncriptacion = new EncriptacionService();

        private readonly UsuarioMPP _usuarioMPP;
        private readonly RolBLL _rolBLL;
        private readonly PermisoSimpleBLL _permisoSimpleBLL;
        private readonly BitacoraBLL _bitacoraBLL;

        public UsuarioBLL()
        {
            _usuarioMPP = new UsuarioMPP();
            _rolBLL = new RolBLL();
            _permisoSimpleBLL = new PermisoSimpleBLL();
            _bitacoraBLL = new BitacoraBLL();
        }

        public static void EncriptarClave(UsuarioBE usuario)
        {
            if (usuario == null || string.IsNullOrEmpty(usuario.Clave))
                return;

            if (usuario.ClaveEncriptada && ServicioEncriptacion.TieneFormatoTripleDes(usuario.Clave))
                return;

            var clavePlana = usuario.ClaveEncriptada
                ? ServicioEncriptacion.Desencriptar(usuario.Clave)
                : usuario.Clave;

            usuario.Clave = ServicioEncriptacion.Encriptar(clavePlana);
            usuario.ClaveEncriptada = true;
        }

        public static string ObtenerClaveDesencriptada(UsuarioBE usuario)
        {
            if (usuario == null)
                return string.Empty;

            return usuario.ClaveEncriptada && !string.IsNullOrEmpty(usuario.Clave)
                ? ServicioEncriptacion.Desencriptar(usuario.Clave)
                : usuario.Clave;
        }

        public static bool ValidarClave(UsuarioBE usuario, string claveIntento)
        {
            if (usuario == null)
                return false;

            return usuario.ClaveEncriptada
                ? ObtenerClaveDesencriptada(usuario) == claveIntento
                : usuario.Clave == claveIntento;
        }

        public static UsuarioBE CrearReferencia(UsuarioBE usuario)
        {
            if (usuario == null)
                return null;

            return new UsuarioBE
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre?.Trim() ?? string.Empty,
                Telefono = usuario.Telefono?.Trim() ?? string.Empty,
                Clave = string.Empty,
                ClaveEncriptada = false,
                Activo = usuario.Activo,
                Permisos = new List<PermisosComposite>()
            };
        }

        public static bool TienePermiso(UsuarioBE usuario, string nombrePermiso)
        {
            return ObtenerTodosPermisosSimples(usuario)
                .Any(p => PermisosSistemaBE.PermisosEquivalentes(p, nombrePermiso));
        }

        public static List<string> ObtenerTodosPermisosSimples(UsuarioBE usuario)
        {
            var permisosSimples = new List<string>();

            foreach (var permiso in usuario?.Permisos ?? new List<PermisosComposite>())
            {
                if (permiso is PermisoSimpleBE permisoSimple)
                    permisosSimples.Add(permisoSimple.Nombre);
                else if (permiso is RolBE rol)
                    ObtenerPermisosSimplesDe(rol, permisosSimples);
            }

            return permisosSimples.Distinct().ToList();
        }

        public static void AgregarPermiso(UsuarioBE usuario, PermisosComposite permiso)
        {
            if (usuario == null || permiso == null)
                return;

            usuario.Permisos ??= new List<PermisosComposite>();

            if (!usuario.Permisos.Any(x => x.Id == permiso.Id && x.GetType() == permiso.GetType()))
                usuario.Permisos.Add(permiso);
        }

        public static void EliminarPermiso(UsuarioBE usuario, PermisosComposite permiso)
        {
            if (usuario?.Permisos == null || permiso == null)
                return;

            usuario.Permisos.RemoveAll(x => x.Id == permiso.Id && x.GetType() == permiso.GetType());
        }

        private static void ObtenerPermisosSimplesDe(RolBE rol, List<string> permisosSimples)
        {
            foreach (var permiso in rol?.ObtenerComponentes() ?? new List<PermisosComposite>())
            {
                if (permiso is PermisoSimpleBE permisoSimple)
                    permisosSimples.Add(permisoSimple.Nombre);
                else if (permiso is RolBE rolAnidado)
                    ObtenerPermisosSimplesDe(rolAnidado, permisosSimples);
            }
        }

        private static bool RolCoincideORolAnidado(RolBE rol, string nombreRol)
        {
            if (rol == null)
                return false;

            if (string.Equals(rol.Nombre, nombreRol, StringComparison.OrdinalIgnoreCase))
                return true;

            return rol.ObtenerComponentes()
                .OfType<RolBE>()
                .Any(rolAnidado => RolCoincideORolAnidado(rolAnidado, nombreRol));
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

                if (ValidarClave(usuario, clave))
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
        /// Obtiene todos los usuarios (incluyendo inactivos).
        /// </summary>
        public List<UsuarioBE> ObtenerTodos()
        {
            var usuarios = _usuarioMPP.ObtenerTodos();
            SincronizarPermisosUsuarios(usuarios);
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
            EncriptarClave(usuario);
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
                EncriptarClave(usuario);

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
            usuario.Permisos = usuario.Permisos ?? new List<PermisosComposite>();
        }

        private void ValidarUsuarioProtegido(
            UsuarioBE usuarioActual,
            string nombreNuevo,
            bool activo,
            int usuarioAdmin)
        {
            var nombreAdministradorBase = ObtenerNombreAdministradorBase();
            var esAdministradorBase = string.Equals(
                usuarioActual.Nombre,
                nombreAdministradorBase,
                StringComparison.OrdinalIgnoreCase);

            if (esAdministradorBase && !string.Equals(nombreNuevo, nombreAdministradorBase, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("El nombre del administrador base no puede modificarse.");

            if (!activo && esAdministradorBase)
                throw new InvalidOperationException("El administrador base no puede desactivarse.");

            if (!activo && usuarioActual.Id == usuarioAdmin)
                throw new InvalidOperationException("No puedes desactivar el usuario con el que iniciaste sesion.");
        }

        private string ObtenerNombreAdministradorBase()
        {
            return NombreAdministradorBase;
        }

        /// <summary>
        /// Obtiene la contraseña desencriptada de un usuario (solo para demostración).
        /// </summary>
        public string ObtenerClaveDesencriptada(int usuarioId, int usuarioSolicitante)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            return ObtenerClaveDesencriptada(usuario);
        }

        public List<RolBE> ObtenerRoles()
        {
            return _rolBLL.ObtenerRoles();
        }

        public List<PermisoSimpleBE> ObtenerPermisos()
        {
            return _permisoSimpleBLL.ObtenerTodos();
        }

        public List<PermisosComposite> ObtenerPermisosDelRol(int rolId)
        {
            return _rolBLL.ObtenerPermisosDelRol(rolId);
        }

        public List<PermisosComposite> ObtenerPermisosDelUsuario(int usuarioId)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            SincronizarPermisosUsuario(usuario);
            return usuario?.Permisos ?? new List<PermisosComposite>();
        }

        public bool EsUsuarioAdministradorBase(UsuarioBE usuario)
        {
            var nombreAdministradorBase = ObtenerNombreAdministradorBase();
            return usuario != null
                && !string.IsNullOrWhiteSpace(nombreAdministradorBase)
                && string.Equals(usuario.Nombre, nombreAdministradorBase, StringComparison.OrdinalIgnoreCase);
        }

        public void CrearRol(string nombreRol, int usuarioAdmin)
        {
            _rolBLL.CrearRol(nombreRol, usuarioAdmin);
        }

        public void ActualizarRol(int rolId, string nombreRol, int usuarioAdmin)
        {
            _rolBLL.ActualizarRol(rolId, nombreRol, usuarioAdmin);
        }

        public void EliminarRol(int rolId, int usuarioAdmin)
        {
            _rolBLL.EliminarRol(rolId, usuarioAdmin);
        }

        public void AgregarPermisoARol(int rolId, int permisoId, int usuarioAdmin)
        {
            _rolBLL.AgregarPermisoARol(rolId, permisoId, usuarioAdmin);
        }

        public void AgregarRolARol(int rolPadreId, int rolHijoId, int usuarioAdmin)
        {
            if (rolPadreId == rolHijoId)
                throw new InvalidOperationException("Un rol no puede asociarse a sí mismo.");

            var rolPadre = _rolBLL.ObtenerRolPorId(rolPadreId);
            var rolHijo = _rolBLL.ObtenerRolPorId(rolHijoId);

            if (rolPadre == null)
                throw new InvalidOperationException("Rol padre no encontrado.");
            if (rolHijo == null)
                throw new InvalidOperationException("Rol hijo no encontrado.");

            if (RolContieneRol(rolHijo, rolPadreId))
                throw new InvalidOperationException("No se puede generar una relación circular entre roles.");

            rolPadre.AgregarComponente(rolHijo);
            _rolBLL.ActualizarRolCompleto(rolPadre);
        }

        public void EliminarPermisoDeRol(int rolId, int permisoId, int usuarioAdmin)
        {
            var rol = _rolBLL.ObtenerRolPorId(rolId);
            var permiso = _permisoSimpleBLL.ObtenerPorIdOCatalogoSistema(permisoId);

            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");
            if (permiso == null)
                throw new InvalidOperationException("Permiso no encontrado.");

            rol.EliminarComponente(permiso);
            _rolBLL.ActualizarRolCompleto(rol);
        }

        public void EliminarRolDeRol(int rolPadreId, int rolHijoId, int usuarioAdmin)
        {
            var rolPadre = _rolBLL.ObtenerRolPorId(rolPadreId);
            var rolHijo = _rolBLL.ObtenerRolPorId(rolHijoId);

            if (rolPadre == null)
                throw new InvalidOperationException("Rol padre no encontrado.");
            if (rolHijo == null)
                throw new InvalidOperationException("Rol hijo no encontrado.");

            rolPadre.EliminarComponente(rolHijo);
            _rolBLL.ActualizarRolCompleto(rolPadre);
        }

        public void AsignarRolAUsuario(int usuarioId, int rolId, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            var rol = _rolBLL.ObtenerRolPorId(rolId);

            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");

            AgregarPermiso(usuario, rol);
            _usuarioMPP.Actualizar(usuario);
        }

        public void EliminarRolDeUsuario(int usuarioId, int rolId, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            var rol = _rolBLL.ObtenerRolPorId(rolId);

            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");

            EliminarPermiso(usuario, rol);
            _usuarioMPP.Actualizar(usuario);
        }

        public void AsignarPermisoAUsuario(int usuarioId, int permisoId, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            var permiso = _permisoSimpleBLL.ObtenerPorIdOCatalogoSistema(permisoId);

            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
            if (permiso == null)
                throw new InvalidOperationException("Permiso no encontrado.");

            AgregarPermiso(usuario, permiso);
            _usuarioMPP.Actualizar(usuario);
        }

        public void EliminarPermisoDeUsuario(int usuarioId, int permisoId, int usuarioAdmin)
        {
            var usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            var permiso = _permisoSimpleBLL.ObtenerPorIdOCatalogoSistema(permisoId);

            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");
            if (permiso == null)
                throw new InvalidOperationException("Permiso no encontrado.");

            EliminarPermiso(usuario, permiso);
            _usuarioMPP.Actualizar(usuario);
        }

        private void SincronizarPermisosUsuario(UsuarioBE usuario)
        {
            if (usuario?.Permisos == null)
                return;

            SincronizarPermisosUsuario(
                usuario,
                _rolBLL.ObtenerRolesCatalogo(),
                _permisoSimpleBLL.ObtenerTodos());
        }

        private void SincronizarPermisosUsuarios(IEnumerable<UsuarioBE> usuarios)
        {
            if (usuarios == null)
                return;

            var rolesCatalogo = _rolBLL.ObtenerRolesCatalogo();
            var permisosCatalogo = _permisoSimpleBLL.ObtenerTodos();

            foreach (var usuario in usuarios)
                SincronizarPermisosUsuario(usuario, rolesCatalogo, permisosCatalogo);
        }

        private void SincronizarPermisosUsuario(
            UsuarioBE usuario,
            List<RolBE> rolesCatalogo,
            List<PermisoSimpleBE> permisosCatalogo)
        {
            if (usuario?.Permisos == null)
                return;

            usuario.Permisos = usuario.Permisos
                .Select(componente => _rolBLL.SincronizarComponenteConCatalogo(
                    componente,
                    rolesCatalogo,
                    permisosCatalogo))
                .Where(componente => componente != null)
                .ToList();
        }

        private static bool RolContieneRol(RolBE rol, int rolBuscadoId)
        {
            if (rol == null)
                return false;

            foreach (var componente in rol.ObtenerComponentes())
            {
                if (componente is not RolBE rolHijo)
                    continue;

                if (rolHijo.Id == rolBuscadoId || RolContieneRol(rolHijo, rolBuscadoId))
                    return true;
            }

            return false;
        }
    }
}
