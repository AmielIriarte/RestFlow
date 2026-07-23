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
            if (string.IsNullOrWhiteSpace(nombrePermiso))
                throw new InvalidOperationException("El nombre del permiso es requerido.");

            var permisos = ObtenerTodos();
            var permiso = new PermisoSimple(PermisosSistema.NormalizarPermiso(nombrePermiso))
            {
                Id = permisos.Any() ? permisos.Max(p => p.Id) + 1 : 1
            };

            _permisoSimpleMPP.Crear(permiso);
        }

        public void ActualizarPermiso(int permisoId, string nombrePermiso, int usuarioAdmin)
        {
            if (string.IsNullOrWhiteSpace(nombrePermiso))
                throw new InvalidOperationException("El nombre del permiso es requerido.");

            var permiso = ObtenerPorId(permisoId);
            if (permiso == null)
                throw new InvalidOperationException("Permiso no encontrado.");

            permiso.Nombre = PermisosSistema.NormalizarPermiso(nombrePermiso);
            _permisoSimpleMPP.Actualizar(permiso);
        }

        public void EliminarPermiso(int permisoId, int usuarioAdmin)
        {
            _permisoSimpleMPP.Eliminar(permisoId);
        }
    }
}
