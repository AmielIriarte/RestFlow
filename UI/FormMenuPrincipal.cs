using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CTRL_UI;
using BE;

namespace UI
{
    public class FormMenuPrincipal : FormUtils
    {
        private readonly CtrlMenuPrincipal _controlador;
        private readonly UsuarioBE _usuarioLogueado;
        private readonly MenuStrip _menuStrip = new MenuStrip();
        private readonly ToolStripMenuItem menuReservas = new ToolStripMenuItem("Reservas");
        private readonly ToolStripMenuItem menuClientes = new ToolStripMenuItem("Clientes");
        private readonly ToolStripMenuItem menuFacturacion = new ToolStripMenuItem("Facturación");
        private readonly ToolStripMenuItem menuPagos = new ToolStripMenuItem("Pagos");
        private readonly ToolStripMenuItem menuMesas = new ToolStripMenuItem("Mesas");
        private readonly ToolStripMenuItem menuPedidos = new ToolStripMenuItem("Pedidos");
        private readonly ToolStripMenuItem menuCocina = new ToolStripMenuItem("Cocina");
        private readonly ToolStripMenuItem menuStock = new ToolStripMenuItem("Stock");
        private readonly ToolStripMenuItem menuInsumos = new ToolStripMenuItem("Insumos");
        private readonly ToolStripMenuItem menuProveedores = new ToolStripMenuItem("Proveedores");
        private readonly ToolStripMenuItem menuOrdenesCompra = new ToolStripMenuItem("Órdenes de Compra");
        private readonly ToolStripMenuItem menuReportes = new ToolStripMenuItem("Reportes");
        private readonly ToolStripMenuItem menuAdministracion = new ToolStripMenuItem("Administración");
        private readonly ToolStripMenuItem menuPermisos = new ToolStripMenuItem("Permisos");
        private readonly ToolStripMenuItem menuBackups = new ToolStripMenuItem("Backups");
        private readonly ToolStripMenuItem menuSalir = new ToolStripMenuItem("Salir");
        private readonly Label lblBienvenida = new Label();

        public FormMenuPrincipal(UsuarioBE usuario)
        {
            _usuarioLogueado = usuario;
            _controlador = new CtrlMenuPrincipal(usuario);

            InicializarVista();
            ConfigurarMenuSegunPermisos();
        }

        private void InicializarVista()
        {
            SuspendLayout();

            MainMenuStrip = _menuStrip;
            _menuStrip.Items.AddRange(new ToolStripItem[]
            {
                menuReservas,
                menuClientes,
                menuFacturacion,
                menuPagos,
                menuMesas,
                menuPedidos,
                menuCocina,
                menuStock,
                menuInsumos,
                menuProveedores,
                menuOrdenesCompra,
                menuReportes,
                menuAdministracion,
                menuPermisos,
                menuBackups,
                menuSalir
            });

            menuReservas.Click += (_, _) => new FormReservas(_usuarioLogueado).ShowDialog(this);
            menuClientes.Click += (_, _) => new FormClientes(_usuarioLogueado).ShowDialog(this);
            menuFacturacion.Click += (_, _) => new FormFacturacion(_usuarioLogueado).ShowDialog(this);
            menuPagos.Click += (_, _) => new FormPagos(_usuarioLogueado).ShowDialog(this);
            menuMesas.Click += (_, _) => new FormMesas(_usuarioLogueado).ShowDialog(this);
            menuPedidos.Click += (_, _) => new FormPedidos(_usuarioLogueado).ShowDialog(this);
            menuCocina.Click += (_, _) => new FormCocina(_usuarioLogueado).ShowDialog(this);
            menuStock.Click += (_, _) => new FormStock(_usuarioLogueado).ShowDialog(this);
            menuInsumos.Click += (_, _) => new FormInsumos(_usuarioLogueado).ShowDialog(this);
            menuProveedores.Click += (_, _) => new FormProveedores(_usuarioLogueado).ShowDialog(this);
            menuOrdenesCompra.Click += (_, _) => new FormOrdenesCompra(_usuarioLogueado).ShowDialog(this);
            menuReportes.Click += (_, _) => new FormReportes(_usuarioLogueado).ShowDialog(this);
            menuAdministracion.Click += (_, _) => new FormAdministracion(_usuarioLogueado).ShowDialog(this);
            menuPermisos.Click += (_, _) => new FormPermisos(_usuarioLogueado).ShowDialog(this);
            menuBackups.Click += (_, _) => AbrirFormBackups();
            menuSalir.Click += (_, _) => Close();

            lblBienvenida.Dock = DockStyle.Fill;
            lblBienvenida.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblBienvenida.TextAlign = ContentAlignment.MiddleCenter;
            lblBienvenida.Text = _controlador.ObtenerConfiguracion().MensajeBienvenida;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 520);
            Controls.Add(lblBienvenida);
            Controls.Add(_menuStrip);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RestFlow - Menú Principal";

