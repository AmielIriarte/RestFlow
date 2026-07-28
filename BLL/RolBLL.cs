using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;

namespace BLL
{
    public class RolBLL
    {
        private readonly RolMPP _rolMPP;
        private readonly PermisoSimpleBLL _permisoSimpleBLL;

        public RolBLL()
        {
            _rolMPP = new RolMPP();
            _permisoSimpleBLL = new PermisoSimpleBLL();
        }

        public static RolBE CrearRolRecepcionista()
        {
            return CrearRolActor(PermisosSistemaBE.RolRecepcionista);
        }

        public static RolBE CrearRolMozo()
        {
            return CrearRolActor(PermisosSistemaBE.RolMozo);
        }

        public static RolBE CrearRolCocinero()
        {
            return CrearRolActor(PermisosSistemaBE.RolCocinero);
        }

        public static RolBE CrearRolCajero()
        {
            return CrearRolActor(PermisosSistemaBE.RolCajero);
        }

        public static RolBE CrearRolGerente()
        {
            return CrearRolActor(PermisosSistemaBE.RolGerente);
        }

        public static RolBE CrearRolRepositor()
        {
            return CrearRolActor(PermisosSistemaBE.RolRepositor);
        }

        public static RolBE CrearRolAdministrador()
        {
            return CrearRolActor(PermisosSistemaBE.RolAdministrador);
        }

        private static RolBE CrearRolActor(string nombreRol)
        {
            var definicion = PermisosSistemaBE.ObtenerRolesBase().FirstOrDefault(
                r => string.Equals(r.Nombre, nombreRol, StringComparison.OrdinalIgnoreCase)) as RolBE;

            if (definicion == null)
            {
                return new RolBE(nombreRol);
            }

            return definicion;
        }

        public List<RolBE> ObtenerRoles()
        {
            var rolesCatalogo = _rolMPP.ObtenerTodos();
            var permisosCatalogo = _permisoSimpleBLL.ObtenerTodos();

            return rolesCatalogo
                .Select(rol => ClonarRolResuelto(rol, rolesCatalogo, permisosCatalogo))
                .ToList();
        }

        public RolBE ObtenerRolPorId(int id)
        {
            return _rolMPP.ObtenerPorId(id);
        }

        public List<PermisosComposite> ObtenerPermisosDelRol(int rolId)
        {
            var rol = ObtenerRolPorId(rolId);
            return SincronizarRolConCatalogo(rol)?.ObtenerComponentes() ?? new List<PermisosComposite>();
        }

        public PermisosComposite SincronizarComponenteConCatalogo(PermisosComposite componente)
        {
            return SincronizarComponenteConCatalogo(
                componente,
                ObtenerRolesCatalogo(),
                _permisoSimpleBLL.ObtenerTodos());
        }

        public void CrearRol(string nombreRol, int usuarioAdmin)
        {
            if (string.IsNullOrWhiteSpace(nombreRol))
                throw new InvalidOperationException("El nombre del rol es requerido.");

            var roles = _rolMPP.ObtenerTodos();
            var rol = new RolBE(nombreRol) { Id = roles.Any() ? roles.Max(r => r.Id) + 1 : 1 };
            _rolMPP.Crear(rol);
        }

        public void ActualizarRol(int rolId, string nombreRol, int usuarioAdmin)
        {
            if (string.IsNullOrWhiteSpace(nombreRol))
                throw new InvalidOperationException("El nombre del rol es requerido.");

            var rol = ObtenerRolPorId(rolId);
            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");

            rol.Nombre = nombreRol;
            _rolMPP.Actualizar(rol);
        }

        public void ActualizarRolCompleto(RolBE rol)
        {
            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");

            _rolMPP.Actualizar(rol);
        }

        public void EliminarRol(int rolId, int usuarioAdmin)
        {
            _rolMPP.Eliminar(rolId);
        }

        public void AgregarPermisoARol(int rolId, int permisoId, int usuarioAdmin)
        {
            var rol = ObtenerRolPorId(rolId);
            var permiso = _permisoSimpleBLL.ObtenerPorIdOCatalogoSistema(permisoId);

            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");
            if (permiso == null)
                throw new InvalidOperationException("Permiso no encontrado.");

            rol.AgregarComponente(permiso);
            _rolMPP.Actualizar(rol);
        }

        public void AgregarRolARol(int rolPadreId, int rolHijoId, int usuarioAdmin)
        {
            if (rolPadreId == rolHijoId)
                throw new InvalidOperationException("Un rol no puede asociarse a si mismo.");

            var rolPadre = ObtenerRolPorId(rolPadreId);
            var rolHijo = ObtenerRolPorId(rolHijoId);

            if (rolPadre == null)
                throw new InvalidOperationException("Rol padre no encontrado.");
            if (rolHijo == null)
                throw new InvalidOperationException("Rol hijo no encontrado.");

            if (RolContieneRol(rolHijo, rolPadreId))
                throw new InvalidOperationException("No se puede generar una relacion circular entre roles.");

            rolPadre.AgregarComponente(rolHijo);
            _rolMPP.Actualizar(rolPadre);
        }

