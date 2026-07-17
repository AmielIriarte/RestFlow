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
            var puedeVerReservas = TieneAlguno(
                PermisosSistema.ReservarMesa,
                PermisosSistema.VerReservas,
                PermisosSistema.RegistrarReserva,
                PermisosSistema.ModificarReserva,
                PermisosSistema.CancelarReserva,
                PermisosSistema.ConfirmarReserva);
            var puedeVerClientes = TieneAlguno(
                PermisosSistema.GestionarClientes,
                PermisosSistema.VerClientes,
                PermisosSistema.RegistrarCliente,
                PermisosSistema.ModificarCliente,
                PermisosSistema.EliminarCliente);
            var puedeVerMesas = TieneAlguno(
                PermisosSistema.VerMesas,
                PermisosSistema.RegistrarMesa,
                PermisosSistema.ModificarMesa);
            var puedeGestionarStock = TienePermiso(PermisosSistema.GestionarStock);
            var puedeGestionarInsumos = TienePermiso(PermisosSistema.GestionarInsumos);
            var puedeGestionarRecetas = TienePermiso(PermisosSistema.GestionarRecetas);
            var puedeGestionarMenu = TienePermiso(PermisosSistema.GestionarMenu);
            var puedeGestionarPermisos = TienePermiso(PermisosSistema.GestionarPermisos);
            var puedeGestionarUsuarios = TienePermiso(PermisosSistema.GestionarUsuarios)
                || TieneRol("Administrador")
                || TieneRol("Gerente");
            var puedeGestionarPagos = TienePermiso(PermisosSistema.GestionarPagos);
            var puedeGestionarReposicion = TienePermiso(PermisosSistema.GestionarReposicion);
            var puedeVerDashboard = TienePermiso(PermisosSistema.GenerarDashboard);
            var puedeVerDetalleReportes = TienePermiso(PermisosSistema.GenerarReporteFinanciero);
            var puedeVerProveedores = TieneAlguno(
                PermisosSistema.GestionarProveedores,
                PermisosSistema.VerProveedores,
                PermisosSistema.RegistrarProveedor,
                PermisosSistema.ModificarProveedor,
                PermisosSistema.EliminarProveedor);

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
                MostrarReservas = puedeVerReservas,
                MostrarClientes = puedeVerClientes,
                MostrarUsuarios = puedeGestionarUsuarios,
                MostrarFacturacion = TienePermiso(PermisosSistema.GenerarFactura),
                MostrarPagos = puedeGestionarPagos,
                MostrarMesas = puedeVerMesas,
                MostrarPedidos = TienePermiso(PermisosSistema.TomarPedido),
                MostrarMenu = puedeGestionarMenu,
                MostrarCocina = TienePermiso(PermisosSistema.PrepararPedido),
                MostrarStock = puedeGestionarStock,
                MostrarInsumos = puedeGestionarInsumos,
                MostrarRecetas = puedeGestionarRecetas,
                MostrarProveedores = puedeVerProveedores,
                MostrarOrdenesCompra = puedeGestionarReposicion,
                MostrarDashboard = puedeVerDashboard,
                MostrarDetalleReportes = puedeVerDetalleReportes,
                MostrarReportes = puedeVerDashboard || puedeVerDetalleReportes,
                MostrarBitacora = TienePermiso(PermisosSistema.VerBitacora),
                MostrarAdministracion = puedeGestionarPermisos || puedeGestionarUsuarios,
                MostrarPermisos = puedeGestionarPermisos,
                MostrarBackups = puedeGestionarPermisos || TieneAlguno(PermisosSistema.RealizarBackup, PermisosSistema.RealizarRestore)
            };
        }

        /// <summary>
        /// Obtiene lista dinámica de menús según permisos del usuario.
        /// </summary>
        public List<MenuItem> ObtenerMenusDinamicos()
        {
            var menus = new List<MenuItem>();

            if (TieneAlguno(
                PermisosSistema.ReservarMesa,
                PermisosSistema.VerReservas,
                PermisosSistema.RegistrarReserva,
                PermisosSistema.ModificarReserva,
                PermisosSistema.CancelarReserva,
                PermisosSistema.ConfirmarReserva))
                menus.Add(new MenuItem { Nombre = "Reservas", Permiso = PermisosSistema.ReservarMesa });

            if (TieneAlguno(
                PermisosSistema.GestionarClientes,
                PermisosSistema.VerClientes,
                PermisosSistema.RegistrarCliente,
                PermisosSistema.ModificarCliente,
                PermisosSistema.EliminarCliente))
                menus.Add(new MenuItem { Nombre = "Clientes", Permiso = PermisosSistema.GestionarClientes });

            if (TienePermiso(PermisosSistema.TomarPedido))
                menus.Add(new MenuItem { Nombre = "Pedidos", Permiso = PermisosSistema.TomarPedido });

            if (TienePermiso(PermisosSistema.GestionarMenu))
                menus.Add(new MenuItem { Nombre = "Menu", Permiso = PermisosSistema.GestionarMenu });

            if (TienePermiso(PermisosSistema.GenerarFactura))
                menus.Add(new MenuItem { Nombre = "Facturacion", Permiso = PermisosSistema.GenerarFactura });

            if (TienePermiso(PermisosSistema.PrepararPedido))
                menus.Add(new MenuItem { Nombre = "Cocina", Permiso = PermisosSistema.PrepararPedido });

            if (TienePermiso(PermisosSistema.GestionarStock) || TienePermiso(PermisosSistema.GestionarInsumos))
                menus.Add(new MenuItem { Nombre = "Stock", Permiso = PermisosSistema.GestionarStock });

            if (TienePermiso(PermisosSistema.GestionarRecetas))
                menus.Add(new MenuItem { Nombre = "Recetas", Permiso = PermisosSistema.GestionarRecetas });

            if (TieneAlguno(
                PermisosSistema.GestionarProveedores,
                PermisosSistema.VerProveedores,
                PermisosSistema.RegistrarProveedor,
                PermisosSistema.ModificarProveedor,
                PermisosSistema.EliminarProveedor))
                menus.Add(new MenuItem { Nombre = "Proveedores", Permiso = PermisosSistema.GestionarProveedores });

            if (TienePermiso(PermisosSistema.GenerarDashboard))
                menus.Add(new MenuItem { Nombre = "Dashboard", Permiso = PermisosSistema.GenerarDashboard });

            if (TienePermiso(PermisosSistema.VerBitacora))
                menus.Add(new MenuItem { Nombre = "Bitacora", Permiso = PermisosSistema.VerBitacora });

            if (TienePermiso(PermisosSistema.RealizarBackup))
                menus.Add(new MenuItem { Nombre = "Backup", Permiso = PermisosSistema.RealizarBackup });

            if (TienePermiso(PermisosSistema.GestionarPermisos))
                menus.Add(new MenuItem { Nombre = "Permisos", Permiso = PermisosSistema.GestionarPermisos });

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
            return _usuarioLogueado.TienePermiso(permiso);
        }

        private bool TieneAlguno(params string[] permisos)
        {
            return permisos.Any(TienePermiso);
        }

        private bool TieneRol(string nombreRol)
        {
            return _usuarioLogueado.TieneRol(nombreRol);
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
