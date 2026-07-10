using System.Collections.Generic;
using System.Linq;

namespace Services
{
    public static class PermisosSistema
    {
        public const string ReservarMesa = "ReservarMesa";
        public const string VerReservas = "VerReservas";
        public const string RegistrarReserva = "RegistrarReserva";
        public const string ModificarReserva = "ModificarReserva";
        public const string CancelarReserva = "CancelarReserva";
        public const string ConfirmarReserva = "ConfirmarReserva";
        public const string GestionarClientes = "GestionarClientes";
        public const string VerClientes = "VerClientes";
        public const string RegistrarCliente = "RegistrarCliente";
        public const string ModificarCliente = "ModificarCliente";
        public const string EliminarCliente = "EliminarCliente";
        public const string TomarPedido = "TomarPedido";
        public const string VerMesas = "VerMesas";
        public const string RegistrarMesa = "RegistrarMesa";
        public const string ModificarMesa = "ModificarMesa";
        public const string GestionarMenu = "GestionarMenu";
        public const string PrepararPedido = "PrepararPedido";
        public const string GestionarInsumos = "GestionarInsumos";
        public const string GestionarRecetas = "GestionarRecetas";
        public const string GestionarStock = "GestionarStock";
        public const string GenerarFactura = "GenerarFactura";
        public const string GenerarReporteFinanciero = "GenerarReporteFinanciero";
        public const string GestionarPermisos = "GestionarPermisos";
        public const string GestionarProveedores = "GestionarProveedores";
        public const string VerProveedores = "VerProveedores";
        public const string RegistrarProveedor = "RegistrarProveedor";
        public const string ModificarProveedor = "ModificarProveedor";
        public const string EliminarProveedor = "EliminarProveedor";
        public const string GenerarDashboard = "GenerarDashboard";
        public const string VerBitacora = "VerBitacora";
        public const string RealizarBackup = "RealizarBackup";
        public const string RealizarRestore = "RealizarRestore";

        private static readonly IReadOnlyList<PermisoBaseDefinicion> PermisosBase = new List<PermisoBaseDefinicion>
        {
            new PermisoBaseDefinicion(38, GenerarReporteFinanciero),
            new PermisoBaseDefinicion(40, GestionarPermisos),
            new PermisoBaseDefinicion(45, ReservarMesa),
            new PermisoBaseDefinicion(46, GestionarClientes),
            new PermisoBaseDefinicion(47, TomarPedido),
            new PermisoBaseDefinicion(48, PrepararPedido),
            new PermisoBaseDefinicion(49, GestionarStock),
            new PermisoBaseDefinicion(50, GestionarProveedores),
            new PermisoBaseDefinicion(51, GenerarDashboard),
            new PermisoBaseDefinicion(52, VerBitacora),
            new PermisoBaseDefinicion(53, RealizarBackup),
            new PermisoBaseDefinicion(54, RealizarRestore),
            new PermisoBaseDefinicion(55, VerMesas),
            new PermisoBaseDefinicion(56, GestionarInsumos),
            new PermisoBaseDefinicion(57, GestionarRecetas),
            new PermisoBaseDefinicion(58, GestionarMenu),
            new PermisoBaseDefinicion(59, RegistrarMesa),
            new PermisoBaseDefinicion(60, ModificarMesa),
            new PermisoBaseDefinicion(61, VerReservas),
            new PermisoBaseDefinicion(62, RegistrarReserva),
            new PermisoBaseDefinicion(63, ModificarReserva),
            new PermisoBaseDefinicion(64, CancelarReserva),
            new PermisoBaseDefinicion(65, ConfirmarReserva),
            new PermisoBaseDefinicion(66, VerClientes),
            new PermisoBaseDefinicion(67, RegistrarCliente),
            new PermisoBaseDefinicion(68, ModificarCliente),
            new PermisoBaseDefinicion(69, EliminarCliente),
            new PermisoBaseDefinicion(70, VerProveedores),
            new PermisoBaseDefinicion(71, RegistrarProveedor),
            new PermisoBaseDefinicion(72, ModificarProveedor),
            new PermisoBaseDefinicion(73, EliminarProveedor)
        };