        public void EliminarPermisoDeRol(int rolId, int permisoId, int usuarioAdmin)
        {
            var rol = ObtenerRolPorId(rolId);
            var permiso = _permisoSimpleBLL.ObtenerPorIdOCatalogoSistema(permisoId);

            if (rol == null)
                throw new InvalidOperationException("Rol no encontrado.");
            if (permiso == null)
                throw new InvalidOperationException("Permiso no encontrado.");

            rol.EliminarComponente(permiso);
            _rolMPP.Actualizar(rol);
        }

        public void EliminarRolDeRol(int rolPadreId, int rolHijoId, int usuarioAdmin)
        {
            var rolPadre = ObtenerRolPorId(rolPadreId);
            var rolHijo = ObtenerRolPorId(rolHijoId);

            if (rolPadre == null)
                throw new InvalidOperationException("Rol padre no encontrado.");
            if (rolHijo == null)
                throw new InvalidOperationException("Rol hijo no encontrado.");

            rolPadre.EliminarComponente(rolHijo);
            _rolMPP.Actualizar(rolPadre);
        }

        internal List<RolBE> ObtenerRolesCatalogo()
        {
            return _rolMPP.ObtenerTodos();
        }

        internal PermisosComposite SincronizarComponenteConCatalogo(
            PermisosComposite componente,
            List<RolBE> rolesCatalogo,
            List<PermisoSimpleBE> permisosCatalogo)
        {
            return ClonarComponenteResuelto(componente, rolesCatalogo, permisosCatalogo);
        }

        private RolBE SincronizarRolConCatalogo(RolBE rol)
        {
            return ClonarRolResuelto(rol, ObtenerRolesCatalogo(), _permisoSimpleBLL.ObtenerTodos());
        }

        private PermisosComposite ClonarComponenteResuelto(
            PermisosComposite componente,
            List<RolBE> rolesCatalogo,
            List<PermisoSimpleBE> permisosCatalogo)
        {
            if (componente is RolBE rol)
                return ClonarRolResuelto(rol, rolesCatalogo, permisosCatalogo);

            if (componente is PermisoSimpleBE permiso)
                return ClonarPermisoResuelto(permiso, permisosCatalogo);

            return null;
        }

        private RolBE ClonarRolResuelto(RolBE rol, List<RolBE> rolesCatalogo, List<PermisoSimpleBE> permisosCatalogo)
        {
            if (rol == null)
                return null;

            var rolCatalogo = rolesCatalogo
                .FirstOrDefault(r => r.Id == rol.Id
                    || string.Equals(r.Nombre, rol.Nombre, StringComparison.OrdinalIgnoreCase));

            var origen = rolCatalogo ?? rol;
            var copia = new RolBE(origen.Nombre) { Id = origen.Id };

            foreach (var permiso in origen.ObtenerComponentes())
            {
                PermisosComposite componente = permiso is RolBE rolHijo
                    ? ClonarRolLocal(rolHijo, rolesCatalogo, permisosCatalogo, new HashSet<int> { copia.Id })
                    : ClonarPermisoResuelto(permiso as PermisoSimpleBE, permisosCatalogo);

                if (componente != null)
                    copia.AgregarComponente(componente);
            }

            return copia;
        }

        private RolBE ClonarRolLocal(
            RolBE rol,
            List<RolBE> rolesCatalogo,
            List<PermisoSimpleBE> permisosCatalogo,
            HashSet<int> rolesVisitados)
        {
            if (rol == null)
                return null;

            if (rolesVisitados.Contains(rol.Id))
                return new RolBE(rol.Nombre) { Id = rol.Id };

            var nuevaRuta = new HashSet<int>(rolesVisitados) { rol.Id };
            var rolCatalogo = rolesCatalogo
                .FirstOrDefault(r => r.Id == rol.Id
                    || string.Equals(r.Nombre, rol.Nombre, StringComparison.OrdinalIgnoreCase));
            var origen = rolCatalogo ?? rol;
            var copia = new RolBE(origen.Nombre) { Id = origen.Id };

            foreach (var permiso in origen.ObtenerComponentes())
            {
                PermisosComposite componente = permiso is RolBE rolHijo
                    ? ClonarRolLocal(rolHijo, rolesCatalogo, permisosCatalogo, nuevaRuta)
                    : ClonarPermisoResuelto(permiso as PermisoSimpleBE, permisosCatalogo);

                if (componente != null)
                    copia.AgregarComponente(componente);
            }

            return copia;
        }

        private PermisoSimpleBE ClonarPermisoResuelto(PermisoSimpleBE permiso, List<PermisoSimpleBE> permisosCatalogo)
        {
            if (permiso == null)
                return null;

            var permisoCatalogo = permisosCatalogo
                .FirstOrDefault(p => p.Id == permiso.Id
                    || string.Equals(p.Nombre, permiso.Nombre, StringComparison.OrdinalIgnoreCase));

            var origen = permisoCatalogo ?? permiso;
            return new PermisoSimpleBE(origen.Nombre) { Id = origen.Id };
        }

        private static bool RolContieneRol(RolBE rol, int rolBuscadoId)
        {
            if (rol == null)
                return false;

            foreach (var componente in rol.ObtenerComponentes())
            {
                if (componente is not RolBE rolHijo)
                    continue;

                if (rolHijo.Id == rolBuscadoId || RolContieneRol(rolHijo, rolBuscadoId))
                    return true;
            }

            return false;
        }
    }
}
