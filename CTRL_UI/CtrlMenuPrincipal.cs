using System;
using System.Linq;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlMenuPrincipal
    {
        private readonly UsuarioBE _usuarioLogueado;
        private readonly BitacoraBLL _bitacoraBLL;

        public CtrlMenuPrincipal(UsuarioBE usuarioLogueado)
        {
            _usuarioLogueado = usuarioLogueado ?? throw new ArgumentNullException(nameof(usuarioLogueado));
            _bitacoraBLL = new BitacoraBLL();
        }

        /// <summary>
        /// Maneja la configuración del menú principal según los permisos del usuario que esté logueado.
        /// </summary>
        /// <returns></returns>
        public MenuPrincipalConfig ObtenerConfiguracion()
        {   // Obtengo los roles del usuario para mostrarlos
            var roles = _usuarioLogueado.Permisos.OfType<RolBE>().Select(
                r => r.Nombre).Distinct().ToList();

            string detalleRoles;
            if (roles.Count > 0)
            {
                detalleRoles = $"Roles activos: {string.Join(", ", roles)}";
            } else
            {
                detalleRoles = "Sin roles asignados";
            }

            // Devuelvo la configuración
            return new MenuPrincipalConfig
            {
                TextoFijoBienvenida = "Bienvenido ",
                NombreUsuarioBienvenida = _usuarioLogueado.Nombre,
                DetalleRolesBienvenida = detalleRoles,
                MostrarReservas = TienePermiso(PermisosSistemaBE.Reservas),
                MostrarClientes = TienePermiso(PermisosSistemaBE.AbmClientes),
                MostrarUsuarios = TienePermiso(PermisosSistemaBE.AbmUsuarios),
                MostrarFacturacion = TienePermiso(PermisosSistemaBE.Facturacion),
                MostrarPagos = TienePermiso(PermisosSistemaBE.Pagos),
                MostrarMesas = TienePermiso(PermisosSistemaBE.Mesas),
                MostrarPedidos = TienePermiso(PermisosSistemaBE.Pedidos),
                MostrarMenu = TienePermiso(PermisosSistemaBE.Menu),
                MostrarCocina = TienePermiso(PermisosSistemaBE.Cocina),
                MostrarStock = TienePermiso(PermisosSistemaBE.Stock),
                MostrarInsumos = TienePermiso(PermisosSistemaBE.Insumos),
                MostrarRecetas = TienePermiso(PermisosSistemaBE.Recetas),
                MostrarProveedores = TienePermiso(PermisosSistemaBE.AbmProveedores),
                MostrarOrdenesCompra = TienePermiso(PermisosSistemaBE.Reposicion),
                MostrarDashboard = TienePermiso(PermisosSistemaBE.Dashboard),
                MostrarDetalleReportes = TienePermiso(PermisosSistemaBE.Detalle),
                MostrarReportes = TienePermiso(PermisosSistemaBE.Dashboard) || TienePermiso(PermisosSistemaBE.Detalle),
                MostrarBitacora = TienePermiso(PermisosSistemaBE.Bitacora),
                MostrarPermisos = TienePermiso(PermisosSistemaBE.GestionRolesPermisos),
                MostrarBackups = TienePermiso(PermisosSistemaBE.BackupRestore)
            };
        }


        /// <summary>
        /// Registra el logout del usuario en la bitácora.
        /// </summary>
        public void RegistrarLogout()
        {
            _bitacoraBLL.RegistrarLogout(_usuarioLogueado.Id, _usuarioLogueado.Nombre);
        }

        private bool TienePermiso(string permiso)
        {
            return UsuarioBLL.TienePermiso(_usuarioLogueado, permiso);
        }
    }

    /// <summary>
    /// Clase con la configuración del menú principal según los permisos del usuario
    /// </summary>
    public class MenuPrincipalConfig
    {
        public string TextoFijoBienvenida { get; set; } = string.Empty;
        public string NombreUsuarioBienvenida { get; set; } = string.Empty;
        public string DetalleRolesBienvenida { get; set; } = string.Empty;
        public bool MostrarUsuarios { get; set; }
        public bool MostrarReservas { get; set; }
        public bool MostrarClientes { get; set; }
        public bool MostrarFacturacion { get; set; }
        public bool MostrarPagos { get; set; }
        public bool MostrarMesas { get; set; }
        public bool MostrarPedidos { get; set; }
        public bool MostrarMenu { get; set; }
        public bool MostrarCocina { get; set; }
        public bool MostrarStock { get; set; }
        public bool MostrarInsumos { get; set; }
        public bool MostrarRecetas { get; set; }
        public bool MostrarProveedores { get; set; }
        public bool MostrarOrdenesCompra { get; set; }
        public bool MostrarDashboard { get; set; }
        public bool MostrarDetalleReportes { get; set; }
        public bool MostrarReportes { get; set; }
        public bool MostrarBitacora { get; set; }
        public bool MostrarPermisos { get; set; }
        public bool MostrarBackups { get; set; }
    }
}
