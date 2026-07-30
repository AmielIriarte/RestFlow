using BE;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    /// <summary>
    /// Clase que define el comportamiento de los permisos y roles del sistema.
    /// Tiene métodos para realizar obtenciones y verificaciones sobre los roles y permisos base.
    /// Se usan en comun con la capa de negocio BLL y CTRL_UI
    /// </summary>
    public static class PermisosSistemaBLL
    {
        public static IEnumerable<PermisoSimpleBE> ObtenerPermisosBase()
        {   // Obtiene una copia de los permisos base definidos en PermisosSistemaBE
            return PermisosSistemaBE.PermisosBase.Select(CrearCopiaPermiso).ToList();
        }

        public static IEnumerable<RolBE> ObtenerRolesBase()
        {   // Obtiene una copia de los roles actor definidos en PermisosSistemaBE
            return PermisosSistemaBE.RolesActorBase.Select(CrearCopiaRol).ToList();
        }

        public static int ObtenerOrdenRolActor(string nombreRol)
        {   // Obtiene el orden del rol actor definido en PermisosSistemaBE, o int.MaxValue si no se encuentra
            var rol = PermisosSistemaBE.RolesActorBase.FirstOrDefault(r =>
                string.Equals(r.Nombre, nombreRol, StringComparison.OrdinalIgnoreCase));

            return rol?.OrdenSistema ?? int.MaxValue;
        }

        public static bool EsPermisoBase(string nombrePermiso)
        {   // Verifica si un nombre de permiso corresponde a un permiso base definido en PermisosSistemaBE
            var nombreNormalizado = NormalizarPermiso(nombrePermiso);
            return PermisosSistemaBE.PermisosBase.Any(
                p => string.Equals(p.Nombre, nombreNormalizado, StringComparison.Ordinal));
        }

        public static string NormalizarPermiso(string nombrePermiso)
        {   // Normaliza el nombre del permiso eliminando espacios en blanco al inicio y al final
            if (string.IsNullOrWhiteSpace(nombrePermiso)) return nombrePermiso;

            return nombrePermiso.Trim();
        }

        public static PermisoSimpleBE ObtenerAgrupacionPermiso(string nombrePermiso)
        {   // Obtiene la definición de un permiso base por su nombre, o crea una nueva definición si no se encuentra
            var nombreNormalizado = NormalizarPermiso(nombrePermiso);
            var definicion = PermisosSistemaBE.PermisosBase.FirstOrDefault(p =>
                string.Equals(p.Nombre, nombreNormalizado, StringComparison.Ordinal));

            return definicion != null
                ? CrearCopiaPermiso(definicion)
                : new PermisoSimpleBE(nombreNormalizado)
                {
                    Seccion = "Otros",
                    Vista = "Otros",
                    OrdenSeccion = int.MaxValue,
                    OrdenVista = int.MaxValue,
                    OrdenPermiso = int.MaxValue
                };
        }

        private static PermisoSimpleBE CrearCopiaPermiso(PermisoSimpleBE origen)
        {   // Crea una copia de un permiso simple, preservando sus propiedades
            if (origen == null)
                return null;

            return new PermisoSimpleBE(origen.Nombre)
            {
                Id = origen.Id,
                Seccion = origen.Seccion,
                Vista = origen.Vista,
                OrdenSistema = origen.OrdenSistema,
                OrdenSeccion = origen.OrdenSeccion,
                OrdenVista = origen.OrdenVista,
                OrdenPermiso = origen.OrdenPermiso
            };
        }

        private static RolBE CrearCopiaRol(RolBE origen)
        {   // Crea una copia de un rol, preservando sus propiedades y copiando sus permisos y roles hijos
            if (origen == null) return null;

            var rol = new RolBE(origen.Nombre)
            {
                Id = origen.Id,
                Seccion = origen.Seccion,
                Vista = origen.Vista,
                OrdenSistema = origen.OrdenSistema,
                OrdenSeccion = origen.OrdenSeccion,
                OrdenVista = origen.OrdenVista,
                OrdenPermiso = origen.OrdenPermiso
            };

            // Recorro los permisos y roles hijos del rol origen y creo copias para agregarlas al rol
            foreach (var componente in origen.Permisos ?? Enumerable.Empty<PermisosComposite>())
            {
                if (componente is PermisoSimpleBE permiso)
                {
                    rol.Permisos.Add(CrearCopiaPermiso(permiso));
                }
                else if (componente is RolBE rolHijo)
                {
                    rol.Permisos.Add(CrearCopiaRol(rolHijo));
                }
            }
            return rol;
        }
    }
}
