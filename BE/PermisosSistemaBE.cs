using System;
using System.Collections.Generic;
using System.Linq;

namespace BE
{
    /// <summary>
    /// Clase que contiene las definiciones de los permisos base y los roles actor del sistema.
    /// Los nombres de permisos se consideran canonicos e inmutables desde la inicializacion.
    /// </summary>
    public static class PermisosSistemaBE
    {
        public const string AbmUsuarios = "ABM Usuarios";
        public const string GestionRolesPermisos = "Gestion Roles/Permisos";
        public const string AbmClientes = "ABM Clientes";
        public const string Reservas = "Reservas";
        public const string Mesas = "Mesas";
        public const string Pedidos = "Pedidos";
        public const string Facturacion = "Facturacion";
        public const string Pagos = "Pagos";
        public const string Cocina = "Cocina";
        public const string Menu = "Menu";
        public const string Recetas = "Recetas";
        public const string Insumos = "Insumos";
        public const string AbmProveedores = "ABM Proveedores";
        public const string Reposicion = "Reposicion";
        public const string Stock = "Stock";
        public const string Dashboard = "Dashboard";
        public const string Detalle = "Detalle";
        public const string Bitacora = "Bitacora";
        public const string BackupRestore = "Backup/Restore";

        public const string RolAdministrador = "Administrador";
        public const string RolCajero = "Cajero";
        public const string RolCocinero = "Cocinero";
        public const string RolGerente = "Gerente";
        public const string RolMozo = "Mozo";
        public const string RolRecepcionista = "Recepcionista";
        public const string RolRepositor = "Repositor";

        private static readonly IReadOnlyList<PermisoSimpleBE> PermisosBase = new List<PermisoSimpleBE>
        {
            CrearPermiso(80, AbmUsuarios, "Usuarios", AbmUsuarios, 10, 10),
            CrearPermiso(81, GestionRolesPermisos, "Usuarios", GestionRolesPermisos, 10, 20),
            CrearPermiso(82, AbmClientes, "Reservacion", AbmClientes, 20, 10),
            CrearPermiso(83, Reservas, "Reservacion", Reservas, 20, 20),
            CrearPermiso(84, Mesas, "Servicio", Mesas, 30, 10),
            CrearPermiso(85, Pedidos, "Servicio", Pedidos, 30, 20),
            CrearPermiso(86, Facturacion, "Facturacion", Facturacion, 40, 10),
            CrearPermiso(87, Pagos, "Facturacion", Pagos, 40, 20),
            CrearPermiso(88, Cocina, "Operacion", Cocina, 50, 10),
            CrearPermiso(89, Menu, "Operacion", Menu, 50, 20),
            CrearPermiso(90, Recetas, "Operacion", Recetas, 50, 30),
            CrearPermiso(91, Insumos, "Operacion", Insumos, 50, 40),
            CrearPermiso(92, AbmProveedores, "Suministro", AbmProveedores, 60, 10),
            CrearPermiso(93, Reposicion, "Suministro", Reposicion, 60, 20),
            CrearPermiso(94, Stock, "Suministro", Stock, 60, 30),
            CrearPermiso(95, Dashboard, "Reporte", Dashboard, 70, 10),
            CrearPermiso(96, Detalle, "Reporte", Detalle, 70, 20),
            CrearPermiso(97, Bitacora, "Sistema", Bitacora, 80, 10),
            CrearPermiso(98, BackupRestore, "Sistema", BackupRestore, 80, 20)
        };

        private static readonly IReadOnlyList<RolBE> RolesActorBase = new List<RolBE>
        {
            CrearRolBase(100, RolRecepcionista, 10, AbmClientes, Reservas),
            CrearRolBase(200, RolMozo, 20, Mesas, Pedidos),
            CrearRolBase(300, RolCocinero, 30, Cocina, Insumos),
            CrearRolBase(400, RolAdministrador, 40, PermisosBase.Select(p => p.Nombre).ToArray()),
            CrearRolBase(500, RolCajero, 50, Facturacion, Pagos),
            CrearRolBase(600, RolGerente, 60, AbmUsuarios, Dashboard, Detalle, Bitacora),
            CrearRolBase(700, RolRepositor, 70, AbmProveedores, Reposicion, Stock)
        };

