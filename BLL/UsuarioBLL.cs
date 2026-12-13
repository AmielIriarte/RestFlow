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
        private readonly PermisosBLL _permisosBLL;
        private readonly BitacoraBLL _bitacoraBLL;

        public UsuarioBLL()
        {
            _usuarioMPP = new UsuarioMPP();
            _permisosBLL = new PermisosBLL();
            _bitacoraBLL = new BitacoraBLL();
        }

        public void EncriptarClave(UsuarioBE usuario)
        {
            if (usuario == null || string.IsNullOrEmpty(usuario.Clave))
            {
                return;
            }

            // Si la clave ya está encriptada y tiene el formato esperado, retorna
            if (usuario.ClaveEncriptada && ServicioEncriptacion.TieneFormatoTripleDes(usuario.Clave))
            {
                return;
            }

            // Si la clave está encriptada pero no tiene el formato esperado, se desencripta primero
            string clavePlana;
            if (usuario.ClaveEncriptada)
            {
                clavePlana = ServicioEncriptacion.Desencriptar(usuario.Clave);
            }
            else
            {
                clavePlana = usuario.Clave;
            }

            // Encripta la clave y marca como encriptada
            usuario.Clave = ServicioEncriptacion.Encriptar(clavePlana);
            usuario.ClaveEncriptada = true;
        }

        public string ObtenerClaveDesencriptada(UsuarioBE usuarioRef)
        {
            UsuarioBE usuario = _usuarioMPP.ObtenerPorId(usuarioRef?.Id ?? 0);

            if (usuario == null)
            {
                return string.Empty;
            }
            // Si la clave está encriptada y no es nula/vacía, se desencripta. Caso contrario, devuelve la clave tal cual
            if (usuario.ClaveEncriptada && !string.IsNullOrEmpty(usuario.Clave))
            {
                return ServicioEncriptacion.Desencriptar(usuario.Clave);
            } 
            else
            {
                return usuario.Clave;
            }
        }

        public bool ValidarClave(UsuarioBE usuario, string claveIntento)
        {
            if (usuario == null)
            {
                return false;
            }
            // Si la clave está encriptada, se compara la clave desencriptada con el intento. Caso contrario, se compara directamente
            if (usuario.ClaveEncriptada)
            {
                return ObtenerClaveDesencriptada(usuario) == claveIntento;
            }
            else
            {
                return usuario.Clave == claveIntento;
            }
        }

        /// <summary>
        /// Crea una referencia de usuario con solo los campos esenciales, sin incluir la clave ni los permisos
        /// </summary>
        /// <param name="usuario"></param>
        /// <returns></returns>
        public static UsuarioBE CrearReferencia(UsuarioBE usuario)
        {
            if (usuario == null)
            {
                return null;
            }

            return new UsuarioBE
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre ?? string.Empty,
                Telefono = usuario.Telefono ?? string.Empty,
                Activo = usuario.Activo,
            };
        }

        public static bool TienePermiso(UsuarioBE usuario, string nombrePermiso)
        {   // Verifica si el usuario tiene un permiso específico, considerando roles y permisos simples
            foreach (PermisoComposite permisoUsuario in usuario.ObtenerPermisos())
            {
                if (permisoUsuario.TienePermiso(nombrePermiso))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Agrega un permiso (simple o rol) a un usuario, evitando duplicados
        /// </summary>
        /// <param name="usuario"></param>
        /// <param name="permiso"></param>
        public static void AgregarPermiso(UsuarioBE usuario, PermisoComposite permiso)
        {
            if (usuario == null || permiso == null)
            {
                return;
            }

            bool tienePermiso = false;
            foreach (PermisoComposite permisoUsuario in usuario.ObtenerPermisos())
            {
                if (permisoUsuario is RolBE)
                {
                    if (permisoUsuario.Id == permiso.Id)
                    {
                        tienePermiso = true;
                        break;
                    }
                } 
                else 
                { 
                    if (permisoUsuario.TienePermiso(permiso.Nombre))
                    {
                        tienePermiso = true;
                        break;
                    }
                }
            }
            
            if (!tienePermiso)
            {
                usuario.AgregarPermiso(permiso);
            }
        }

        /// <summary>
        /// Valida las credenciales de un usuario.
        /// </summary>
        public UsuarioBE ValidarCredenciales(string nombreUsuario, string clave)
        {
            try
            {
                List<UsuarioBE> usuarios = _usuarioMPP.ObtenerActivos();
                UsuarioBE usuario = usuarios.FirstOrDefault(
                    u => string.Equals(u.Nombre, nombreUsuario, StringComparison.OrdinalIgnoreCase));

                if (usuario != null)
                {
                    if (ValidarClave(usuario, clave))
                    {
                        SincronizarPermisosUsuario(usuario);
                        _bitacoraBLL.RegistrarLogin(usuario.Id, usuario.Nombre);
                        return usuario;
                    }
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
            UsuarioBE usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            SincronizarPermisosUsuario(usuario);
            return usuario;
        }

        /// <summary>
        /// Obtiene todos los usuarios
        /// </summary>
        public List<UsuarioBE> ObtenerTodos()
        {
            List<UsuarioBE> usuarios = _usuarioMPP.ObtenerActivos();
            SincronizarPermisosDeUsuarios(usuarios);
            return usuarios;
        }

        /// <summary>
        /// Crea un nuevo usuario con contraseña encriptada.
        /// </summary>
        public void CrearUsuario(UsuarioBE usuario)
        {
            if (usuario == null)
            {
                throw new InvalidOperationException("El usuario es inválido.");
            }

            NormalizarDatosUsuario(usuario);

            if (string.IsNullOrWhiteSpace(usuario.Nombre) || string.IsNullOrWhiteSpace(usuario.Clave))
            {
                throw new InvalidOperationException("El nombre y la contraseña son requeridos.");
            }

            ValidarNombreDisponible(usuario.Nombre);

            usuario.Activo = true;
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
            {
                throw new InvalidOperationException("El usuario es invalido.");
            }

            UsuarioBE usuarioActual = _usuarioMPP.ObtenerPorId(usuario.Id);
            if (usuarioActual == null)
            {
                throw new InvalidOperationException("Usuario no encontrado.");
            }

            NormalizarDatosUsuario(usuario);

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
            {
                throw new InvalidOperationException("El nombre es requerido.");
            }

            ValidarNombreDisponible(usuario.Nombre, usuario.Id);
            ValidarUsuarioProtegido(usuarioActual, usuario.Activo, usuarioAdmin);

            if (string.IsNullOrWhiteSpace(usuario.Clave))
            {
                usuario.Clave = usuarioActual.Clave;
                usuario.ClaveEncriptada = usuarioActual.ClaveEncriptada;
            }
            else if (!usuario.ClaveEncriptada)
            {
                EncriptarClave(usuario);
            }

            usuario.Activo = true;
            _usuarioMPP.Actualizar(usuario);
        }

        /// <summary>
        /// Desactiva un usuario (baja lógica).
        /// </summary>
        public void DesactivarUsuario(int usuarioId, int usuarioAdmin)
        {
            UsuarioBE usuario = _usuarioMPP.ObtenerPorId(usuarioId);
            if (usuario == null)
            {
                throw new InvalidOperationException("Usuario no encontrado.");
            }

            ValidarUsuarioProtegido(usuario, false, usuarioAdmin);

            if (!usuario.Activo)
            {
                throw new InvalidOperationException("El usuario ya se encuentra desactivado.");
            }

            _usuarioMPP.Desactivar(usuario.Id);
        }

        private void ValidarNombreDisponible(string nombre, int usuarioIdExcluido = 0)
        {
            bool existe = _usuarioMPP.ObtenerActivos().Any(
                u => u.Id != usuarioIdExcluido && string.Equals(u.Nombre, nombre, StringComparison.OrdinalIgnoreCase));

            if (existe)
            {
                throw new InvalidOperationException("Ya existe un usuario con ese nombre.");
            }
        }

        private static void NormalizarDatosUsuario(UsuarioBE usuario)
        {
            usuario.Nombre = usuario.Nombre?.Trim();
            usuario.Telefono = usuario.Telefono?.Trim();
        }

        private void ValidarUsuarioProtegido(UsuarioBE usuarioActual, bool activo, int usuarioAdmin)
        {
            bool esAdministradorBase = string.Equals(
                usuarioActual.Nombre,
                NombreAdministradorBase,
                StringComparison.OrdinalIgnoreCase);

            if (!activo && esAdministradorBase)
            {
                throw new InvalidOperationException("El administrador base no puede desactivarse.");
            }

            if (!activo && usuarioActual.Id == usuarioAdmin)
            {
                throw new InvalidOperationException("No puedes desactivar el usuario con el que iniciaste sesión.");
            }
        }

        private UsuarioBE ObtenerUsuarioParaAsignaciones(UsuarioBE referencia)
        {
            UsuarioBE usuario = _usuarioMPP.ObtenerPorId(referencia?.Id ?? 0);

            if (usuario == null)
            {
                throw new InvalidOperationException("Usuario no encontrado.");
            }

            return usuario;
        }

        private void GuardarAsignacionesUsuario(UsuarioBE usuario)
        {
            usuario.Activo = true;
            _usuarioMPP.Actualizar(usuario);
        }

        public void AsignarRolAUsuario(UsuarioBE usuario, PermisoComposite rol)
        {
            usuario = ObtenerUsuarioParaAsignaciones(usuario);
            rol = _permisosBLL.ObtenerRolPorId(rol?.Id ?? 0);

            if (rol == null)
            {
                throw new InvalidOperationException("Rol no encontrado.");
            }

            AgregarPermiso(usuario, rol);
            GuardarAsignacionesUsuario(usuario);
        }

        public void EliminarRolDeUsuario(UsuarioBE usuario, PermisoComposite rol)
        {
            usuario = ObtenerUsuarioParaAsignaciones(usuario);

            if (rol == null)
            {
                throw new InvalidOperationException("Rol no encontrado.");
            }

            PermisoComposite rolEncontrado = null;
            foreach (PermisoComposite componente in usuario.ObtenerPermisos())
            {
                if (componente is RolBE && componente.Id == rol.Id)
                {
                    rolEncontrado = componente;
                    break;
                }
            }

            if (rolEncontrado == null)
            {
                throw new InvalidOperationException("Rol no encontrado.");
            }

            usuario.EliminarPermiso(rolEncontrado);
            GuardarAsignacionesUsuario(usuario);
        }

        public void AsignarPermisoAUsuario(UsuarioBE usuario, PermisoComposite permiso)
        {
            usuario = ObtenerUsuarioParaAsignaciones(usuario);
            permiso = _permisosBLL.ObtenerPermisoPorId(permiso?.Id ?? 0);

            if (permiso == null)
            {
                throw new InvalidOperationException("Permiso no encontrado.");
            }

            AgregarPermiso(usuario, permiso);
            GuardarAsignacionesUsuario(usuario);
        }

        public void EliminarPermisoDeUsuario(UsuarioBE usuario, PermisoComposite permiso)
        {
            usuario = ObtenerUsuarioParaAsignaciones(usuario);

            if (permiso == null)
            {
                throw new InvalidOperationException("Permiso no encontrado.");
            }

            PermisoComposite permisoEncontrado = null;
            foreach (PermisoComposite componente in usuario.ObtenerPermisos())
            {
                if (componente is PermisoSimpleBE && componente.Id == permiso.Id)
                {
                    permisoEncontrado = componente;
                    break;
                }
            }

            if (permisoEncontrado == null)
            {
                throw new InvalidOperationException("Permiso no encontrado.");
            }

            usuario.EliminarPermiso(permisoEncontrado);
            GuardarAsignacionesUsuario(usuario);
        }
        

        /// <summary>
        /// Sincroniza los permisos de una lista de usuarios con el catálogo de roles y permisos simples,
        /// eliminando cualquier permiso que ya no exista ahí.
        /// </summary>
        /// <param name="usuarios"></param>
        private void SincronizarPermisosDeUsuarios(IEnumerable<UsuarioBE> usuarios)
        {
            if (usuarios != null)
            {
                List<PermisoComposite> roles = _permisosBLL.ObtenerTodosRoles();
                List<PermisoComposite> permisos = _permisosBLL.ObtenerTodosPermisos();

                foreach (UsuarioBE usuario in usuarios)
                {
                    SincronizacionDePermisos(usuario, roles, permisos);
                }
            }
        }

        public void SincronizarPermisosDeTodos()
        {
            SincronizarPermisosDeUsuarios(_usuarioMPP.ObtenerTodos());
        }

        /// <summary>
        /// Sincroniza los permisos de un usuario con el catálogo de roles y permisos simples,
        /// eliminando cualquier permiso que ya no exista ahí.
        /// </summary>
        /// <param name="usuario"></param>
        private void SincronizarPermisosUsuario(UsuarioBE usuario)
        {
            if (usuario != null)
            {
                SincronizacionDePermisos(usuario, _permisosBLL.ObtenerTodosRoles(), _permisosBLL.ObtenerTodosPermisos());
            }
        }

        /// <summary>
        /// Similar al método SincronizarPermisosUsuario que permite pasar el catálogo de roles y permisos 
        /// simples como parámetros, evitando la necesidad de obtenerlos dentro del método.
        /// </summary>
        /// <param name="usuario"></param>
        /// <param name="rolesCatalogo"></param>
        /// <param name="permisosCatalogo"></param>
        private void SincronizacionDePermisos(
            UsuarioBE usuario, List<PermisoComposite> rolesCatalogo, List<PermisoComposite> permisosCatalogo)
        {
            if (usuario != null)
            {
                List<PermisoComposite> anteriores = usuario.ObtenerPermisos();
                List<PermisoComposite> actuales = _permisosBLL.ResolverAsignacionesVigentes(
                    anteriores, rolesCatalogo, permisosCatalogo);

                // Si los permisos anteriores y actuales son iguales, no se realiza ninguna acción
                if (!(CoincidenAsignacionesDePermisos(anteriores, actuales)))
                {
                    foreach (PermisoComposite anterior in anteriores)
                    {
                        usuario.EliminarPermiso(anterior);
                    }

                    foreach (PermisoComposite vigente in actuales)
                    {
                        usuario.AgregarPermiso(vigente);
                    }

                    _usuarioMPP.Actualizar(usuario);
                }
            }
        }

        /// <summary>
        /// Compara dos listas de permisos (anteriores y actuales) para verificar si se tratan del mismo árbol de permisos.
        /// </summary>
        /// <param name="anterior"></param>
        /// <param name="vigente"></param>
        /// <returns></returns>
        private static bool CoincidenAsignacionesDePermisos(
            List<PermisoComposite> anterior,
            List<PermisoComposite> vigente)
        {
            if (anterior.Count != vigente.Count)
            {
                return false;
            }

            PermisoComposite a;
            PermisoComposite v;
            bool coinciden;
            for (int i = 0; i < anterior.Count; i++)
            {
                a = anterior[i];
                v = vigente[i];

                // Si uno de los permisos es nulo y el otro no, no son iguales. Si ambos son nulos, se consideran iguales.
                if (a == null || v == null)
                {   
                    if (!ReferenceEquals(a, v))
                    {
                        return false;
                    }
                    continue;
                }

                coinciden = CoincidenAsignacionesDePermisos(a.ObtenerComponentes(), v.ObtenerComponentes());
                // Si los permisos son del mismo tipo, tienen el mismo ID, nombre y estado activo, se consideran iguales
                if (a.GetType() != v.GetType() || a.Id != v.Id || a.Activo != v.Activo
                    || !string.Equals(a.Nombre, v.Nombre, StringComparison.Ordinal)
                    || !coinciden)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
