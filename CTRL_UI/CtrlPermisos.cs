using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using BLL;
using Services;

namespace CTRL_UI
{
    /// <summary>
    /// Controlador para la gestión de usuarios y permisos.
    /// Maneja ABM de usuarios, asignación de permisos y encriptación de contraseñas.
    /// </summary>
    public class CtrlPermisos
    {
        private readonly UsuarioBLL _usuarioBLL;
        private readonly BitacoraBLL _bitacoraBLL;
        private readonly UsuarioBE _usuarioAdmin;

        public CtrlPermisos(UsuarioBE usuarioAdmin)
        {
            _usuarioBLL = new UsuarioBLL();
            _bitacoraBLL = new BitacoraBLL();
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
        }

        // ==================== GESTIÓN DE USUARIOS ====================

        /// <summary>
        /// Obtiene todos los usuarios activos.
        /// </summary>
        public List<UsuarioBE> ObtenerUsuarios()
        {
            return _usuarioBLL.ObtenerActivos();
        }

        /// <summary>
        /// Obtiene todos los usuarios incluyendo inactivos.
        /// </summary>
        public List<UsuarioBE> ObtenerTodosLosUsuarios()
        {
            return _usuarioBLL.ObtenerTodos();
        }

        /// <summary>
        /// Crea un nuevo usuario con contraseña encriptada.
        /// </summary>
        public void CrearUsuario(string nombre, string telefono, string clave, List<PermisoComponent> permisos)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new InvalidOperationException("El nombre del usuario es requerido.");

            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 4)
                throw new InvalidOperationException("La contraseña debe tener al menos 4 caracteres.");

            var usuarioExistente = _usuarioBLL.ObtenerTodos().FirstOrDefault(u => u.Nombre == nombre);
            if (usuarioExistente != null)
                throw new InvalidOperationException("Ya existe un usuario con ese nombre.");

            var nuevoUsuario = new UsuarioBE
            {
                Nombre = nombre,
                Clave = clave,
                ClaveEncriptada = false,
                Activo = true
            };

            if (!string.IsNullOrEmpty(telefono))
                nuevoUsuario.Telefono = telefono;

            if (permisos != null && permisos.Count > 0)
            {
                foreach (var permiso in permisos)
                {
                    nuevoUsuario.AgregarPermiso(permiso);
                }
            }

