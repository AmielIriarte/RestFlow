using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CTRL_UI;
using BE;

namespace UI
{
    public class FormMenuPrincipal : Form
    {
        private readonly CtrlMenuPrincipal _controlador;
        private readonly UsuarioBE _usuarioLogueado;
        private readonly MenuStrip _menuStrip = new MenuStrip();
        private readonly ToolStripMenuItem menuReservas = new ToolStripMenuItem("Reservas");
        private readonly ToolStripMenuItem menuFacturacion = new ToolStripMenuItem("Facturación");
        private readonly ToolStripMenuItem menuCocina = new ToolStripMenuItem("Cocina");
        private readonly ToolStripMenuItem menuReportes = new ToolStripMenuItem("Reportes");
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
                menuFacturacion,
                menuCocina,
                menuReportes,
                menuPermisos,
                menuBackups,
                menuSalir
            });

            menuReservas.Click += (_, _) => MostrarModulo("Reservas");
            menuFacturacion.Click += (_, _) => MostrarModulo("Facturación");
            menuCocina.Click += (_, _) => MostrarModulo("Cocina");
            menuReportes.Click += (_, _) => MostrarModulo("Reportes");
            menuPermisos.Click += (_, _) => AbrirFormPermisos();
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
            Utils.MsgInfo("Módulo", _controlador.ObtenerMensajeModulo(modulo));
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
                Utils.MsgError("Acceso Denegado", "Solo administradores pueden acceder a la gestión de backups.");
                return;
            }

            new FormBackup().ShowDialog(this);
        }

        private void ConfigurarMenuSegunPermisos()
        {
            var config = _controlador.ObtenerConfiguracion();

            menuReservas.Visible = config.MostrarReservas;
            menuFacturacion.Visible = config.MostrarFacturacion;
            menuCocina.Visible = config.MostrarCocina;
            menuReportes.Visible = config.MostrarReportes;
            menuPermisos.Visible = config.MostrarPermisos;

            // Solo mostrar Backups si es administrador
            menuBackups.Visible = _usuarioLogueado.TienePermiso("GestionarPermisos");
        }
    }
}
