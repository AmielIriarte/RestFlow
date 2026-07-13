using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class PermisoMPP
    {
        private readonly XmlManager<Rol> _repoRoles;
        private readonly XmlManager<PermisoSimple> _repoPermisos;

        public PermisoMPP()
        {
            _repoRoles = new XmlManager<Rol>();
            _repoPermisos = new XmlManager<PermisoSimple>();
        }

        public List<Rol> ObtenerRoles()
        {
            return _repoRoles.ObtenerTodos();
        }

        public Rol ObtenerRolPorId(int id)
        {
            return _repoRoles.ObtenerPorId(id);
        }

        public void GuardarRol(Rol rol)
        {
            _repoRoles.Alta(rol);
        }

        public void ActualizarRol(Rol rol)
        {
            _repoRoles.Modificacion(rol);
        }

        public void EliminarRol(int id)
        {
            _repoRoles.Baja(id);
        }

        public List<PermisoSimple> ObtenerPermisos()
        {
            return _repoPermisos.ObtenerTodos();
        }

        public PermisoSimple ObtenerPermisoPorId(int id)
        {
            return _repoPermisos.ObtenerPorId(id);
        }

        public void GuardarPermiso(PermisoSimple permiso)
        {
            _repoPermisos.Alta(permiso);
        }

        public void ActualizarPermiso(PermisoSimple permiso)
        {
            _repoPermisos.Modificacion(permiso);
        }

        public void EliminarPermiso(int id)
        {
            _repoPermisos.Baja(id);
        }
    }
}