            _usuarioBLL.CrearUsuario(nuevoUsuario, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Actualiza un usuario existente.
        /// </summary>
        public void ActualizarUsuario(UsuarioBE usuario)
        {
            if (usuario == null)
                throw new InvalidOperationException("Usuario inválido.");

            _usuarioBLL.ActualizarUsuario(usuario, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Desactiva un usuario (baja lógica).
        /// </summary>
        public void DesactivarUsuario(int usuarioId)
        {
            _usuarioBLL.DesactivarUsuario(usuarioId, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Reactiva un usuario desactivado.
        /// </summary>
        public void ReactivarUsuario(int usuarioId)
        {
            _usuarioBLL.ReactivarUsuario(usuarioId, _usuarioAdmin.Id);
        }

        // ==================== GESTIÓN DE CONTRASEÑAS ====================

        /// <summary>
        /// Obtiene la contraseña desencriptada de un usuario (solo para demostración).
        /// Registra en bitácora.
        /// </summary>
        public string ObtenerClaveDesencriptada(int usuarioId)
        {
            return _usuarioBLL.ObtenerClaveDesencriptada(usuarioId, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Cambia la contraseña de un usuario.
        /// </summary>
        public void CambiarClave(int usuarioId, string claveActual, string claveNueva)
        {
            if (string.IsNullOrWhiteSpace(claveNueva) || claveNueva.Length < 4)
                throw new InvalidOperationException("La nueva contraseña debe tener al menos 4 caracteres.");

            _usuarioBLL.CambiarClave(usuarioId, claveActual, claveNueva, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Resetea la contraseña de un usuario (solo admin).
        /// </summary>
        public void ResetearClave(int usuarioId, string claveNueva)
        {
            if (string.IsNullOrWhiteSpace(claveNueva) || claveNueva.Length < 4)
                throw new InvalidOperationException("La nueva contraseña debe tener al menos 4 caracteres.");

            _usuarioBLL.ResetearClave(usuarioId, claveNueva, _usuarioAdmin.Id);
        }

        // ==================== GESTIÓN DE PERMISOS ====================

        /// <summary>
        /// Obtiene todos los permisos simples disponibles en el sistema.
        /// </summary>
        public List<PermisoSimple> ObtenerPermisosSimples()
        {
            return new List<PermisoSimple>
            {
                new PermisoSimple("GestionarUsuarios") { Id = 1 },
                new PermisoSimple("GestionarPermisos") { Id = 2 },
                new PermisoSimple("RealizarBackup") { Id = 3 },
                new PermisoSimple("RealizarRestore") { Id = 4 },
                new PermisoSimple("VerBitacora") { Id = 5 },
                new PermisoSimple("TomarPedido") { Id = 6 },
                new PermisoSimple("PrepararPedido") { Id = 7 },
                new PermisoSimple("GenerarFactura") { Id = 8 },
                new PermisoSimple("GenerarDashboard") { Id = 9 },
                new PermisoSimple("GestionarStock") { Id = 10 },
                new PermisoSimple("GestionarProveedores") { Id = 11 },
                new PermisoSimple("ReservarMesa") { Id = 12 },
                new PermisoSimple("GestionarClientes") { Id = 13 }
            };
        }

        /// <summary>
        /// Crea un rol con los permisos especificados.
        /// </summary>
        public Rol CrearRol(string nombreRol, List<PermisoComponent> permisos)
        {
            var rol = new Rol(nombreRol);

            if (permisos != null && permisos.Count > 0)
            {
                foreach (var permiso in permisos)
                {
                    rol.AgregarPermiso(permiso);
                }
            }

            return rol;
        }

        /// <summary>
        /// Agrega un permiso a un usuario.
        /// </summary>
        public void AgregarPermisoAUsuario(int usuarioId, PermisoComponent permiso)
        {
            var usuario = _usuarioBLL.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            usuario.AgregarPermiso(permiso);
            _usuarioBLL.ActualizarUsuario(usuario, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Quita un permiso de un usuario.
        /// </summary>
        public void QuitarPermisoDeUsuario(int usuarioId, PermisoComponent permiso)
        {
            var usuario = _usuarioBLL.ObtenerPorId(usuarioId);
            if (usuario == null)
                throw new InvalidOperationException("Usuario no encontrado.");

            usuario.EliminarPermiso(permiso);
            _usuarioBLL.ActualizarUsuario(usuario, _usuarioAdmin.Id);
        }

        /// <summary>
        /// Obtiene todos los permisos de un usuario (simples y compuestos).
        /// </summary>
        public List<PermisoComponent> ObtenerPermisosDelUsuario(int usuarioId)
        {
            var usuario = _usuarioBLL.ObtenerPorId(usuarioId);
            if (usuario == null)
                return new List<PermisoComponent>();

            return usuario.Permisos;
        }

        /// <summary>
        /// Obtiene todos los permisos simples que tiene un usuario (incluyendo los de los roles).
        /// </summary>
        public List<PermisoSimple> ObtenerPermisosSimpleDelUsuario(int usuarioId)
        {
            var permisos = new List<PermisoSimple>();
            var usuario = _usuarioBLL.ObtenerPorId(usuarioId);

            if (usuario == null)
                return permisos;

            foreach (var permiso in usuario.Permisos)
            {
                if (permiso is PermisoSimple permisoSimple)
                {
                    permisos.Add(permisoSimple);
                }
                else if (permiso is Rol rol)
                {
                    // Obtener permisos simples del rol recursivamente
                    permisos.AddRange(ObtenerPermisosSimpleDelRol(rol));
                }
            }

            return permisos.Distinct().ToList();
        }

        /// <summary>
        /// Obtiene recursivamente todos los permisos simples de un rol.
        /// </summary>
        private List<PermisoSimple> ObtenerPermisosSimpleDelRol(Rol rol)
        {
            var permisos = new List<PermisoSimple>();

            foreach (var permiso in rol.ObtenerPermisos())
            {
                if (permiso is PermisoSimple permisoSimple)
                {
                    permisos.Add(permisoSimple);
                }
                else if (permiso is Rol rolAnidado)
                {
                    permisos.AddRange(ObtenerPermisosSimpleDelRol(rolAnidado));
                }
            }

            return permisos;
        }
    }
}
