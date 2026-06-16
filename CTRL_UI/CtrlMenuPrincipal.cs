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
                MostrarReservas = _usuarioLogueado.TienePermiso("ReservarMesa"),
                MostrarClientes = _usuarioLogueado.TienePermiso("GestionarClientes"),
                MostrarFacturacion = _usuarioLogueado.TienePermiso("GenerarFactura"),
                MostrarPagos = _usuarioLogueado.TienePermiso("GenerarFactura"),
                MostrarMesas = _usuarioLogueado.TienePermiso("ReservarMesa"),
                MostrarPedidos = _usuarioLogueado.TienePermiso("TomarPedido"),
                MostrarCocina = _usuarioLogueado.TienePermiso("PrepararPedido"),
                MostrarStock = _usuarioLogueado.TienePermiso("GestionarStock"),
                MostrarInsumos = _usuarioLogueado.TienePermiso("GestionarStock"),
                MostrarProveedores = _usuarioLogueado.TienePermiso("GestionarProveedores"),
                MostrarOrdenesCompra = _usuarioLogueado.TienePermiso("GestionarProveedores"),
                MostrarReportes = _usuarioLogueado.TienePermiso("GenerarDashboard"),
                MostrarAdministracion = _usuarioLogueado.TienePermiso("GestionarPermisos"),
                MostrarPermisos = _usuarioLogueado.TienePermiso("GestionarPermisos"),
                MostrarBackups = _usuarioLogueado.TienePermiso("GestionarPermisos")
            };
        }

        /// <summary>
        /// Obtiene lista dinámica de menús según permisos del usuario.
        /// </summary>
        public List<MenuItem> ObtenerMenusDinamicos()
        {
            var menus = new List<MenuItem>();

            if (_usuarioLogueado.TienePermiso("ReservarMesa"))
                menus.Add(new MenuItem { Nombre = "Reservas", Permiso = "ReservarMesa" });

            if (_usuarioLogueado.TienePermiso("TomarPedido"))
                menus.Add(new MenuItem { Nombre = "Pedidos", Permiso = "TomarPedido" });

            if (_usuarioLogueado.TienePermiso("GenerarFactura"))
                menus.Add(new MenuItem { Nombre = "Facturación", Permiso = "GenerarFactura" });

            if (_usuarioLogueado.TienePermiso("PrepararPedido"))
                menus.Add(new MenuItem { Nombre = "Cocina", Permiso = "PrepararPedido" });

            if (_usuarioLogueado.TienePermiso("GestionarStock"))
                menus.Add(new MenuItem { Nombre = "Stock", Permiso = "GestionarStock" });

            if (_usuarioLogueado.TienePermiso("GestionarProveedores"))
                menus.Add(new MenuItem { Nombre = "Proveedores", Permiso = "GestionarProveedores" });

            if (_usuarioLogueado.TienePermiso("GenerarDashboard"))
                menus.Add(new MenuItem { Nombre = "Dashboard", Permiso = "GenerarDashboard" });

            if (_usuarioLogueado.TienePermiso("VerBitacora"))
                menus.Add(new MenuItem { Nombre = "Bitácora", Permiso = "VerBitacora" });

            if (_usuarioLogueado.TienePermiso("RealizarBackup"))
                menus.Add(new MenuItem { Nombre = "Backup", Permiso = "RealizarBackup" });

            if (_usuarioLogueado.TienePermiso("GestionarPermisos"))
                menus.Add(new MenuItem { Nombre = "Permisos", Permiso = "GestionarPermisos" });

            return menus.OrderBy(m => m.Nombre).ToList();
        }

        public string ObtenerMensajeModulo(string modulo) // TODO : Reemplazar por implementación real
        {
            return $"Acceso habilitado a {modulo}.";
        }

        /// <summary>
        /// Registra el logout del usuario en la bitácora.
        /// Se debe llamar antes de cerrar sesión.
        /// </summary>
        public void RegistrarLogout()
        {
            _bitacoraBLL.RegistrarLogout(_usuarioLogueado.Id, _usuarioLogueado.Nombre);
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
        public bool MostrarReservas { get; set; }
        public bool MostrarClientes { get; set; }
        public bool MostrarFacturacion { get; set; }
        public bool MostrarPagos { get; set; }
        public bool MostrarMesas { get; set; }
        public bool MostrarPedidos { get; set; }
        public bool MostrarCocina { get; set; }
        public bool MostrarStock { get; set; }
        public bool MostrarInsumos { get; set; }
        public bool MostrarProveedores { get; set; }
        public bool MostrarOrdenesCompra { get; set; }
        public bool MostrarReportes { get; set; }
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
