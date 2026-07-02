using System.Collections.Generic;
using System.Linq;

namespace Services
{
    public static class PermisosSistema
    {
        public const string ReservarMesa = "ReservarMesa";
        public const string GestionarClientes = "GestionarClientes";
        public const string TomarPedido = "TomarPedido";
        public const string VerMesas = "VerMesas";
        public const string GestionarMenu = "GestionarMenu";
        public const string PrepararPedido = "PrepararPedido";
        public const string GestionarInsumos = "GestionarInsumos";
        public const string GestionarRecetas = "GestionarRecetas";
        public const string GestionarStock = "GestionarStock";
        public const string GenerarFactura = "GenerarFactura";
        public const string GenerarReporteFinanciero = "GenerarReporteFinanciero";
        public const string GestionarPermisos = "GestionarPermisos";
        public const string GestionarProveedores = "GestionarProveedores";
        public const string GenerarDashboard = "GenerarDashboard";
        public const string VerBitacora = "VerBitacora";
        public const string RealizarBackup = "RealizarBackup";
        public const string RealizarRestore = "RealizarRestore";

        public static readonly IReadOnlyList<(int Id, string Nombre)> PermisosMenu = new List<(int, string)>
        {
            (45, ReservarMesa),
            (46, GestionarClientes),
            (47, TomarPedido),
            (48, PrepararPedido),
            (49, GestionarStock),
            (50, GestionarProveedores),
            (51, GenerarDashboard),
            (52, VerBitacora),
            (53, RealizarBackup),
            (54, RealizarRestore),
            (57, GestionarRecetas),
            (58, GestionarMenu)
        };

        public static readonly IReadOnlyList<(int Id, string Nombre)> PermisosCompatibilidad = new List<(int, string)>
        {
            (38, GenerarReporteFinanciero),
            (40, GestionarPermisos),
            (55, VerMesas),
            (56, GestionarInsumos)
        };

        public static IEnumerable<(int Id, string Nombre)> ObtenerPermisosBase()
        {
            return PermisosCompatibilidad
                .Concat(PermisosMenu)
                .GroupBy(p => p.Nombre)
                .Select(g => g.First());
        }

        public static PermisoSimple CrearPermiso(string nombre)
        {
            var permiso = ObtenerPermisosBase().FirstOrDefault(p => p.Nombre == nombre);
            var id = permiso.Nombre == null ? 0 : permiso.Id;
            return new PermisoSimple(nombre) { Id = id };
        }

        public static Rol CrearRolRecepcionista()
        {
            var rol = new Rol("Recepcionista") { Id = 100 };
            rol.AgregarPermiso(CrearPermiso(ReservarMesa));
            rol.AgregarPermiso(CrearPermiso(GestionarClientes));
            return rol;
        }

        public static Rol CrearRolMozo()
        {
            var rol = new Rol("Mozo") { Id = 200 };
            rol.AgregarPermiso(CrearPermiso(TomarPedido));
            rol.AgregarPermiso(CrearPermiso(VerMesas));
            return rol;
        }

        public static Rol CrearRolCocinero()
        {
            var rol = new Rol("Cocinero") { Id = 300 };
            rol.AgregarPermiso(CrearPermiso(PrepararPedido));
            rol.AgregarPermiso(CrearPermiso(GestionarInsumos));
            return rol;
        }

        public static Rol CrearRolCajero()
        {
            var rol = new Rol("Cajero") { Id = 500 };
            rol.AgregarPermiso(CrearPermiso(GenerarFactura));
            return rol;
        }

        public static Rol CrearRolGerente()
        {
            var rol = new Rol("Gerente") { Id = 600 };
            rol.AgregarPermiso(CrearPermiso(GenerarDashboard));
            rol.AgregarPermiso(CrearPermiso(GenerarReporteFinanciero));
            return rol;
        }

        public static Rol CrearRolAdministrador()
        {
            var rol = new Rol("Administrador") { Id = 400 };
            rol.AgregarPermiso(CrearRolRecepcionista());
            rol.AgregarPermiso(CrearRolMozo());
            rol.AgregarPermiso(CrearRolCocinero());
            rol.AgregarPermiso(CrearRolCajero());
            rol.AgregarPermiso(CrearRolGerente());

            foreach (var permiso in ObtenerPermisosBase())
                rol.AgregarPermiso(new PermisoSimple(permiso.Nombre) { Id = permiso.Id });

            return rol;
        }
    }
}
