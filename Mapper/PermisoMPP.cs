using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class PermisoMPP
    {
        private readonly XmlRepository<Rol> _repoRoles;
        private readonly XmlRepository<PermisoSimple> _repoPermisos;

        public PermisoMPP()
        {
            _repoRoles = new XmlRepository<Rol>();
            _repoPermisos = new XmlRepository<PermisoSimple>();
        }

        public List<Rol> ObtenerRoles()
        {
            return _repoRoles.GetAll();
        }

        public Rol ObtenerRolPorId(int id)
        {
            return _repoRoles.GetById(id);
        }

        public void GuardarRol(Rol rol)
        {
            _repoRoles.Add(rol);
        }

        public void ActualizarRol(Rol rol)
        {
            _repoRoles.Update(rol);
        }

        public void EliminarRol(int id)
        {
            _repoRoles.Delete(id);
        }

        public List<PermisoSimple> ObtenerPermisos()
        {
            return _repoPermisos.GetAll();
        }

        public PermisoSimple ObtenerPermisoPorId(int id)
        {
            return _repoPermisos.GetById(id);
        }

        public void GuardarPermiso(PermisoSimple permiso)
        {
            _repoPermisos.Add(permiso);
        }

        public void ActualizarPermiso(PermisoSimple permiso)
        {
            _repoPermisos.Update(permiso);
        }

        public void EliminarPermiso(int id)
        {
            _repoPermisos.Delete(id);
        }
    }
}
