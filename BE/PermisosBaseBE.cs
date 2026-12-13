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
    public static class PermisosBaseBE
    {   // Nombres de los permisos base
        public const string AbmUsuarios = "ABM Usuarios";
        public const string GestionRolesPermisos = "Gestion Permisos";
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
        private static readonly IReadOnlyList<PermisoComposite> _permisosBase = new List<PermisoSimpleBE>
        {
            CrearPermiso(1, AbmUsuarios),
            CrearPermiso(2, GestionRolesPermisos),
            CrearPermiso(3, AbmClientes),
            CrearPermiso(4, Reservas),
            CrearPermiso(5, Mesas),
            CrearPermiso(6, Pedidos),
            CrearPermiso(7, Facturacion),
            CrearPermiso(8, Pagos),
            CrearPermiso(9, Cocina),
            CrearPermiso(10, Menu),
            CrearPermiso(11, Recetas),
            CrearPermiso(12, Insumos),
            CrearPermiso(13, AbmProveedores),
            CrearPermiso(14, Reposicion),
            CrearPermiso(15, Stock),
            CrearPermiso(16, Dashboard),
            CrearPermiso(17, Bitacora),
            CrearPermiso(18, BackupRestore)
        };

        // Definición de los roles actor del sistema con sus permisos base
        private static readonly IReadOnlyList<PermisoComposite> _rolesActorBase = new List<RolBE>
        {
            CrearRolBase(1, RolRecepcionista, AbmClientes, Reservas),
            CrearRolBase(2, RolMozo, Mesas, Pedidos),
            CrearRolBase(3, RolCocinero, Cocina, Menu, Insumos, Recetas),
            CrearRolBase(4, RolAdministrador, _permisosBase.Select(p => p.Nombre).ToArray()),
            CrearRolBase(5, RolCajero, Facturacion, Pagos),
            CrearRolBase(6, RolGerente, AbmUsuarios, Dashboard, Bitacora),
            CrearRolBase(7, RolRepositor, AbmProveedores, Reposicion, Stock)
        };

        public static List<PermisoComposite> ObtenerPermisosBase()
        {
            return _permisosBase.ToList();
        }
        public static List<PermisoComposite> ObtenerRolesBase()
        {
            return _rolesActorBase.ToList();
        }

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
        private static PermisoSimpleBE CrearPermiso(int id, string nombre)
        {
            return new PermisoSimpleBE(nombre){ Id = id, Activo = true };
        }

        /// <summary>
        /// Crea un objeto RolBE con los parámetros dados y agrega los permisos base
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nombre"></param>
        /// <param name="permisos"></param>
        /// <returns></returns>
        private static RolBE CrearRolBase(int id, string nombre, params string[] permisos)
        {
            PermisoComposite rol = new RolBE(nombre) { Id = id, Activo = true };

            // Itero sobre los nombres de los permisos que debe tener el rol
            foreach (string permisoNombre in permisos ?? Array.Empty<string>())
            {   // Busco el permiso base por nombre y lo agrego al rol
                foreach (PermisoComposite permiso in _permisosBase)
                {
                    if (string.Equals(permiso.Nombre, permisoNombre, StringComparison.Ordinal))
                    {
                        rol.AgregarComponente(permiso);
                        break;
                    }
                }
            }

            return rol as RolBE;
        }
    }
}
