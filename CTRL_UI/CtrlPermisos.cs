using System;
using System.Collections.Generic;
using System.Linq;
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
        public void ActualizarPermiso(int id, string nombre) //?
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
        public void LimpiarPermisosDeUsuario(int idUsuario) //?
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
        public List<PermisoComponent> ObtenerPermisosDeUsuario(int idUsuario) //?
        {
            var usuario = _usuarioMapper.ObtenerPorId(idUsuario);
            if (usuario == null)
                throw new Exception($"No se encontró el usuario con ID {idUsuario}");

            return usuario.Permisos;
        }

        /// <summary>
        /// Obtiene todos los permisos de un rol (recursivos)
        /// </summary>
        public List<PermisoComponent> ObtenerPermisosDeRol(int idRol) //?
        {
            var rol = _repoRoles.GetById(idRol);
            if (rol == null)
                throw new Exception($"No se encontró el rol con ID {idRol}");

            return rol.ObtenerPermisos();
        }

        /// <summary>
        /// Valida si un usuario tiene un permiso específico
        /// </summary>
        public bool UsuarioTienePermiso(int idUsuario, string nombrePermiso) //?
        {
            var usuario = _usuarioMapper.ObtenerPorId(idUsuario);
            if (usuario == null)
                return false;

            return usuario.TienePermiso(nombrePermiso);
        }

        /// <summary>
        /// Obtiene un rol por ID
        /// </summary>
        public Rol ObtenerRolPorId(int idRol)
        {
            return _repoRoles.GetById(idRol);
        }

        /// <summary>
        /// Obtiene un permiso por ID
        /// </summary>
        public PermisoSimple ObtenerPermisoPorId(int idPermiso) //?
        {
            return _repoPermisos.GetById(idPermiso);
        }

        /// <summary>
        /// Obtiene un usuario por ID
        /// </summary>
        public UsuarioBE ObtenerUsuarioPorId(int idUsuario) //?
        {
            return _usuarioMapper.ObtenerPorId(idUsuario);
        }

        /// <summary>
        /// Genera un nuevo ID para rol
        /// </summary>
        public int GenerarIdRol() //?
        {
            var roles = _repoRoles.GetAll();
            return roles.Any() ? roles.Max(r => r.Id) + 1 : 1;
        }

        /// <summary>
        /// Genera un nuevo ID para permiso
        /// </summary>
        public int GenerarIdPermiso() //?
        {
            var permisos = _repoPermisos.GetAll();
            return permisos.Any() ? permisos.Max(p => p.Id) + 1 : 1;
        }

        /// <summary>
        /// Verifica si existe un rol con el nombre especificado
        /// </summary>
        public bool ExisteRolConNombre(string nombre) //?
        {
            return _repoRoles.GetAll().Any(r => r.Nombre == nombre);
        }

        /// <summary>
        /// Verifica si existe un permiso con el nombre especificado
        /// </summary>
        public bool ExistePermisoConNombre(string nombre) //?
        {
            return _repoPermisos.GetAll().Any(p => p.Nombre == nombre);
        }

        /// <summary>
        /// Verifica si un rol contiene un permiso específico
        /// </summary>
        public bool RolContienePermiso(int idRol, int idPermiso)
        {
            var rol = _repoRoles.GetById(idRol);
            if (rol == null)
                return false;

            return rol.ObtenerPermisos().Any(p => p.Id == idPermiso);
        }

        /// <summary>
        /// Verifica si un usuario tiene un rol específico
        /// </summary>
        public bool UsuarioTieneRol(int idUsuario, int idRol)
        {
            var usuario = _usuarioMapper.ObtenerPorId(idUsuario);
            if (usuario == null)
                return false;

            return usuario.Permisos.OfType<Rol>().Any(r => r.Id == idRol);
        }

        /// <summary>
        /// Verifica si un usuario tiene un permiso directo (sin rol)
        /// </summary>
        public bool UsuarioTienePermisoDirecto(int idUsuario, int idPermiso)
        {
            var usuario = _usuarioMapper.ObtenerPorId(idUsuario);
            if (usuario == null)
                return false;

            return usuario.Permisos.OfType<PermisoSimple>().Any(p => p.Id == idPermiso);
        }
    }
}
