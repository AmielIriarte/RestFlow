using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class PermisoSimpleBLL
    {
        private readonly PermisoSimpleMPP _permisoSimpleMPP;

        public PermisoSimpleBLL()
        {
            _permisoSimpleMPP = new PermisoSimpleMPP();
        }

        public static PermisoSimpleBE Crear(string nombre)
        {
            var nombreNormalizado = PermisosSistemaBE.NormalizarPermiso(nombre);
            var permiso = PermisosSistemaBE.ObtenerPermisosBase()
                .FirstOrDefault(p => string.Equals(p.Nombre, nombreNormalizado, StringComparison.Ordinal));

            return permiso ?? new PermisoSimpleBE(nombreNormalizado);
        }

        

        public List<PermisoSimpleBE> ObtenerTodos()
        {
            return _permisoSimpleMPP.ObtenerTodos();
        }

        public PermisoSimpleBE ObtenerPorId(int id)
        {
            return _permisoSimpleMPP.ObtenerPorId(id);
        }

        public PermisoSimpleBE ObtenerPorIdOCatalogoSistema(int id)
        {
            PermisoSimpleBE permiso = _permisoSimpleMPP.ObtenerPorId(id);
            if (permiso != null)
            {
                return permiso;
            } else
            {
                return CrearPorId(id);
            }
        }

        private PermisoSimpleBE CrearPorId(int id)
        {
            var permiso = PermisosSistemaBE.ObtenerPermisosBase().FirstOrDefault(p => p.Id == id);
            return permiso;
        }
    }
}