        private static readonly IReadOnlyList<RolModuloDefinicion> RolesModuloBase = new List<RolModuloDefinicion>
        {
            new RolModuloDefinicion(1000, "Reservas", VerReservas, RegistrarReserva, ModificarReserva, CancelarReserva, ConfirmarReserva),
            new RolModuloDefinicion(1010, "Clientes", VerClientes, RegistrarCliente, ModificarCliente, EliminarCliente),
            new RolModuloDefinicion(1020, "Pedidos", TomarPedido),
            new RolModuloDefinicion(1030, "Mesas", VerMesas, RegistrarMesa, ModificarMesa),
            new RolModuloDefinicion(1040, "Menú", GestionarMenu),
            new RolModuloDefinicion(1050, "Cocina", PrepararPedido),
            new RolModuloDefinicion(1060, "Stock", GestionarStock),
            new RolModuloDefinicion(1070, "Insumos", GestionarInsumos),
            new RolModuloDefinicion(1080, "Recetas", GestionarRecetas),
            new RolModuloDefinicion(1090, "Facturación", GenerarFactura),
            new RolModuloDefinicion(1100, "Reportes", GenerarDashboard, GenerarReporteFinanciero),
            new RolModuloDefinicion(1110, "Proveedores", VerProveedores, RegistrarProveedor, ModificarProveedor, EliminarProveedor),
            new RolModuloDefinicion(1120, "Permisos", GestionarPermisos),
            new RolModuloDefinicion(1130, "Backups", RealizarBackup, RealizarRestore),
            new RolModuloDefinicion(1140, "Bitácora", VerBitacora)
        };

        public static IEnumerable<(int Id, string Nombre)> ObtenerPermisosBase()
        {
            return PermisosBase.Select(p => (p.Id, p.Nombre));
        }

        public static IEnumerable<Rol> ObtenerRolesModuloBase()
        {
            return RolesModuloBase.Select(CrearRolModulo);
        }

        public static PermisoSimple CrearPermiso(string nombre)
        {
            var permiso = PermisosBase.FirstOrDefault(p => p.Nombre == nombre);
            var id = permiso == null ? 0 : permiso.Id;
            return new PermisoSimple(nombre) { Id = id };
        }

        public static Rol CrearRolRecepcionista()
        {
            var rol = new Rol("Recepcionista") { Id = 100 };
            rol.AgregarPermiso(CrearRolModulo("Reservas"));
            rol.AgregarPermiso(CrearRolModulo("Clientes"));
            return rol;
        }

        public static Rol CrearRolMozo()
        {
            var rol = new Rol("Mozo") { Id = 200 };
            rol.AgregarPermiso(CrearRolModulo("Pedidos"));
            rol.AgregarPermiso(CrearRolModulo("Mesas"));
            return rol;
        }

        public static Rol CrearRolCocinero()
        {
            var rol = new Rol("Cocinero") { Id = 300 };
            rol.AgregarPermiso(CrearRolModulo("Cocina"));
            rol.AgregarPermiso(CrearRolModulo("Insumos"));
            return rol;
        }

        public static Rol CrearRolCajero()
        {
            var rol = new Rol("Cajero") { Id = 500 };
            rol.AgregarPermiso(CrearRolModulo("Facturación"));
            return rol;
        }

        public static Rol CrearRolGerente()
        {
            var rol = new Rol("Gerente") { Id = 600 };
            rol.AgregarPermiso(CrearRolModulo("Reportes"));
            rol.AgregarPermiso(CrearRolModulo("Bitácora"));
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

            foreach (var rolModulo in ObtenerRolesModuloBase())
                rol.AgregarPermiso(rolModulo);

            foreach (var permiso in ObtenerPermisosBase())
                rol.AgregarPermiso(new PermisoSimple(permiso.Nombre) { Id = permiso.Id });

            return rol;
        }

        private static Rol CrearRolModulo(string nombreRol)
        {
            var definicion = RolesModuloBase.FirstOrDefault(r => r.Nombre == nombreRol);
            return definicion == null
                ? new Rol(nombreRol)
                : CrearRolModulo(definicion);
        }

        private static Rol CrearRolModulo(RolModuloDefinicion definicion)
        {
            var rol = new Rol(definicion.Nombre) { Id = definicion.Id };
            foreach (var permiso in definicion.Permisos)
                rol.AgregarPermiso(CrearPermiso(permiso));

            return rol;
        }

        private sealed class PermisoBaseDefinicion
        {
            public PermisoBaseDefinicion(int id, string nombre)
            {
                Id = id;
                Nombre = nombre;
            }

            public int Id { get; }
            public string Nombre { get; }
        }

        private sealed class RolModuloDefinicion
        {
            public RolModuloDefinicion(int id, string nombre, params string[] permisos)
            {
                Id = id;
                Nombre = nombre;
                Permisos = permisos?.ToList() ?? new List<string>();
            }

            public int Id { get; }
            public string Nombre { get; }
            public List<string> Permisos { get; }
        }
    }
}
