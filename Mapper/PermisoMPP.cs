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

        public List<RolBE> ObtenerRoles()
        {
            return _rolMPP.ObtenerTodos();
        }

        public RolBE ObtenerRolPorId(int id)
        {
            return _rolMPP.ObtenerPorId(id);
        }

        public void GuardarRol(RolBE rol)
        {
            _rolMPP.Crear(rol);
        }

        public void ActualizarRol(RolBE rol)
        {
            _rolMPP.Actualizar(rol);
        }

        public void EliminarRol(int id)
        {
            _rolMPP.Eliminar(id);
        }

        public List<PermisoSimpleBE> ObtenerPermisos()
        {
            return _permisoSimpleMPP.ObtenerTodos();
        }

        public PermisoSimpleBE ObtenerPermisoPorId(int id)
        {
            return _permisoSimpleMPP.ObtenerPorId(id);
        }

        public void GuardarPermiso(PermisoSimpleBE permiso)
        {
            _permisoSimpleMPP.Crear(permiso);
        }

        public void ActualizarPermiso(PermisoSimpleBE permiso)
        {
            _permisoSimpleMPP.Actualizar(permiso);
        }

        public void EliminarPermiso(int id)
        {
            _permisoSimpleMPP.Eliminar(id);
        }
    }
}
