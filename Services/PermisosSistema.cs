using System;
using System.Collections.Generic;
using System.Linq;

namespace Services
{
    public static class PermisosSistema
    {
        public const string AbmUsuarios = "ABM Usuarios";
        public const string GestionRolesPermisos = "Gestión Roles/Permisos";
        public const string AbmClientes = "ABM Clientes";
        public const string Reservas = "Reservas";
        public const string Mesas = "Mesas";
        public const string Pedidos = "Pedidos";
        public const string Facturacion = "Facturación";
        public const string Pagos = "Pagos";
        public const string Cocina = "Cocina";
        public const string Menu = "Menú";
        public const string Recetas = "Recetas";
        public const string Insumos = "Insumos";
        public const string AbmProveedores = "ABM Proveedores";
        public const string Reposicion = "Reposición";
        public const string Stock = "Stock";
        public const string Dashboard = "Dashboard";
        public const string Detalle = "Detalle";
        public const string Bitacora = "Bitácora";
        public const string Backups = "Backups";

        public const string RolAdministrador = "Administrador";
        public const string RolCajero = "Cajero";
        public const string RolCocinero = "Cocinero";
        public const string RolGerente = "Gerente";
        public const string RolMozo = "Mozo";
        public const string RolRecepcionista = "Recepcionista";
        public const string RolRepositor = "Repositor";

        public const string GestionarUsuarios = AbmUsuarios;
        public const string GestionarPermisos = GestionRolesPermisos;
        public const string GestionarClientes = AbmClientes;
        public const string VerClientes = AbmClientes;
        public const string RegistrarCliente = AbmClientes;
        public const string ModificarCliente = AbmClientes;
        public const string EliminarCliente = AbmClientes;
        public const string ReservarMesa = Reservas;
        public const string VerReservas = Reservas;
        public const string RegistrarReserva = Reservas;
        public const string ModificarReserva = Reservas;
        public const string CancelarReserva = Reservas;
        public const string ConfirmarReserva = Reservas;
        public const string VerMesas = Mesas;
        public const string RegistrarMesa = Mesas;
        public const string ModificarMesa = Mesas;
        public const string TomarPedido = Pedidos;
        public const string GenerarFactura = Facturacion;
        public const string GestionarPagos = Pagos;
        public const string PrepararPedido = Cocina;
        public const string GestionarMenu = Menu;
        public const string GestionarRecetas = Recetas;
        public const string GestionarInsumos = Insumos;
        public const string GestionarProveedores = AbmProveedores;
        public const string VerProveedores = AbmProveedores;
        public const string RegistrarProveedor = AbmProveedores;
        public const string ModificarProveedor = AbmProveedores;
        public const string EliminarProveedor = AbmProveedores;
        public const string GestionarReposicion = Reposicion;
        public const string GestionarStock = Stock;
        public const string GenerarDashboard = Dashboard;
        public const string GenerarReporteFinanciero = Detalle;
        public const string VerBitacora = Bitacora;
        public const string RealizarBackup = Backups;
        public const string RealizarRestore = Backups;

        private static readonly IReadOnlyList<PermisoBaseDefinicion> PermisosBase = new List<PermisoBaseDefinicion>
        {
            new PermisoBaseDefinicion(80, AbmUsuarios, "Usuarios", AbmUsuarios, 10, 10),
            new PermisoBaseDefinicion(81, GestionRolesPermisos, "Usuarios", GestionRolesPermisos, 10, 20),
            new PermisoBaseDefinicion(82, AbmClientes, "Reservación", AbmClientes, 20, 10),
            new PermisoBaseDefinicion(83, Reservas, "Reservación", Reservas, 20, 20),
            new PermisoBaseDefinicion(84, Mesas, "Servicio", Mesas, 30, 10),
            new PermisoBaseDefinicion(85, Pedidos, "Servicio", Pedidos, 30, 20),
            new PermisoBaseDefinicion(86, Facturacion, "Facturación", Facturacion, 40, 10),
            new PermisoBaseDefinicion(87, Pagos, "Facturación", Pagos, 40, 20),
            new PermisoBaseDefinicion(88, Cocina, "Operación", Cocina, 50, 10),
            new PermisoBaseDefinicion(89, Menu, "Operación", Menu, 50, 20),
            new PermisoBaseDefinicion(90, Recetas, "Operación", Recetas, 50, 30),
            new PermisoBaseDefinicion(91, Insumos, "Operación", Insumos, 50, 40),
            new PermisoBaseDefinicion(92, AbmProveedores, "Suministro", AbmProveedores, 60, 10),
            new PermisoBaseDefinicion(93, Reposicion, "Suministro", Reposicion, 60, 20),
            new PermisoBaseDefinicion(94, Stock, "Suministro", Stock, 60, 30),
            new PermisoBaseDefinicion(95, Dashboard, "Reporte", Dashboard, 70, 10),
            new PermisoBaseDefinicion(96, Detalle, "Reporte", Detalle, 70, 20),
            new PermisoBaseDefinicion(97, Bitacora, "Sistema", Bitacora, 80, 10),
            new PermisoBaseDefinicion(98, Backups, "Sistema", Backups, 80, 20)
        };