        public static IEnumerable<PermisoSimpleBE> ObtenerPermisosBase()
        {
            return PermisosBase.Select(CrearCopiaPermiso).ToList();
        }

        public static IEnumerable<string> ObtenerNombresPermisosBase()
        {
            return PermisosBase.Select(p => p.Nombre);
        }

        public static IEnumerable<RolBE> ObtenerRolesBase()
        {
            return RolesActorBase.Select(CrearCopiaRol).ToList();
        }

        public static bool EsRolActor(string nombreRol)
        {
            return RolesActorBase.Any(r => string.Equals(r.Nombre, nombreRol, StringComparison.OrdinalIgnoreCase));
        }

        public static int ObtenerOrdenRolActor(string nombreRol)
        {
            var rol = RolesActorBase.FirstOrDefault(r =>
                string.Equals(r.Nombre, nombreRol, StringComparison.OrdinalIgnoreCase));

            return rol?.OrdenSistema ?? int.MaxValue;
        }

        public static bool EsPermisoBase(string nombrePermiso)
        {
            var nombreNormalizado = NormalizarPermiso(nombrePermiso);
            return PermisosBase.Any(p => string.Equals(p.Nombre, nombreNormalizado, StringComparison.Ordinal));
        }

        public static string NormalizarPermiso(string nombrePermiso)
        {
            if (string.IsNullOrWhiteSpace(nombrePermiso))
                return nombrePermiso;

            return nombrePermiso.Trim();
        }

        public static bool PermisosEquivalentes(string permisoAsignado, string permisoRequerido)
        {
            return string.Equals(
                NormalizarPermiso(permisoAsignado),
                NormalizarPermiso(permisoRequerido),
                StringComparison.Ordinal);
        }

        public static PermisoSimpleBE ObtenerAgrupacionPermiso(string nombrePermiso)
        {
            var nombreNormalizado = NormalizarPermiso(nombrePermiso);
            var definicion = PermisosBase.FirstOrDefault(p =>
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

        private static PermisoSimpleBE CrearPermiso(
            int id,
            string nombre,
            string seccion,
            string vista,
            int ordenSeccion,
            int ordenVista)
        {
            return new PermisoSimpleBE(nombre)
            {
                Id = id,
                Seccion = seccion,
                Vista = vista,
                OrdenSeccion = ordenSeccion,
                OrdenVista = ordenVista,
                OrdenPermiso = 10
            };
        }

        private static RolBE CrearRolBase(int id, string nombre, int ordenSistema, params string[] permisos)
        {
            var rol = new RolBE(nombre)
            {
                Id = id,
                OrdenSistema = ordenSistema
            };

            foreach (var permisoNombre in permisos ?? Array.Empty<string>())
            {
                var permiso = PermisosBase.FirstOrDefault(p =>
                    string.Equals(p.Nombre, permisoNombre, StringComparison.Ordinal));

                if (permiso != null)
                    rol.AgregarComponente(CrearCopiaPermiso(permiso));
            }

            return rol;
        }

        private static PermisoSimpleBE CrearCopiaPermiso(PermisoSimpleBE origen)
        {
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
        {
            if (origen == null)
                return null;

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

            foreach (var componente in origen.Permisos ?? Enumerable.Empty<PermisosComposite>())
            {
                if (componente is PermisoSimpleBE permiso)
                    rol.Permisos.Add(CrearCopiaPermiso(permiso));
                else if (componente is RolBE rolHijo)
                    rol.Permisos.Add(CrearCopiaRol(rolHijo));
            }

            return rol;
        }
    }
}
