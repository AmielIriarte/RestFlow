using BE;
using Services;
using Mapper;

namespace CTRL_UI
{
    public class CtrlPermisos
    {
        private readonly UsuarioMPP _usuarioMapper = new();
        private readonly XmlRepository<Rol> _repoRoles = new();
        private readonly XmlRepository<PermisoSimple> _repoPermisos = new();

        /// <summary>
        /// Obtiene todos los usuarios del sistema
        /// </summary>
        public List<UsuarioBE> ObtenerTodosUsuarios()
        {
            return _usuarioMapper.ObtenerTodos();
        }

        /// <summary>
        /// Obtiene todos los roles del sistema
        /// </summary>
        public List<Rol> ObtenerTodosRoles()
        {
            return _repoRoles.GetAll();
        }

        /// <summary>
        /// Obtiene todos los permisos simples del sistema
        /// </summary>
        public List<PermisoSimple> ObtenerTodosPermisos()
        {
            return _repoPermisos.GetAll();
        }

        /// <summary>
        /// Crea un nuevo permiso simple
        /// </summary>
        public void CrearPermiso(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del permiso no puede estar vacío");

            var permiso = new PermisoSimple(nombre);
            _repoPermisos.Add(permiso);
        }

        /// <summary>
        /// Actualiza un permiso existente
        /// </summary>
        public void ActualizarPermiso(int id, string nombre)
        {
            var permiso = _repoPermisos.GetById(id);
            if (permiso == null)
                throw new Exception($"No se encontró el permiso con ID {id}");

            permiso.Nombre = nombre;
            _repoPermisos.Update(permiso);
        }

        /// <summary>
        /// Elimina un permiso por ID
        /// </summary>
        public void EliminarPermiso(int id)
        {
            _repoPermisos.Delete(id);
        }

        /// <summary>
        /// Crea un nuevo rol vacío
        /// </summary>
        public void CrearRol(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del rol no puede estar vacío");

            var rol = new Rol(nombre);
            _repoRoles.Add(rol);
        }

        /// <summary>
        /// Actualiza un rol existente
        /// </summary>
        public void ActualizarRol(int id, string nombre)
        {
            var rol = _repoRoles.GetById(id);
            if (rol == null)
                throw new Exception($"No se encontró el rol con ID {id}");

            rol.Nombre = nombre;
            _repoRoles.Update(rol);
        }

        /// <summary>
        /// Elimina un rol por ID
        /// </summary>
        public void EliminarRol(int id)
        {
            _repoRoles.Delete(id);
        }

        /// <summary>
        /// Agrega un permiso a un rol
        /// </summary>
        public void AgregarPermisoARol(int idRol, PermisoComponent permiso)
        {
            var rol = _repoRoles.GetById(idRol);
            if (rol == null)
                throw new Exception($"No se encontró el rol con ID {idRol}");

            rol.AgregarPermiso(permiso);
            _repoRoles.Update(rol);
        }

        /// <summary>
        /// Elimina un permiso de un rol
        /// </summary>
        public void EliminarPermisoDeRol(int idRol, PermisoComponent permiso)
        {
            var rol = _repoRoles.GetById(idRol);
            if (rol == null)
                throw new Exception($"No se encontró el rol con ID {idRol}");

            rol.EliminarPermiso(permiso);
            _repoRoles.Update(rol);
        }

        /// <summary>
        /// Asigna un rol a un usuario
        /// </summary>
        public void AsignarRolAUsuario(int idUsuario, Rol rol)
        {
            var usuario = _usuarioMapper.ObtenerPorId(idUsuario);
            if (usuario == null)
                throw new Exception($"No se encontró el usuario con ID {idUsuario}");

            usuario.AgregarPermiso(rol);
            _usuarioMapper.Actualizar(usuario);
        }

        /// <summary>
        /// Elimina un rol de un usuario
        /// </summary>
        public void EliminarRolDeUsuario(int idUsuario, Rol rol)
        {
            var usuario = _usuarioMapper.ObtenerPorId(idUsuario);
            if (usuario == null)
                throw new Exception($"No se encontró el usuario con ID {idUsuario}");

            usuario.EliminarPermiso(rol);
            _usuarioMapper.Actualizar(usuario);
        }

        /// <summary>
        /// Asigna un permiso directo a un usuario (sin rol)
        /// </summary>
        public void AsignarPermisoAUsuario(int idUsuario, PermisoSimple permiso)
        {
            var usuario = _usuarioMapper.ObtenerPorId(idUsuario);
            if (usuario == null)
                throw new Exception($"No se encontró el usuario con ID {idUsuario}");

            usuario.AgregarPermiso(permiso);
            _usuarioMapper.Actualizar(usuario);
        }

        /// <summary>
        /// Elimina un permiso de un usuario
        /// </summary>
        public void EliminarPermisoDeUsuario(int idUsuario, PermisoComponent permiso)
        {
            var usuario = _usuarioMapper.ObtenerPorId(idUsuario);
            if (usuario == null)
                throw new Exception($"No se encontró el usuario con ID {idUsuario}");

            usuario.EliminarPermiso(permiso);
            _usuarioMapper.Actualizar(usuario);
        }

        /// <summary>
        /// Limpia todos los permisos de un usuario
        /// </summary>
        public void LimpiarPermisosDeUsuario(int idUsuario)
        {
            var usuario = _usuarioMapper.ObtenerPorId(idUsuario);
            if (usuario == null)
                throw new Exception($"No se encontró el usuario con ID {idUsuario}");

            usuario.Permisos.Clear();
            _usuarioMapper.Actualizar(usuario);
        }

        /// <summary>
        /// Obtiene los permisos de un usuario
        /// </summary>
        public List<PermisoComponent> ObtenerPermisosDeUsuario(int idUsuario)
        {
            var usuario = _usuarioMapper.ObtenerPorId(idUsuario);
            if (usuario == null)
                throw new Exception($"No se encontró el usuario con ID {idUsuario}");

            return usuario.Permisos;
        }

        /// <summary>
        /// Obtiene todos los permisos de un rol (recursivos)
        /// </summary>
        public List<PermisoComponent> ObtenerPermisosDeRol(int idRol)
        {
            var rol = _repoRoles.GetById(idRol);
            if (rol == null)
                throw new Exception($"No se encontró el rol con ID {idRol}");

            return rol.ObtenerPermisos();
        }

        /// <summary>
        /// Valida si un usuario tiene un permiso específico
        /// </summary>
        public bool UsuarioTienePermiso(int idUsuario, string nombrePermiso)
        {
            var usuario = _usuarioMapper.ObtenerPorId(idUsuario);
            if (usuario == null)
                return false;

            return usuario.TienePermiso(nombrePermiso);
        }
    }
}