        private static readonly IReadOnlyList<RolActorDefinicion> RolesActorBase = new List<RolActorDefinicion>
        {
            new RolActorDefinicion(100, RolRecepcionista, AbmClientes, Reservas),
            new RolActorDefinicion(200, RolMozo, Mesas, Pedidos),
            new RolActorDefinicion(300, RolCocinero, Cocina, Insumos),
            new RolActorDefinicion(400, RolAdministrador, PermisosBase.Select(p => p.Nombre).ToArray()),
            new RolActorDefinicion(500, RolCajero, Facturacion, Pagos),
            new RolActorDefinicion(600, RolGerente, AbmUsuarios, Dashboard, Detalle, Bitacora),
            new RolActorDefinicion(700, RolRepositor, AbmProveedores, Reposicion, Stock)
        };

        private static readonly IReadOnlyDictionary<string, string> PermisosLegacy = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["ConsultarDisponibilidad"] = Reservas,
            ["ReservarMesa"] = Reservas,
            ["VerReservas"] = Reservas,
            ["RegistrarReserva"] = Reservas,
            ["ModificarReserva"] = Reservas,
            ["CancelarReserva"] = Reservas,
            ["ConfirmarReserva"] = Reservas,
            ["GestionarClientes"] = AbmClientes,
            ["VerClientes"] = AbmClientes,
            ["RegistrarCliente"] = AbmClientes,
            ["ModificarCliente"] = AbmClientes,
            ["EliminarCliente"] = AbmClientes,
            ["ConsultarHistorialCliente"] = AbmClientes,
            ["VerMesas"] = Mesas,
            ["RegistrarMesa"] = Mesas,
            ["ModificarMesa"] = Mesas,
            ["OcuparMesa"] = Mesas,
            ["LiberarMesa"] = Mesas,
            ["ConsultarEstadoMesas"] = Mesas,
            ["TomarPedido"] = Pedidos,
            ["RegistrarPedido"] = Pedidos,
            ["EntregarPedido"] = Pedidos,
            ["ConsultarPedidosOperativo"] = Pedidos,
            ["PrepararPedido"] = Cocina,
            ["PreparerPedido"] = Cocina,
            ["ConsultarPedidosCocinero"] = Cocina,
            ["FinalizarPedido"] = Cocina,
            ["DescontarInsumos"] = Cocina,
            ["GenerarFactura"] = Facturacion,
            ["AplicarDescuentos"] = Facturacion,
            ["EmitirFactura"] = Facturacion,
            ["GestionarPagos"] = Pagos,
            ["RegistrarPago"] = Pagos,
            ["ValidarTransaccion"] = Pagos,
            ["EmitirRecibo"] = Pagos,
            ["GestionarMenu"] = Menu,
            ["GestionarRecetas"] = Recetas,
            ["GestionarInsumos"] = Insumos,
            ["RegistrarInsumo"] = Insumos,
            ["IngresarInsumo"] = Insumos,
            ["ActualizarInsumo"] = Insumos,
            ["GestionarProveedores"] = AbmProveedores,
            ["VerProveedores"] = AbmProveedores,
            ["RegistrarProveedor"] = AbmProveedores,
            ["ModificarProveedor"] = AbmProveedores,
            ["EliminarProveedor"] = AbmProveedores,
            ["ConsultarProveedores"] = AbmProveedores,
            ["GestionarReposicion"] = Reposicion,
            ["GenerarOrdenCompra"] = Reposicion,
            ["EnviarOrdenProveedor"] = Reposicion,
            ["RecibirMercaderia"] = Reposicion,
            ["GestionarStock"] = Stock,
            ["ConsultarStock"] = Stock,
            ["GestionarAlertas"] = Stock,
            ["GenerarDashboard"] = Dashboard,
            ["GenerarReporteVentas"] = Detalle,
            ["GenerarReporteStock"] = Detalle,
            ["GenerarReporteFinanciero"] = Detalle,
            ["GenerarReportePedidos"] = Detalle,
            ["GestionarUsuarios"] = AbmUsuarios,
            ["GestionarPermisos"] = GestionRolesPermisos,
            ["GestionarRoles"] = GestionRolesPermisos,
            ["VerBitacora"] = Bitacora,
            ["VerRegistrosAuditoria"] = Bitacora,
            ["ConfigurarSistema"] = GestionRolesPermisos,
            ["RealizarBackup"] = Backups,
            ["RealizarRestore"] = Backups
        };