            ResumeLayout(false);
            PerformLayout();
        }

        private void MostrarModulo(string modulo)
        {
            MsgInfo("Módulo", _controlador.ObtenerMensajeModulo(modulo));
        }

        private void AbrirFormPermisos()
        {
            new FormPermisos(_usuarioLogueado).ShowDialog(this);
        }

        private void AbrirFormBackups()
        {
            // Verificar que solo el administrador puede acceder
            if (!_usuarioLogueado.TienePermiso("GestionarPermisos"))
            {
                MsgError("Acceso Denegado", "Solo administradores pueden acceder a la gestión de backups.");
                return;
            }

            new FormBackup().ShowDialog(this);
        }

        private void ConfigurarMenuSegunPermisos()
        {
            var config = _controlador.ObtenerConfiguracion();

            menuReservas.Visible = TieneAlguno("ConsultarDisponibilidad", "RegistrarReserva", "ModificarReserva", "CancelarReserva", "ConfirmarReserva", "RegistrarCliente", "ModificarCliente", "ConsultarHistorialCliente");
            menuClientes.Visible = TieneAlguno("RegistrarCliente", "ModificarCliente", "ConsultarHistorialCliente");
            menuFacturacion.Visible = TieneAlguno("GenerarFactura", "AplicarDescuentos", "EmitirFactura");
            menuPagos.Visible = TieneAlguno("RegistrarPago", "ValidarTransaccion", "EmitirRecibo");
            menuMesas.Visible = TieneAlguno("OcuparMesa", "LiberarMesa", "ConsultarEstadoMesas");
            menuPedidos.Visible = TieneAlguno("RegistrarPedido", "EntregarPedido", "ConsultarPedidosOperativo");
            menuCocina.Visible = TieneAlguno("ConsultarPedidosCocinero", "PreparerPedido", "FinalizarPedido");
            menuStock.Visible = TieneAlguno("DescontarInsumos", "ConsultarStock", "GestionarAlertas");
            menuInsumos.Visible = TieneAlguno("RegistrarInsumo", "IngresarInsumo", "ActualizarInsumo");
            menuProveedores.Visible = TieneAlguno("RegistrarProveedor", "ConsultarProveedores", "ModificarProveedor");
            menuOrdenesCompra.Visible = TieneAlguno("GenerarOrdenCompra", "EnviarOrdenProveedor", "RecibirMercaderia");
            menuReportes.Visible = TieneAlguno("GenerarReporteVentas", "GenerarReporteStock", "GenerarReporteFinanciero", "GenerarReportePedidos");
            menuAdministracion.Visible = TieneAlguno("GestionarRoles", "GestionarUsuarios", "VerRegistrosAuditoria", "ConfigurarSistema");
            menuPermisos.Visible = _usuarioLogueado.TienePermiso("GestionarPermisos");
            menuBackups.Visible = _usuarioLogueado.TienePermiso("GestionarPermisos");
        }

        private bool TieneAlguno(params string[] permisos)
        {
            return permisos.Any(p => _usuarioLogueado.TienePermiso(p));
        }
    }
}
