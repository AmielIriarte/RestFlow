using System;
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

            InitializeComponent();
            ConfigurarMenuSegunPermisos();
            lblBienvenida.Text = _controlador.ObtenerConfiguracion().MensajeBienvenida;
        }

        private void InitializeComponent()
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

            menuReservas.Click += MenuReservas_Click;
            menuClientes.Click += MenuClientes_Click;
            menuFacturacion.Click += MenuFacturacion_Click;
            menuPagos.Click += MenuPagos_Click;
            menuMesas.Click += MenuMesas_Click;
            menuPedidos.Click += MenuPedidos_Click;
            menuCocina.Click += MenuCocina_Click;
            menuStock.Click += MenuStock_Click;
            menuInsumos.Click += MenuInsumos_Click;
            menuProveedores.Click += MenuProveedores_Click;
            menuOrdenesCompra.Click += MenuOrdenesCompra_Click;
            menuReportes.Click += MenuReportes_Click;
            menuAdministracion.Click += MenuAdministracion_Click;
            menuPermisos.Click += MenuPermisos_Click;
            menuBackups.Click += MenuBackups_Click;
            menuSalir.Click += MenuSalir_Click;

            lblBienvenida.Dock = DockStyle.Fill;
            lblBienvenida.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblBienvenida.TextAlign = ContentAlignment.MiddleCenter;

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

        private void MenuReservas_Click(object sender, EventArgs e) => new FormReservas(_usuarioLogueado).ShowDialog(this);
        private void MenuClientes_Click(object sender, EventArgs e) => new FormClientes(_usuarioLogueado).ShowDialog(this);
        private void MenuFacturacion_Click(object sender, EventArgs e) => new FormFacturacion(_usuarioLogueado).ShowDialog(this);
        private void MenuPagos_Click(object sender, EventArgs e) => new FormPagos(_usuarioLogueado).ShowDialog(this);
        private void MenuMesas_Click(object sender, EventArgs e) => new FormMesas(_usuarioLogueado).ShowDialog(this);
        private void MenuPedidos_Click(object sender, EventArgs e) => new FormPedidos(_usuarioLogueado).ShowDialog(this);
        private void MenuCocina_Click(object sender, EventArgs e) => new FormCocina(_usuarioLogueado).ShowDialog(this);
        private void MenuStock_Click(object sender, EventArgs e) => new FormStock(_usuarioLogueado).ShowDialog(this);
        private void MenuInsumos_Click(object sender, EventArgs e) => new FormInsumos(_usuarioLogueado).ShowDialog(this);
        private void MenuProveedores_Click(object sender, EventArgs e) => new FormProveedores(_usuarioLogueado).ShowDialog(this);
        private void MenuOrdenesCompra_Click(object sender, EventArgs e) => new FormOrdenesCompra(_usuarioLogueado).ShowDialog(this);
        private void MenuReportes_Click(object sender, EventArgs e) => new FormReportes(_usuarioLogueado).ShowDialog(this);
        private void MenuAdministracion_Click(object sender, EventArgs e) => new FormAdministracion(_usuarioLogueado).ShowDialog(this);
        private void MenuPermisos_Click(object sender, EventArgs e) => new FormPermisos(_usuarioLogueado).ShowDialog(this);
        private void MenuBackups_Click(object sender, EventArgs e) => AbrirFormBackups();
        private void MenuSalir_Click(object sender, EventArgs e) => Close();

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

            menuReservas.Visible = config.MostrarReservas;
            menuClientes.Visible = config.MostrarClientes;
            menuFacturacion.Visible = config.MostrarFacturacion;
            menuPagos.Visible = config.MostrarPagos;
            menuMesas.Visible = config.MostrarMesas;
            menuPedidos.Visible = config.MostrarPedidos;
            menuCocina.Visible = config.MostrarCocina;
            menuStock.Visible = config.MostrarStock;
            menuInsumos.Visible = config.MostrarInsumos;
            menuProveedores.Visible = config.MostrarProveedores;
            menuOrdenesCompra.Visible = config.MostrarOrdenesCompra;
            menuReportes.Visible = config.MostrarReportes;
            menuAdministracion.Visible = config.MostrarAdministracion;
            menuPermisos.Visible = config.MostrarPermisos;
            menuBackups.Visible = config.MostrarBackups;
        }

        private bool TieneAlguno(params string[] permisos)
        {
            return permisos.Any(p => _usuarioLogueado.TienePermiso(p));
        }
    }
}
