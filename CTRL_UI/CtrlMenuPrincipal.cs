using System;
using System.Collections.Generic;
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

        public MenuPrincipalConfig ObtenerConfiguracion()
        {
            var puedeGestionarPermisos = TienePermiso(PermisosSistemaBE.GestionRolesPermisos);
            var puedeGestionarUsuarios = TienePermiso(PermisosSistemaBE.AbmUsuarios);

            var roles = _usuarioLogueado.Permisos
            .OfType<RolBE>()
            .Select(r => r.Nombre)
            .Distinct()
            .ToList();

            var detalleRoles = roles.Count > 0
                ? $"Roles activos: {string.Join(", ", roles)}"
                : "Sin roles asignados";

            return new MenuPrincipalConfig
            {
                //MensajeBienvenida = ConstruirMensajeBienvenida(),
                TextoFijoBienvenida = "Bienvenido ",
                NombreUsuarioBienvenida = _usuarioLogueado.Nombre,
                DetalleRolesBienvenida = detalleRoles,
                MostrarReservas = TienePermiso(PermisosSistemaBE.Reservas),
                MostrarClientes = TienePermiso(PermisosSistemaBE.AbmClientes),
                MostrarUsuarios = puedeGestionarUsuarios,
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
                MostrarAdministracion = puedeGestionarPermisos || puedeGestionarUsuarios,
                MostrarPermisos = puedeGestionarPermisos,
                MostrarBackups = TienePermiso(PermisosSistemaBE.Backups)
            };
        }

        /// <summary>
        /// Obtiene lista dinámica de menús según permisos del usuario.
        /// </summary>
        public List<MenuItem> ObtenerMenusDinamicos()
        {
            var menus = PermisosSistemaBE.ObtenerNombresPermisosBase()
                .Where(TienePermiso)
                .Select(permiso => new MenuItem { Nombre = permiso, Permiso = permiso })
                .ToList();

            return menus.OrderBy(m => m.Nombre).ToList();
        }

        /// <summary>
        /// Registra el logout del usuario en la bitácora.
        /// Se debe llamar antes de cerrar sesión.
        /// </summary>
        public void RegistrarLogout()
        {
            _bitacoraBLL.RegistrarLogout(_usuarioLogueado.Id, _usuarioLogueado.Nombre);
        }

        private bool TienePermiso(string permiso)
        {
            return UsuarioBLL.TienePermiso(_usuarioLogueado, permiso);
        }

        //private string ConstruirMensajeBienvenida()
        //{
        //    var roles = _usuarioLogueado.Permisos
        //        .OfType<Rol>()
        //        .Select(r => r.Nombre)
        //        .Distinct()
        //        .ToList();

        //    var detalleRoles = roles.Count > 0
        //        ? $"Roles activos: {string.Join(", ", roles)}"
        //        : "Sin roles asignados";

        //    return $"Bienvenido {_usuarioLogueado.Nombre}{Environment.NewLine}{detalleRoles}";
        //}
    }

    public class MenuPrincipalConfig
    {
        //public string MensajeBienvenida { get; set; } = string.Empty;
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
        public bool MostrarAdministracion { get; set; }
        public bool MostrarPermisos { get; set; }
        public bool MostrarBackups { get; set; }
    }

    public class MenuItem
    {
        public string Nombre { get; set; }
        public string Permiso { get; set; }
    }
}
