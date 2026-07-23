using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Mapper;
using Services;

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

        public static Rol CrearRolRecepcionista()
        {
            return CrearRolActor(PermisosSistema.RolRecepcionista);
        }

        public static Rol CrearRolMozo()
        {
            return CrearRolActor(PermisosSistema.RolMozo);
        }

        public static Rol CrearRolCocinero()
        {
            return CrearRolActor(PermisosSistema.RolCocinero);
        }

        public static Rol CrearRolCajero()
        {
            return CrearRolActor(PermisosSistema.RolCajero);
        }

        public static Rol CrearRolGerente()
        {
            return CrearRolActor(PermisosSistema.RolGerente);
        }

        public static Rol CrearRolRepositor()
        {
            return CrearRolActor(PermisosSistema.RolRepositor);
        }

        public static Rol CrearRolAdministrador()
        {
            return CrearRolActor(PermisosSistema.RolAdministrador);
        }

        private static Rol CrearRolActor(string nombreRol)
        {
            var definicion = PermisosSistema.ObtenerRolesActorBase()
                .FirstOrDefault(r => string.Equals(r.Nombre, nombreRol, StringComparison.OrdinalIgnoreCase));

            if (definicion.Nombre == null)
                return new Rol(nombreRol);

            var rol = new Rol(definicion.Nombre) { Id = definicion.Id };
            foreach (var permiso in definicion.Permisos)
                rol.AgregarComponente(PermisoSimpleBLL.Crear(permiso));

            return rol;
        }

        public List<Rol> ObtenerRoles()
        {
            var rolesCatalogo = _rolMPP.ObtenerTodos();
            var permisosCatalogo = _permisoSimpleBLL.ObtenerTodos();

            return rolesCatalogo
                .Select(rol => ClonarRolResuelto(rol, rolesCatalogo, permisosCatalogo))
                .ToList();
        }

        public Rol ObtenerRolPorId(int id)
        {
            return _rolMPP.ObtenerPorId(id);
        }

        public List<PermisoComponent> ObtenerPermisosDelRol(int rolId)
        {
            var rol = ObtenerRolPorId(rolId);
            return SincronizarRolConCatalogo(rol)?.ObtenerComponentes() ?? new List<PermisoComponent>();
        }

        public PermisoComponent SincronizarComponenteConCatalogo(PermisoComponent componente)
        {
            return ClonarComponenteResuelto(componente, _rolMPP.ObtenerTodos(), _permisoSimpleBLL.ObtenerTodos());
        }

        public void CrearRol(string nombreRol, int usuarioAdmin)
        {
            if (string.IsNullOrWhiteSpace(nombreRol))
                throw new InvalidOperationException("El nombre del rol es requerido.");

            var roles = _rolMPP.ObtenerTodos();
            var rol = new Rol(nombreRol) { Id = roles.Any() ? roles.Max(r => r.Id) + 1 : 1 };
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

        public void ActualizarRolCompleto(Rol rol)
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

        private Rol SincronizarRolConCatalogo(Rol rol)
        {
            return ClonarRolResuelto(rol, _rolMPP.ObtenerTodos(), _permisoSimpleBLL.ObtenerTodos());
        }

        private PermisoComponent ClonarComponenteResuelto(
            PermisoComponent componente,
            List<Rol> rolesCatalogo,
            List<PermisoSimple> permisosCatalogo)
        {
            if (componente is Rol rol)
                return ClonarRolResuelto(rol, rolesCatalogo, permisosCatalogo);

            if (componente is PermisoSimple permiso)
                return ClonarPermisoResuelto(permiso, permisosCatalogo);

            return null;
        }

        private Rol ClonarRolResuelto(Rol rol, List<Rol> rolesCatalogo, List<PermisoSimple> permisosCatalogo)
        {
            if (rol == null)
                return null;

            var rolCatalogo = rolesCatalogo
                .FirstOrDefault(r => r.Id == rol.Id
                    || string.Equals(r.Nombre, rol.Nombre, StringComparison.OrdinalIgnoreCase));

            var origen = rolCatalogo ?? rol;
            var copia = new Rol(origen.Nombre) { Id = origen.Id };

            foreach (var permiso in origen.ObtenerComponentes())
            {
                PermisoComponent componente = permiso is Rol rolHijo
                    ? ClonarRolLocal(rolHijo, rolesCatalogo, permisosCatalogo, new HashSet<int> { copia.Id })
                    : ClonarPermisoResuelto(permiso as PermisoSimple, permisosCatalogo);

                if (componente != null)
                    copia.AgregarComponente(componente);
            }

            return copia;
        }

        private Rol ClonarRolLocal(
            Rol rol,
            List<Rol> rolesCatalogo,
            List<PermisoSimple> permisosCatalogo,
            HashSet<int> rolesVisitados)
        {
            if (rol == null)
                return null;

            if (rolesVisitados.Contains(rol.Id))
                return new Rol(rol.Nombre) { Id = rol.Id };

            var nuevaRuta = new HashSet<int>(rolesVisitados) { rol.Id };
            var rolCatalogo = rolesCatalogo
                .FirstOrDefault(r => r.Id == rol.Id
                    || string.Equals(r.Nombre, rol.Nombre, StringComparison.OrdinalIgnoreCase));
            var origen = rolCatalogo ?? rol;
            var copia = new Rol(origen.Nombre) { Id = origen.Id };

            foreach (var permiso in origen.ObtenerComponentes())
            {
                PermisoComponent componente = permiso is Rol rolHijo
                    ? ClonarRolLocal(rolHijo, rolesCatalogo, permisosCatalogo, nuevaRuta)
                    : ClonarPermisoResuelto(permiso as PermisoSimple, permisosCatalogo);

                if (componente != null)
                    copia.AgregarComponente(componente);
            }

            return copia;
        }

        private PermisoSimple ClonarPermisoResuelto(PermisoSimple permiso, List<PermisoSimple> permisosCatalogo)
        {
            if (permiso == null)
                return null;

            var permisoCatalogo = permisosCatalogo
                .FirstOrDefault(p => p.Id == permiso.Id
                    || string.Equals(p.Nombre, permiso.Nombre, StringComparison.OrdinalIgnoreCase));

            var origen = permisoCatalogo ?? permiso;
            return new PermisoSimple(origen.Nombre) { Id = origen.Id };
        }

        private static bool RolContieneRol(Rol rol, int rolBuscadoId)
        {
            if (rol == null)
                return false;

            foreach (var componente in rol.ObtenerComponentes())
            {
                if (componente is not Rol rolHijo)
                    continue;

                if (rolHijo.Id == rolBuscadoId || RolContieneRol(rolHijo, rolBuscadoId))
                    return true;
            }

            return false;
        }
    }
}
