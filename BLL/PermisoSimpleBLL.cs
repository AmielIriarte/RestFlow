using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;
using Services;

namespace BLL
{
    public class PermisoSimpleBLL
    {
        private readonly PermisoSimpleMPP _permisoSimpleMPP;

        public PermisoSimpleBLL()
        {
            _permisoSimpleMPP = new PermisoSimpleMPP();
        }

        public static PermisoSimple Crear(string nombre)
        {
            var nombreNormalizado = PermisosSistema.NormalizarPermiso(nombre);
            var permiso = PermisosSistema.ObtenerPermisosBase()
                .FirstOrDefault(p => string.Equals(p.Nombre, nombreNormalizado, StringComparison.Ordinal));

            return new PermisoSimple(nombreNormalizado)
            {
                Id = permiso.Nombre == null ? 0 : permiso.Id
            };
        }

        public static PermisoSimple CrearPorId(int id)
        {
            var permiso = PermisosSistema.ObtenerPermisosBase()
                .FirstOrDefault(p => p.Id == id);

            return permiso.Nombre == null
                ? null
                : new PermisoSimple(permiso.Nombre) { Id = permiso.Id };
        }

        public List<PermisoSimple> ObtenerTodos()
        {
            return _permisoSimpleMPP.ObtenerTodos();
        }

        public PermisoSimple ObtenerPorId(int id)
        {
            return _permisoSimpleMPP.ObtenerPorId(id);
        }

        public PermisoSimple ObtenerPorIdOCatalogoSistema(int id)
        {
            return ObtenerPorId(id) ?? CrearPorId(id);
        }

        public void CrearPermiso(string nombrePermiso, int usuarioAdmin)
        {
            throw new InvalidOperationException("Los permisos simples son definidos por el sistema y no pueden crearse manualmente.");
        }

        public void ActualizarPermiso(int permisoId, string nombrePermiso, int usuarioAdmin)
        {
            throw new InvalidOperationException("Los permisos simples son definidos por el sistema y no pueden modificarse manualmente.");
        }

        public void EliminarPermiso(int permisoId, int usuarioAdmin)
        {
            throw new InvalidOperationException("Los permisos simples son definidos por el sistema y no pueden eliminarse manualmente.");
        }
    }
}