        public static IEnumerable<(int Id, string Nombre)> ObtenerPermisosBase()
        {
            return PermisosBase.Select(p => (p.Id, p.Nombre));
        }

        public static IEnumerable<string> ObtenerNombresPermisosBase()
        {
            return PermisosBase.Select(p => p.Nombre);
        }

        public static bool EsRolActor(string nombreRol)
        {
            return RolesActorBase.Any(r => string.Equals(r.Nombre, nombreRol, StringComparison.OrdinalIgnoreCase));
        }

        public static int ObtenerOrdenRolActor(string nombreRol)
        {
            var indice = RolesActorBase
                .Select((rol, index) => new { rol.Nombre, index })
                .FirstOrDefault(r => string.Equals(r.Nombre, nombreRol, StringComparison.OrdinalIgnoreCase));

            return indice?.index ?? int.MaxValue;
        }

        public static IEnumerable<(int Id, string Nombre, IReadOnlyList<string> Permisos)> ObtenerRolesActorBase()
        {
            return RolesActorBase.Select(r =>
                (r.Id, r.Nombre, (IReadOnlyList<string>)r.Permisos.ToList()));
        }

        public static bool EsPermisoBase(string nombrePermiso)
        {
            return PermisosBase.Any(p =>
                string.Equals(p.Nombre, NormalizarPermiso(nombrePermiso), StringComparison.Ordinal));
        }

        public static string NormalizarPermiso(string nombrePermiso)
        {
            if (string.IsNullOrWhiteSpace(nombrePermiso))
                return nombrePermiso;

            return PermisosLegacy.TryGetValue(nombrePermiso, out var permisoVista)
                ? permisoVista
                : nombrePermiso;
        }

        public static bool PermisosEquivalentes(string permisoAsignado, string permisoRequerido)
        {
            return string.Equals(
                NormalizarPermiso(permisoAsignado),
                NormalizarPermiso(permisoRequerido),
                StringComparison.Ordinal);
        }

        public static PermisoAgrupacionInfo ObtenerAgrupacionPermiso(string nombrePermiso)
        {
            var nombreNormalizado = NormalizarPermiso(nombrePermiso);
            var definicion = PermisosBase.FirstOrDefault(p =>
                string.Equals(p.Nombre, nombreNormalizado, StringComparison.Ordinal));

            return definicion == null
                ? new PermisoAgrupacionInfo("Otros", "Otros", int.MaxValue, int.MaxValue, int.MaxValue)
                : new PermisoAgrupacionInfo(
                    definicion.Seccion,
                    definicion.Vista,
                    definicion.OrdenSeccion,
                    definicion.OrdenVista,
                    10);
        }

        private sealed class PermisoBaseDefinicion
        {
            public PermisoBaseDefinicion(
                int id,
                string nombre,
                string seccion,
                string vista,
                int ordenSeccion,
                int ordenVista)
            {
                Id = id;
                Nombre = nombre;
                Seccion = seccion;
                Vista = vista;
                OrdenSeccion = ordenSeccion;
                OrdenVista = ordenVista;
            }

            public int Id { get; }
            public string Nombre { get; }
            public string Seccion { get; }
            public string Vista { get; }
            public int OrdenSeccion { get; }
            public int OrdenVista { get; }
        }

        private sealed class RolActorDefinicion
        {
            public RolActorDefinicion(int id, string nombre, params string[] permisos)
            {
                Id = id;
                Nombre = nombre;
                Permisos = permisos?.ToList() ?? new List<string>();
            }

            public int Id { get; }
            public string Nombre { get; }
            public List<string> Permisos { get; }
        }

        public sealed class PermisoAgrupacionInfo
        {
            public PermisoAgrupacionInfo(string seccion, string vista, int ordenSeccion, int ordenVista, int ordenPermiso)
            {
                Seccion = seccion;
                Vista = vista;
                OrdenSeccion = ordenSeccion;
                OrdenVista = ordenVista;
                OrdenPermiso = ordenPermiso;
            }

            public string Seccion { get; }
            public string Vista { get; }
            public int OrdenSeccion { get; }
            public int OrdenVista { get; }
            public int OrdenPermiso { get; }
        }
    }
}
