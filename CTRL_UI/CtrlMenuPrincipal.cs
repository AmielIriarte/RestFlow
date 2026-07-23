using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using BLL;
using Services;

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
            var puedeGestionarPermisos = TienePermiso(PermisosSistema.GestionRolesPermisos);
            var puedeGestionarUsuarios = TienePermiso(PermisosSistema.AbmUsuarios);

            var roles = _usuarioLogueado.Permisos
            .OfType<Rol>()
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
                MostrarReservas = TienePermiso(PermisosSistema.Reservas),
                MostrarClientes = TienePermiso(PermisosSistema.AbmClientes),
                MostrarUsuarios = puedeGestionarUsuarios,
                MostrarFacturacion = TienePermiso(PermisosSistema.Facturacion),
                MostrarPagos = TienePermiso(PermisosSistema.Pagos),
                MostrarMesas = TienePermiso(PermisosSistema.Mesas),
                MostrarPedidos = TienePermiso(PermisosSistema.Pedidos),
                MostrarMenu = TienePermiso(PermisosSistema.Menu),
                MostrarCocina = TienePermiso(PermisosSistema.Cocina),
                MostrarStock = TienePermiso(PermisosSistema.Stock),
                MostrarInsumos = TienePermiso(PermisosSistema.Insumos),
                MostrarRecetas = TienePermiso(PermisosSistema.Recetas),
                MostrarProveedores = TienePermiso(PermisosSistema.AbmProveedores),
                MostrarOrdenesCompra = TienePermiso(PermisosSistema.Reposicion),
                MostrarDashboard = TienePermiso(PermisosSistema.Dashboard),
                MostrarDetalleReportes = TienePermiso(PermisosSistema.Detalle),
                MostrarReportes = TienePermiso(PermisosSistema.Dashboard) || TienePermiso(PermisosSistema.Detalle),
                MostrarBitacora = TienePermiso(PermisosSistema.Bitacora),
                MostrarAdministracion = puedeGestionarPermisos || puedeGestionarUsuarios,
                MostrarPermisos = puedeGestionarPermisos,
                MostrarBackups = TienePermiso(PermisosSistema.Backups)
            };
        }

        /// <summary>
        /// Obtiene lista dinámica de menús según permisos del usuario.
        /// </summary>
        public List<MenuItem> ObtenerMenusDinamicos()
        {
            var menus = PermisosSistema.ObtenerNombresPermisosBase()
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
