using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlPermisos
    {
        private readonly UsuarioBLL _usuarioBLL;
        private readonly PermisosBLL _permisosBLL;

        // Listas temporales para no obtener siempre de la base de datos
        private List<UsuarioBE> _usuariosTemp;
        private List<PermisoComposite> _rolesTemp;
        private List<PermisoComposite> _permisosTemp;

        public CtrlPermisos()
        {
            _usuarioBLL = new UsuarioBLL();
            _permisosBLL = new PermisosBLL();
        }

        public List<UsuarioBE> ObtenerTodosUsuarios()
        {   // Obtengo los usuarios completos para mostrar la clave cifrada o descifrada
            return ObtenerUsuariosTemp().ToList();
        }

        public List<PermisoComposite> ObtenerPermisosPorRol(int rolId)
        {   // Obtengo los permisos de vista de un rol específico y los mapeo al objeto DTO
            PermisoComposite rol = ObtenerRoles().FirstOrDefault(r => r.Id == rolId);

            if (rol == null)
            {
                return new List<PermisoComposite>();
            }

            return rol.ObtenerComponentes().OrderBy(p => p.Nombre).ToList();
        }

        public List<PermisoComposite> ObtenerRolesPermisosDelUsuario(UsuarioBE usuarioRef)
        {   // Obtengo los roles y permisos de un usuario específico y los mapeo al objeto DTO
            UsuarioBE usuario = ObtenerUsuariosTemp().FirstOrDefault(u => u.Id == usuarioRef.Id);

            if (usuario == null)
            {
                return new List<PermisoComposite>();
            }

            return (usuario.ObtenerPermisos() ?? new List<PermisoComposite>()).OrderBy(p => p.Nombre).ToList();
        }

        public string ObtenerClaveDesencriptada(UsuarioBE usuario)
        {   // Obtengo la clave desencriptada de un usuario
            return _usuarioBLL.ObtenerClaveDesencriptada(usuario);
        }

        public void CrearRol(string nombreRol)
        {   // Creo un nuevo rol y lo agrego a la lista temporal de roles
            _permisosBLL.CrearRol(nombreRol);
            _rolesTemp = null;
        }

        public void ActualizarRol(PermisoComposite rol, string nombreRol)
        {   // Actualizo un rol existente y lo reflejo en la lista temporal de roles
            _permisosBLL.ActualizarRol(rol, nombreRol);
            _usuarioBLL.SincronizarPermisosDeTodos();
            InvalidarUsuariosYRoles();
        }

        public void EliminarRol(PermisoComposite rol)
        {   // Elimino un rol existente y lo reflejo en la lista temporal de roles
            _permisosBLL.EliminarRol(rol);
            _usuarioBLL.SincronizarPermisosDeTodos();
            InvalidarUsuariosYRoles();
        }

        public void AsignarRolAUsuario(UsuarioBE usuario, PermisoComposite rol)
        {   // Asigno un rol a un usuario y lo reflejo en la lista temporal de usuarios
            _usuarioBLL.AsignarRolAUsuario(usuario, rol);
            _usuariosTemp = null;
        }

        public void EliminarRolDeUsuario(UsuarioBE usuario, PermisoComposite rol)
        {   // Elimino un rol de un usuario y lo reflejo en la lista temporal de usuarios
            _usuarioBLL.EliminarRolDeUsuario(usuario, rol);
            _usuariosTemp = null;
        }

        public void AsignarPermisoAUsuario(UsuarioBE usuario, PermisoComposite permiso)
        {   // Asigno un permiso a un usuario y lo reflejo en la lista temporal de usuarios
            _usuarioBLL.AsignarPermisoAUsuario(usuario, permiso);
            _usuariosTemp = null;
        }

        public void EliminarPermisoDeUsuario(UsuarioBE usuario, PermisoComposite permiso)
        {   // Elimino un permiso de un usuario y lo reflejo en la lista temporal de usuarios
            _usuarioBLL.EliminarPermisoDeUsuario(usuario, permiso);
            _usuariosTemp = null;
        }

        public void AgregarPermisoARol(PermisoComposite rol, PermisoComposite permiso)
        {   // Agrego un permiso a un rol y lo reflejo en la lista temporal de roles
            _permisosBLL.AgregarPermisoARol(rol, permiso);
            _usuarioBLL.SincronizarPermisosDeTodos();
            InvalidarUsuariosYRoles();
        }

        public void AgregarRolARol(PermisoComposite rolPadre, PermisoComposite rolHijo)
        {   // Agrego un rol a otro rol y lo reflejo en la lista temporal de roles
            _permisosBLL.AgregarRolARol(rolPadre, rolHijo);
            _usuarioBLL.SincronizarPermisosDeTodos();
            InvalidarUsuariosYRoles();
        }

        public void EliminarPermisoDeRol(PermisoComposite rol, PermisoComposite permiso)
        {   // Elimino un permiso de un rol y lo reflejo en la lista temporal de roles
            _permisosBLL.EliminarPermisoDeRol(rol, permiso);
            _usuarioBLL.SincronizarPermisosDeTodos();
            InvalidarUsuariosYRoles();
        }

        public void EliminarRolDeRol(PermisoComposite rolPadre, PermisoComposite rolHijo)
        {   // Elimino un rol de otro rol y lo reflejo en la lista temporal de roles
            _permisosBLL.EliminarRolDeRol(rolPadre, rolHijo);
            _usuarioBLL.SincronizarPermisosDeTodos();
            InvalidarUsuariosYRoles();
        }

        private List<UsuarioBE> ObtenerUsuariosTemp()
        {   // Si ya estaba cargada la lista de usuarios, la devuelvo, si no, la tomo del repo
            if (_usuariosTemp == null)
            {
                _usuariosTemp = _usuarioBLL.ObtenerTodos();
            }

            return _usuariosTemp;
        }

        public List<PermisoComposite> ObtenerRoles()
        {   // Si ya estaba cargada la lista de roles, la devuelvo, si no, la tomo del repo
            if (_rolesTemp == null)
            {
                _rolesTemp = _permisosBLL.ObtenerTodosRoles();
            }

            return _rolesTemp;
        }

        public List<PermisoComposite> ObtenerRolesParaComposicion(PermisoComposite rolSelec)
        {   // Obtengo todos los roles menos el que tenga seleccionado para la composición
            List<PermisoComposite> rolesDisponibles = this.ObtenerRoles().Where(
                    r => rolSelec == null || r.Id != rolSelec.Id).ToList();

            rolesDisponibles.Insert(0, new RolBE { Id = 0, Nombre = "(sin rol anidado)" });

            return rolesDisponibles;
        }


        public List<PermisoComposite> ObtenerPermisos()
        {   // Si ya estaba cargada la lista de permisos, la devuelvo, si no, la tomo del repo
            if (_permisosTemp == null)
            {
                _permisosTemp = _permisosBLL.ObtenerTodosPermisos();
            }

            return _permisosTemp;
        }

        private void InvalidarUsuariosYRoles()
        {
            _usuariosTemp = null;
            _rolesTemp = null;
        }
    }
}