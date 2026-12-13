using BE;
using BLL;
using System.Collections.Generic;
using System.Linq;

namespace CTRL_UI
{
    public class CtrlMenuPrincipal
    {
        private readonly UsuarioBE _usuarioLogueado;
        private readonly BitacoraBLL _bitacoraBLL;

        public CtrlMenuPrincipal()
        {
            _usuarioLogueado = CtrlSesionUsuario.UsuarioActual;
            _bitacoraBLL = new BitacoraBLL();
        }

        /// <summary>
        /// Maneja la configuración del menú principal según los permisos del usuario que esté logueado.
        /// </summary>
        /// <returns></returns>
        public MenuPrincipalConfig ObtenerConfiguracion()
        {
            // Obtengo los roles del usuario y los paso en una lista de string para mostrarlos
            List<PermisoComposite> componentesUsuario = _usuarioLogueado.ObtenerPermisos();

            List<string> rolesUsuario = componentesUsuario.Select(c => c.Nombre).ToList();

            string detalleRoles;
            if (rolesUsuario.Count > 0)
            {
                if (rolesUsuario.Count > 10)
                {
                    rolesUsuario = rolesUsuario.Take(10).ToList();
                    rolesUsuario.Add("...");
                }
                detalleRoles = $"Roles/Permisos activos: {string.Join(", ", rolesUsuario)}";
            } else
            {
                detalleRoles = "Sin roles/permisos asignados";
            }

            // Devuelvo la configuración
            return new MenuPrincipalConfig
            {
                TextoFijoBienvenida = "Bienvenido ",
                NombreUsuarioBienvenida = $"' {_usuarioLogueado.Nombre} '",
                DetalleRolesBienvenida = detalleRoles,
                MostrarReservas = TienePermiso(PermisosBaseBE.Reservas),
                MostrarClientes = TienePermiso(PermisosBaseBE.AbmClientes),
                MostrarUsuarios = TienePermiso(PermisosBaseBE.AbmUsuarios),
                MostrarFacturacion = TienePermiso(PermisosBaseBE.Facturacion),
                MostrarPagos = TienePermiso(PermisosBaseBE.Pagos),
                MostrarMesas = TienePermiso(PermisosBaseBE.Mesas),
                MostrarPedidos = TienePermiso(PermisosBaseBE.Pedidos),
                MostrarMenu = TienePermiso(PermisosBaseBE.Menu),
                MostrarCocina = TienePermiso(PermisosBaseBE.Cocina),
                MostrarStock = TienePermiso(PermisosBaseBE.Stock),
                MostrarInsumos = TienePermiso(PermisosBaseBE.Insumos),
                MostrarRecetas = TienePermiso(PermisosBaseBE.Recetas),
                MostrarProveedores = TienePermiso(PermisosBaseBE.AbmProveedores),
                MostrarOrdenesCompra = TienePermiso(PermisosBaseBE.Reposicion),
                MostrarReportes = TienePermiso(PermisosBaseBE.Dashboard),
                MostrarBitacora = TienePermiso(PermisosBaseBE.Bitacora),
                MostrarPermisos = TienePermiso(PermisosBaseBE.GestionRolesPermisos),
                MostrarBackups = TienePermiso(PermisosBaseBE.BackupRestore)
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
        public bool MostrarReportes { get; set; }
        public bool MostrarBitacora { get; set; }
        public bool MostrarPermisos { get; set; }
        public bool MostrarBackups { get; set; }
    }
}