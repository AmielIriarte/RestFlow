using System;
using System.Collections.Generic;
using System.Linq;

namespace BE
{
    /// <summary>
    /// Clase que contiene las definiciones de los permisos base y los roles actor del sistema.
    /// Los nombres de permisos se consideran inmutables desde la inicializacion.
    /// Se usan en común con la capa de negocio BLL y CTRL_UI
    /// </summary>
    public static class PermisosSistemaBE
    {   // Nombres de los permisos base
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

        // Nombres de los roles base
        public const string RolAdministrador = "Administrador";
        public const string RolCajero = "Cajero";
        public const string RolCocinero = "Cocinero";
        public const string RolGerente = "Gerente";
        public const string RolMozo = "Mozo";
        public const string RolRecepcionista = "Recepcionista";
        public const string RolRepositor = "Repositor";

        // Definición de los permisos base del sistema
        public static readonly IReadOnlyList<PermisoSimpleBE> PermisosBase = new List<PermisoSimpleBE>
        {
            CrearPermiso(1, AbmUsuarios, "Usuarios", AbmUsuarios, 10, 10),
            CrearPermiso(2, GestionRolesPermisos, "Usuarios", GestionRolesPermisos, 10, 20),
            CrearPermiso(3, AbmClientes, "Reservacion", AbmClientes, 20, 10),
            CrearPermiso(4, Reservas, "Reservacion", Reservas, 20, 20),
            CrearPermiso(5, Mesas, "Servicio", Mesas, 30, 10),
            CrearPermiso(6, Pedidos, "Servicio", Pedidos, 30, 20),
            CrearPermiso(7, Facturacion, "Facturacion", Facturacion, 40, 10),
            CrearPermiso(8, Pagos, "Facturacion", Pagos, 40, 20),
            CrearPermiso(9, Cocina, "Operacion", Cocina, 50, 10),
            CrearPermiso(10, Menu, "Operacion", Menu, 50, 20),
            CrearPermiso(11, Recetas, "Operacion", Recetas, 50, 30),
            CrearPermiso(12, Insumos, "Operacion", Insumos, 50, 40),
            CrearPermiso(13, AbmProveedores, "Suministro", AbmProveedores, 60, 10),
            CrearPermiso(14, Reposicion, "Suministro", Reposicion, 60, 20),
            CrearPermiso(15, Stock, "Suministro", Stock, 60, 30),
            CrearPermiso(16, Dashboard, "Reporte", Dashboard, 70, 10),
            CrearPermiso(17, Detalle, "Reporte", Detalle, 70, 20),
            CrearPermiso(18, Bitacora, "Sistema", Bitacora, 80, 10),
            CrearPermiso(19, BackupRestore, "Sistema", BackupRestore, 80, 20)
        };

        // Definición de los roles actor del sistema con sus permisos base
        public static readonly IReadOnlyList<RolBE> RolesActorBase = new List<RolBE>
        {
            CrearRolBase(1, RolRecepcionista, 10, AbmClientes, Reservas),
            CrearRolBase(2, RolMozo, 20, Mesas, Pedidos),
            CrearRolBase(3, RolCocinero, 30, Cocina, Insumos),
            CrearRolBase(4, RolAdministrador, 40, PermisosBase.Select(p => p.Nombre).ToArray()),
            CrearRolBase(5, RolCajero, 50, Facturacion, Pagos),
            CrearRolBase(6, RolGerente, 60, AbmUsuarios, Dashboard, Detalle, Bitacora),
            CrearRolBase(7, RolRepositor, 70, AbmProveedores, Reposicion, Stock)
        };

        /// <summary>
        /// Crea un objeto PermisoSimpleBE con los parámetros dados
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="seccion"></param>
        /// <param name="vista"></param>
        /// <param name="ordenSeccion"></param>
        /// <param name="ordenVista"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Crea un objeto RolBE con los parámetros dados y agrega los permisos base
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="ordenSistema"></param>
        /// <param name="permisos"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Crea una copia de un objeto PermisoSimpleBE pasado por parámetro
        /// </summary>
        /// <param name="origen"></param>
        /// <returns></returns>
        private static PermisoSimpleBE CrearCopiaPermiso(PermisoSimpleBE origen)
        {
            if (origen == null) return null;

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

        /// <summary>
        /// Crea una copia de un objeto RolBE pasado por parámetro, incluyendo sus permisos y roles hijos
        /// </summary>
        /// <param name="origen"></param>
        /// <returns></returns>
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

            // Agrego los permisos y roles hijos del origen a la copia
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
