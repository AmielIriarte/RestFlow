using System.Collections.Generic;
using BE;

namespace Mapper
{
    public class PermisoMPP
    {
        private readonly RolMPP _rolMPP;
        private readonly PermisoSimpleMPP _permisoSimpleMPP;

        public PermisoMPP()
        {
            _rolMPP = new RolMPP();
            _permisoSimpleMPP = new PermisoSimpleMPP();
        }

        public List<Rol> ObtenerRoles()
        {
            return _rolMPP.ObtenerTodos();
        }

        public Rol ObtenerRolPorId(int id)
        {
            return _rolMPP.ObtenerPorId(id);
        }

        public void GuardarRol(Rol rol)
        {
            _rolMPP.Crear(rol);
        }

        public void ActualizarRol(Rol rol)
        {
            _rolMPP.Actualizar(rol);
        }

        public void EliminarRol(int id)
        {
            _rolMPP.Eliminar(id);
        }

        public List<PermisoSimple> ObtenerPermisos()
        {
            return _permisoSimpleMPP.ObtenerTodos();
        }

        public PermisoSimple ObtenerPermisoPorId(int id)
        {
            return _permisoSimpleMPP.ObtenerPorId(id);
        }

        public void GuardarPermiso(PermisoSimple permiso)
        {
            _permisoSimpleMPP.Crear(permiso);
        }

        public void ActualizarPermiso(PermisoSimple permiso)
        {
            _permisoSimpleMPP.Actualizar(permiso);
        }

        public void EliminarPermiso(int id)
        {
            _permisoSimpleMPP.Eliminar(id);
        }
    }
}
