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
        private readonly UsuarioBE _usuarioLogueado;

        // Listas temporales para no obtener siempre de la base de datos
        private List<UsuarioBE> _usuariosTemp;
        private List<RolBE> _rolesTemp;
        private List<PermisoSimpleBE> _permisosTemp;

        public CtrlPermisos()
        {
            _usuarioBLL = new UsuarioBLL();
            _usuarioLogueado = CtrlSesionUsuario.UsuarioActual;
        }

        public List<UsuarioBE> ObtenerTodosUsuarios()
        {   // Obtengo todos los usuarios y los paso a referencia para no exponer datos sensibles
            return ObtenerUsuariosTemp().Select(
                UsuarioBLL.CrearReferencia).Where(u => u != null).ToList();
        }

        public List<PermisoNodoDTO> ObtenerRoles()
        {   // Obtengo todos los roles y los mapeo al objeto DTO
            return ObtenerRolesTemp().OrderBy(
                r => PermisosSistemaBLL.ObtenerOrdenRolActor(r.Nombre)).ThenBy(
                r => r.Nombre).Select(MapearRol).ToList();
        }

        public List<PermisoNodoDTO> ObtenerPermisos()
        {   // Obtengo todos los permisos de vista y los mapeo al objeto DTO
            return ObtenerPermisosTemp().Select(NormalizarPermiso).Where(
                p => p != null).GroupBy(p => p.Nombre).Select(g => g.First()).OrderBy(
                p => PermisosSistemaBLL.ObtenerAgrupacionPermiso(p.Nombre).OrdenSeccion).ThenBy(
                p => PermisosSistemaBLL.ObtenerAgrupacionPermiso(p.Nombre).OrdenVista).Select(
                MapearPermiso).Where(p => p != null).ToList();
        }

        public List<PermisoNodoDTO> ObtenerPermisosPorRol(int rolId)
        {   // Obtengo los permisos de vista de un rol específico y los mapeo al objeto DTO
            var rol = ObtenerRolesTemp().FirstOrDefault(r => r.Id == rolId);
            if (rol == null)
            {
                return new List<PermisoNodoDTO>();
            }

            return ObtenerPermisosVista(rol.ObtenerComponentes())
                .Select(MapearPermiso).Where(p => p != null).ToList();
        }

        public List<PermisoNodoDTO> ObtenerRolesPermisosDelUsuario(int usuarioId)
        {   // Obtengo los roles y permisos de un usuario específico y los mapeo al objeto DTO
            var usuario = ObtenerUsuariosTemp().FirstOrDefault(u => u.Id == usuarioId);
            if (usuario == null)
                return new List<PermisoNodoDTO>();

            return (usuario.Permisos ?? new List<PermisosComposite>()).OrderBy(
                p => p.Nombre).Select(MapearComponente).Where(p => p != null).ToList();
        }

        public string ObtenerClaveDesencriptada(int usuarioId)
        {   // Obtengo la clave desencriptada de un usuario
            return _usuarioBLL.ObtenerClaveDesencriptada(usuarioId, _usuarioLogueado.Id);
        }

        public void CrearRol(string nombreRol)
        {   // Creo un nuevo rol y lo agrego a la lista temporal de roles
            _usuarioBLL.CrearRol(nombreRol, _usuarioLogueado.Id);
            _rolesTemp = null;
        }

        public void ActualizarRol(int idRol, string nombreRol)
        {   // Actualizo un rol existente y lo reflejo en la lista temporal de roles
            _usuarioBLL.ActualizarRol(idRol, nombreRol, _usuarioLogueado.Id);
            InvalidarUsuariosYRoles();
        }

        public void EliminarRol(int idRol)
        {   // Elimino un rol existente y lo reflejo en la lista temporal de roles
            _usuarioBLL.EliminarRol(idRol, _usuarioLogueado.Id);
            InvalidarUsuariosYRoles();
        }

        public void AsignarRolAUsuario(int usuarioId, int rolId)
        {   // Asigno un rol a un usuario y lo reflejo en la lista temporal de usuarios
            _usuarioBLL.AsignarRolAUsuario(usuarioId, rolId, _usuarioLogueado.Id);
            _usuariosTemp = null;
        }

        public void EliminarRolDeUsuario(int usuarioId, int rolId)
        {   // Elimino un rol de un usuario y lo reflejo en la lista temporal de usuarios
            _usuarioBLL.EliminarRolDeUsuario(usuarioId, rolId, _usuarioLogueado.Id);
            _usuariosTemp = null;
        }

        public void AsignarPermisoAUsuario(int usuarioId, int permisoId)
        {   // Asigno un permiso a un usuario y lo reflejo en la lista temporal de usuarios
            _usuarioBLL.AsignarPermisoAUsuario(usuarioId, permisoId, _usuarioLogueado.Id);
            _usuariosTemp = null;
        }

        public void EliminarPermisoDeUsuario(int usuarioId, int permisoId)
        {   // Elimino un permiso de un usuario y lo reflejo en la lista temporal de usuarios
            _usuarioBLL.EliminarPermisoDeUsuario(usuarioId, permisoId, _usuarioLogueado.Id);
            _usuariosTemp = null;
        }

        public void AgregarPermisoARol(int rolId, int permisoId)
        {   // Agrego un permiso a un rol y lo reflejo en la lista temporal de roles
            _usuarioBLL.AgregarPermisoARol(rolId, permisoId, _usuarioLogueado.Id);
            InvalidarUsuariosYRoles();
        }

        public void AgregarRolARol(int rolPadreId, int rolHijoId)
        {   // Agrego un rol a otro rol y lo reflejo en la lista temporal de roles
            _usuarioBLL.AgregarRolARol(rolPadreId, rolHijoId, _usuarioLogueado.Id);
            InvalidarUsuariosYRoles();
        }

        public void EliminarPermisoDeRol(int rolId, int permisoId)
        {   // Elimino un permiso de un rol y lo reflejo en la lista temporal de roles
            _usuarioBLL.EliminarPermisoDeRol(rolId, permisoId, _usuarioLogueado.Id);
            InvalidarUsuariosYRoles();
        }

        public void EliminarRolDeRol(int rolPadreId, int rolHijoId)
        {   // Elimino un rol de otro rol y lo reflejo en la lista temporal de roles
            _usuarioBLL.EliminarRolDeRol(rolPadreId, rolHijoId, _usuarioLogueado.Id);
            InvalidarUsuariosYRoles();
        }

        private List<UsuarioBE> ObtenerUsuariosTemp()
        {   // Si ya estaba cargada la lista de usuarios, la devuelvo, si no, la tomo del repo
            if (_usuariosTemp == null)
                _usuariosTemp = _usuarioBLL.ObtenerTodos();

            return _usuariosTemp;
        }

        private List<RolBE> ObtenerRolesTemp()
        {   // Si ya estaba cargada la lista de roles, la devuelvo, si no, la tomo del repo
            if (_rolesTemp == null)
                _rolesTemp = _usuarioBLL.ObtenerRoles();

            return _rolesTemp;
        }

        private List<PermisoSimpleBE> ObtenerPermisosTemp()
        {   // Si ya estaba cargada la lista de permisos, la devuelvo, si no, la tomo del repo
            if (_permisosTemp == null)
                _permisosTemp = _usuarioBLL.ObtenerPermisos();

            return _permisosTemp;
        }

        private void InvalidarUsuariosYRoles()
        {
            _usuariosTemp = null;
            _rolesTemp = null;
        }

        /// <summary>
        /// Mapea un PermisosComposite a un PermisoNodoDTO, dependiendo de su tipo
        /// </summary>
        /// <param name="componente"></param>
        /// <returns></returns>
        private PermisoNodoDTO MapearComponente(PermisosComposite componente)
        {
            if (componente is RolBE rol)
                return MapearRol(rol);

            if (componente is PermisoSimpleBE permiso)
                return MapearPermiso(permiso);

            return null;
        }

        /// <summary>
        /// Mapea un RolBE a un PermisoNodoDTO, incluyendo sus permisos de vista como hijos
        /// </summary>
        /// <param name="rol"></param>
        /// <returns></returns>
        private PermisoNodoDTO MapearRol(RolBE rol)
        {
            return new PermisoNodoDTO
            {
                Id = rol.Id,
                Nombre = rol.Nombre,
                Tipo = "Rol",
                Hijos = ObtenerPermisosVista(rol.ObtenerComponentes()).Select(
                    MapearPermiso).Where(p => p != null).ToList()
            };
        }

        /// <summary>
        /// Mapea un PermisoSimpleBE a un PermisoNodoDTO, si es que es un permiso de vista
        /// </summary>
        /// <param name="permiso"></param>
        /// <returns></returns>
        private PermisoNodoDTO MapearPermiso(PermisoSimpleBE permiso)
        {
            var permisoVista = NormalizarPermiso(permiso);
            if (permisoVista == null)
                return null;

            return new PermisoNodoDTO
            {
                Id = permisoVista.Id,
                Nombre = permisoVista.Nombre,
                Tipo = "Permiso"
            };
        }

        /// <summary>
        /// Obtiene los permisos de vista a partir de una lista de componentes (roles y permisos) y los normaliza
        /// </summary>
        /// <param name="componentes"></param>
        /// <returns></returns>
        private static List<PermisoSimpleBE> ObtenerPermisosVista(IEnumerable<PermisosComposite> componentes)
        {
            var permisos = new Dictionary<string, PermisoSimpleBE>(StringComparer.Ordinal);

            foreach (var componente in componentes ?? Enumerable.Empty<PermisosComposite>())
                AgregarPermisosVista(componente, permisos);

            return permisos.Values.OrderBy(p => PermisosSistemaBLL.ObtenerAgrupacionPermiso(p.Nombre).OrdenSeccion)
                .ThenBy(p => PermisosSistemaBLL.ObtenerAgrupacionPermiso(p.Nombre).OrdenVista)
                .ThenBy(p => p.Nombre).ToList();
        }

        /// <summary>
        /// Agrega los permisos de vista de forma recursiva a un diccionario a partir de un PermisoComposite y los normaliza
        /// </summary>
        /// <param name="componente"></param>
        /// <param name="permisos"></param>
        private static void AgregarPermisosVista(PermisosComposite componente, IDictionary<string, PermisoSimpleBE> permisos)
        {
            if (componente is PermisoSimpleBE permiso)
            {
                var permisoVista = NormalizarPermiso(permiso);
                if (permisoVista != null && !permisos.ContainsKey(permisoVista.Nombre))
                {
                    permisos.Add(permisoVista.Nombre, permisoVista);
                }
                return;
            }

            if (componente is RolBE rol)
            {
                foreach (var hijo in rol.ObtenerComponentes())
                    AgregarPermisosVista(hijo, permisos);
            }
        }

        /// <summary>
        /// Normaliza un permiso simple a su equivalente de vista, si es que existe. Si no existe, devuelve vacío
        /// </summary>
        /// <param name="permiso"></param>
        /// <returns></returns>
        private static PermisoSimpleBE NormalizarPermiso(PermisoSimpleBE permiso)
        {
            if (permiso == null)
                return null;

            var nombreVista = PermisosSistemaBLL.NormalizarPermiso(permiso.Nombre);
            if (PermisosSistemaBLL.EsPermisoBase(nombreVista))
                return PermisoSimpleBLL.Crear(nombreVista);
            return null;
        }
    }
}