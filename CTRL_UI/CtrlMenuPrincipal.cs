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
            return new MenuPrincipalConfig
            {
                MensajeBienvenida = ConstruirMensajeBienvenida(),
                MostrarReservas = _usuarioLogueado.TienePermiso("ReservarMesa"),
                MostrarFacturacion = _usuarioLogueado.TienePermiso("GenerarFactura"),
                MostrarCocina = _usuarioLogueado.TienePermiso("PrepararPedido"),
                MostrarReportes = _usuarioLogueado.TienePermiso("GenerarReporteFinanciero"),
                MostrarPermisos = _usuarioLogueado.TienePermiso("GestionarPermisos")
            };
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

        private string ConstruirMensajeBienvenida()
        {
            var roles = _usuarioLogueado.Permisos
                .OfType<Rol>()
                .Select(r => r.Nombre)
                .Distinct()
                .ToList();

            var detalleRoles = roles.Count > 0
                ? $"Roles activos: {string.Join(", ", roles)}"
                : "Sin roles asignados";

            return $"Bienvenido {_usuarioLogueado.Nombre}{Environment.NewLine}{detalleRoles}";
        }
    }

    public class MenuPrincipalConfig
    {
        public string MensajeBienvenida { get; set; } = string.Empty;
        public bool MostrarReservas { get; set; }
        public bool MostrarFacturacion { get; set; }
        public bool MostrarCocina { get; set; }
        public bool MostrarReportes { get; set; }
        public bool MostrarPermisos { get; set; }
    }
}
