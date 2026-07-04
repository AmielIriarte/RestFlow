using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BE;
using CTRL_UI;
using MaterialSkin.Controls;

namespace UI
{
    public class FormMenuPrincipal : MaterialForm
    {
        private readonly CtrlMenuPrincipal _controlador;
        private readonly MenuPrincipalConfig _config;
        private readonly UsuarioBE _usuarioLogueado;

        private readonly MaterialTabControl _tabControl = new MaterialTabControl();
        private readonly FlowLayoutPanel panelMenuLateral = new FlowLayoutPanel();
        private readonly Panel panelContenido = new Panel();
        private readonly Panel panelPantallaBlanca = new Panel();
        private readonly Dictionary<TabPage, Button> _botonesMenu = new Dictionary<TabPage, Button>();

        private Control _vistaActual;
        private TabPage _tabSeleccionada;
        private bool _logoutRegistrado;

        private readonly TabPage tabInicio = new TabPage("Inicio");
        private readonly TabPage tabReservas = new TabPage("Reservas");
        private readonly TabPage tabClientes = new TabPage("Clientes");
        private readonly TabPage tabFacturacion = new TabPage("Facturación");
        private readonly TabPage tabPagos = new TabPage("Pagos");
        private readonly TabPage tabMesas = new TabPage("Mesas");
        private readonly TabPage tabPedidos = new TabPage("Pedidos");
        private readonly TabPage tabMenu = new TabPage("Menú");
        private readonly TabPage tabCocina = new TabPage("Cocina");
        private readonly TabPage tabStock = new TabPage("Stock");
        private readonly TabPage tabInsumos = new TabPage("Insumos");
        private readonly TabPage tabRecetas = new TabPage("Recetas");
        private readonly TabPage tabProveedores = new TabPage("Proveedores");
        private readonly TabPage tabOrdenesCompra = new TabPage("Órdenes de Compra");
        private readonly TabPage tabReportes = new TabPage("Reportes");
        private readonly TabPage tabBitacora = new TabPage("Bitácora");
        private readonly TabPage tabAdministracion = new TabPage("Administración");
        private readonly TabPage tabPermisos = new TabPage("Permisos");
        private readonly TabPage tabBackups = new TabPage("Backups");
        private readonly TabPage tabLogout = new TabPage("Cerrar sesión");
        private readonly TabPage tabSalir = new TabPage("Salir");

        private readonly TableLayoutPanel panelInicio = new TableLayoutPanel();
        private readonly TableLayoutPanel panelBienvenida = new TableLayoutPanel();
        private readonly FlowLayoutPanel panelLineaBienvenida = new FlowLayoutPanel();
        private readonly MaterialLabel lblFijo = new MaterialLabel();
        private readonly MaterialLabel lblNombre = new MaterialLabel();
        private readonly MaterialLabel lblRoles = new MaterialLabel();

        private const int AltoBotonMenu = 34;
        private const int AnchoMenu = 164;
        private const int WmSysCommand = 0x0112;
        private const int ScMinimize = 0xF020;
        private const int ScRestore = 0xF120;

        public FormMenuPrincipal(UsuarioBE usuario)
        {
            RestFlowUserControl.ConfigurarFormulario(this);
            _usuarioLogueado = usuario;
            _controlador = new CtrlMenuPrincipal(usuario);
            _config = _controlador.ObtenerConfiguracion();

            InitializeComponentDinamico();
            ConfigurarMenuSegunPermisos();
            ConstruirMenuLateral();
            SeleccionarTab(tabInicio);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            RestFlowUserControl.AplicarEstilosFormulario(this);
            BloquearPantallaCompleta();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (WindowState != FormWindowState.Maximized)
                BloquearPantallaCompleta();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            RegistrarLogoutSeguro();
            base.OnFormClosing(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WmSysCommand)
            {
                var comando = m.WParam.ToInt32() & 0xFFF0;
                if (comando == ScMinimize || comando == ScRestore)
                    return;
            }

            base.WndProc(ref m);
        }

        private void BloquearPantallaCompleta()
        {
            WindowState = FormWindowState.Maximized;
            MinimizeBox = false;
            MaximizeBox = false;
            Sizable = false;
        }

        private void InitializeComponentDinamico()
        {
            SuspendLayout();

            _tabControl.TabPages.AddRange(new[]
            {
                tabInicio, tabReservas, tabClientes, tabFacturacion, tabPagos, tabMesas,
                tabPedidos, tabMenu, tabCocina, tabStock, tabInsumos, tabRecetas, tabProveedores, tabOrdenesCompra,
                tabReportes, tabBitacora, tabAdministracion, tabPermisos, tabBackups, tabLogout, tabSalir
            });

            panelMenuLateral.Dock = DockStyle.Left;
            panelMenuLateral.Width = AnchoMenu;
            panelMenuLateral.BackColor = Color.White;
            panelMenuLateral.FlowDirection = FlowDirection.TopDown;
            panelMenuLateral.WrapContents = false;
            panelMenuLateral.AutoScroll = true;
            panelMenuLateral.Padding = new Padding(6, 10, 6, 6);
            panelMenuLateral.Margin = Padding.Empty;

            panelContenido.Dock = DockStyle.Fill;
            panelContenido.BackColor = RestFlowTheme.FormBackColor;
            panelContenido.Margin = Padding.Empty;
            panelContenido.Padding = Padding.Empty;

            panelPantallaBlanca.Dock = DockStyle.Fill;
            panelPantallaBlanca.BackColor = Color.White;
            panelPantallaBlanca.Margin = Padding.Empty;
            panelPantallaBlanca.Padding = Padding.Empty;
            panelPantallaBlanca.Visible = false;
            panelPantallaBlanca.Enabled = false;
            panelContenido.Controls.Add(panelPantallaBlanca);

            ConstruirLabelBienvenida();

            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1220, 700);
            this.MinimumSize = new Size(1220, 700);
            this.WindowState = FormWindowState.Maximized;

            this.Controls.Add(panelContenido);
            this.Controls.Add(panelMenuLateral);

            this.StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(false);
            PerformLayout();
        }

        private void ConstruirLabelBienvenida()
        {
            lblFijo.Text = _config.TextoFijoBienvenida;
            lblNombre.Text = _config.NombreUsuarioBienvenida;
            lblRoles.Text = _config.DetalleRolesBienvenida;
            lblFijo.Tag = "WelcomeText";
            lblNombre.Tag = "WelcomeName";
            lblRoles.Tag = "WelcomeText";

            panelInicio.Dock = DockStyle.Fill;
            panelInicio.BackColor = RestFlowTheme.FormBackColor;
            panelInicio.Margin = Padding.Empty;
            panelInicio.Padding = new Padding(24);
            panelInicio.ColumnCount = 1;
            panelInicio.RowCount = 1;
            panelInicio.ColumnStyles.Clear();
            panelInicio.RowStyles.Clear();
            panelInicio.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelInicio.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            panelBienvenida.AutoSize = true;
            panelBienvenida.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelBienvenida.Anchor = AnchorStyles.None;
            panelBienvenida.BackColor = RestFlowTheme.FormBackColor;
            panelBienvenida.Margin = Padding.Empty;
            panelBienvenida.Padding = new Padding(20, 16, 20, 16);
            panelBienvenida.ColumnCount = 1;
            panelBienvenida.RowCount = 2;
            panelBienvenida.ColumnStyles.Clear();
            panelBienvenida.RowStyles.Clear();
            panelBienvenida.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelBienvenida.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelBienvenida.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            panelLineaBienvenida.AutoSize = true;
            panelLineaBienvenida.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelLineaBienvenida.Anchor = AnchorStyles.None;
            panelLineaBienvenida.BackColor = RestFlowTheme.FormBackColor;
            panelLineaBienvenida.FlowDirection = FlowDirection.LeftToRight;
            panelLineaBienvenida.Margin = Padding.Empty;
            panelLineaBienvenida.Padding = Padding.Empty;
            panelLineaBienvenida.WrapContents = false;

            lblFijo.AutoSize = true;
            lblFijo.Font = RestFlowTheme.WelcomeTextFont;
            lblFijo.ForeColor = RestFlowTheme.MutedTextColor;
            lblFijo.Margin = new Padding(0, 0, 6, 0);

            lblNombre.AutoSize = true;
            lblNombre.Font = RestFlowTheme.WelcomeNameFont;
            lblNombre.ForeColor = RestFlowTheme.AccentTextColor;
            lblNombre.Margin = Padding.Empty;

            lblRoles.AutoSize = true;
            lblRoles.Font = RestFlowTheme.WelcomeTextFont;
            lblRoles.ForeColor = RestFlowTheme.MutedTextColor;
            lblRoles.Margin = new Padding(0, 12, 0, 0);
            lblRoles.Anchor = AnchorStyles.None;
            lblRoles.TextAlign = ContentAlignment.MiddleCenter;

            panelLineaBienvenida.Controls.Clear();
            panelLineaBienvenida.Controls.Add(lblFijo);
            panelLineaBienvenida.Controls.Add(lblNombre);

            panelBienvenida.Controls.Clear();
            panelBienvenida.Controls.Add(panelLineaBienvenida, 0, 0);
            panelBienvenida.Controls.Add(lblRoles, 0, 1);

            panelInicio.Controls.Clear();
            panelInicio.Controls.Add(panelBienvenida, 0, 0);
        }

        private void ConstruirMenuLateral()
        {
            panelMenuLateral.SuspendLayout();
            panelMenuLateral.Controls.Clear();
            _botonesMenu.Clear();

            foreach (TabPage tab in _tabControl.TabPages)
            {
                var boton = CrearBotonMenu(tab);
                _botonesMenu.Add(tab, boton);
                panelMenuLateral.Controls.Add(boton);
            }

            panelMenuLateral.ResumeLayout(true);
        }

        private Button CrearBotonMenu(TabPage tab)
        {
            var boton = new Button
            {
                Text = tab.Text,
                Tag = tab,
                Width = AnchoMenu - 16,
                Height = AltoBotonMenu,
                Margin = new Padding(2, 1, 2, 1),
                Padding = new Padding(10, 0, 4, 0),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = RestFlowTheme.ControlFont,
                BackColor = Color.White,
                ForeColor = RestFlowTheme.TextColor,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = RestFlowTheme.GridSelectionBackColor;
            boton.FlatAppearance.MouseDownBackColor = RestFlowTheme.GridSelectionBackColor;
            boton.Click += (s, e) => SeleccionarTab(tab);

            return boton;
        }

        private void SeleccionarTab(TabPage tabSeleccionada)
        {
            _tabSeleccionada = tabSeleccionada;
            ActualizarEstadoMenu();

            if (tabSeleccionada == tabInicio)
            {
                this.Text = "RestFlow - Inicio";
                MostrarControl(panelInicio);
                return;
            }

            if (tabSeleccionada == tabReservas)
                AbrirControlEnTab(tabReservas, () => new UserControlReservas(_usuarioLogueado));
            else if (tabSeleccionada == tabClientes)
                AbrirControlEnTab(tabClientes, () => new UserControlClientes(_usuarioLogueado));
            else if (tabSeleccionada == tabFacturacion)
                AbrirControlEnTab(tabFacturacion, () => new UserControlFacturacion(_usuarioLogueado));
            else if (tabSeleccionada == tabPagos)
                AbrirControlEnTab(tabPagos, () => new UserControlPagos(_usuarioLogueado));
            else if (tabSeleccionada == tabMesas)
                AbrirControlEnTab(tabMesas, () => new UserControlMesas(_usuarioLogueado));
            else if (tabSeleccionada == tabPedidos)
                AbrirControlEnTab(tabPedidos, () => new UserControlPedidos(_usuarioLogueado));
            else if (tabSeleccionada == tabMenu)
                AbrirControlEnTab(tabMenu, () => new UserControlItemsMenu(_usuarioLogueado));
            else if (tabSeleccionada == tabCocina)
                AbrirControlEnTab(tabCocina, () => new UserControlCocina(_usuarioLogueado));
            else if (tabSeleccionada == tabStock)
                AbrirControlEnTab(tabStock, () => new UserControlStock(_usuarioLogueado));
            else if (tabSeleccionada == tabInsumos)
                AbrirControlEnTab(tabInsumos, () => new UserControlInsumos(_usuarioLogueado));
            else if (tabSeleccionada == tabRecetas)
                AbrirControlEnTab(tabRecetas, () => new UserControlRecetas(_usuarioLogueado));
            else if (tabSeleccionada == tabProveedores)
                AbrirControlEnTab(tabProveedores, () => new UserControlProveedores(_usuarioLogueado));
            else if (tabSeleccionada == tabOrdenesCompra)
                AbrirControlEnTab(tabOrdenesCompra, () => new UserControlOrdenesCompra(_usuarioLogueado));
            else if (tabSeleccionada == tabReportes)
                AbrirControlEnTab(tabReportes, () => new UserControlReportes(_usuarioLogueado));
            else if (tabSeleccionada == tabBitacora)
                AbrirControlEnTab(tabBitacora, () => new UserControlBitacora(_usuarioLogueado));
            else if (tabSeleccionada == tabAdministracion)
                AbrirControlEnTab(tabAdministracion, () => new UserControlAdministracion(_usuarioLogueado));
            else if (tabSeleccionada == tabPermisos)
                AbrirControlEnTab(tabPermisos, () => new UserControlPermisos(_usuarioLogueado));
            else if (tabSeleccionada == tabBackups)
                AbrirControlEnTab(tabBackups, () => new UserControlBackup());
            else if (tabSeleccionada == tabSalir)
            {
                RegistrarLogoutSeguro();
                Close();
            }
            else if (tabSeleccionada == tabLogout)
            {
                var resultado = MessageBox.Show("¿Está seguro de cerrar sesión?", "Cerrar sesión", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (resultado == DialogResult.OK)
                    CerrarSesion();
                else
                    SeleccionarTab(tabInicio);
            }
        }

        private void CerrarSesion()
        {
            RegistrarLogoutSeguro();
            Hide();

            using (var login = new FormLogin())
            {
                if (login.ShowDialog() == DialogResult.OK && login.UsuarioLogueado != null)
                {
                    var menu = new FormMenuPrincipal(login.UsuarioLogueado);
                    menu.FormClosed += (s, e) => Close();
                    menu.Show();
                    return;
                }
            }

            Close();
        }

        private void RegistrarLogoutSeguro()
        {
            if (_logoutRegistrado)
                return;

            _logoutRegistrado = true;

            try
            {
                _controlador.RegistrarLogout();
            }
            catch
            {
                // No bloquea el cierre de sesion si la bitacora no esta disponible.
            }
        }

        private void ActualizarEstadoMenu()
        {
            foreach (var item in _botonesMenu)
            {
                bool seleccionado = item.Key == _tabSeleccionada;
                item.Value.BackColor = seleccionado ? RestFlowTheme.GridSelectionBackColor : Color.White;
                item.Value.ForeColor = RestFlowTheme.TextColor;
                item.Value.Font = seleccionado ? RestFlowTheme.ControlFontBold : RestFlowTheme.ControlFont;
            }
        }

        private void AbrirControlEnTab(TabPage tab, Func<UserControl> crearControl)
        {
            var control = crearControl();
            control.Dock = DockStyle.Fill;
            control.Margin = Padding.Empty;
            control.BackColor = RestFlowTheme.FormBackColor;
            this.Text = "RestFlow - " + tab.Text;
            MostrarControl(control);
        }

        private void MostrarControl(Control control)
        {
            if (control == null || _vistaActual == control)
                return;

            MostrarPantallaBlanca();
            panelContenido.SuspendLayout();

            if (_vistaActual != null && _vistaActual != panelInicio)
            {
                panelContenido.Controls.Remove(_vistaActual);
                _vistaActual.Dispose();
            }
            else if (_vistaActual == panelInicio)
            {
                panelContenido.Controls.Remove(panelInicio);
            }

            control.Dock = DockStyle.Fill;
            control.BackColor = RestFlowTheme.FormBackColor;
            control.Visible = true;

            panelContenido.Controls.Add(control);
            control.BringToFront();
            _vistaActual = control;

            panelPantallaBlanca.Visible = false;
            panelContenido.ResumeLayout(true);
        }

        private void MostrarPantallaBlanca()
        {
            if (!panelContenido.IsHandleCreated)
                return;

            panelPantallaBlanca.Visible = true;
            panelPantallaBlanca.BringToFront();
            panelPantallaBlanca.Refresh();
            Application.DoEvents();
        }

        private void ConfigurarMenuSegunPermisos()
        {
            if (!_config.MostrarReservas) _tabControl.TabPages.Remove(tabReservas);
            if (!_config.MostrarClientes) _tabControl.TabPages.Remove(tabClientes);
            if (!_config.MostrarFacturacion) _tabControl.TabPages.Remove(tabFacturacion);
            if (!_config.MostrarPagos) _tabControl.TabPages.Remove(tabPagos);
            if (!_config.MostrarMesas) _tabControl.TabPages.Remove(tabMesas);
            if (!_config.MostrarPedidos) _tabControl.TabPages.Remove(tabPedidos);
            if (!_config.MostrarMenu) _tabControl.TabPages.Remove(tabMenu);
            if (!_config.MostrarCocina) _tabControl.TabPages.Remove(tabCocina);
            if (!_config.MostrarStock) _tabControl.TabPages.Remove(tabStock);
            if (!_config.MostrarInsumos) _tabControl.TabPages.Remove(tabInsumos);
            if (!_config.MostrarRecetas) _tabControl.TabPages.Remove(tabRecetas);
            if (!_config.MostrarProveedores) _tabControl.TabPages.Remove(tabProveedores);
            if (!_config.MostrarOrdenesCompra) _tabControl.TabPages.Remove(tabOrdenesCompra);
            if (!_config.MostrarReportes) _tabControl.TabPages.Remove(tabReportes);
            if (!_config.MostrarBitacora) _tabControl.TabPages.Remove(tabBitacora);
            if (!_config.MostrarAdministracion) _tabControl.TabPages.Remove(tabAdministracion);
            if (!_config.MostrarPermisos) _tabControl.TabPages.Remove(tabPermisos);
            if (!_config.MostrarBackups) _tabControl.TabPages.Remove(tabBackups);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            ClientSize = new Size(1415, 608);
            ControlBox = false;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormMenuPrincipal";
            Padding = Padding.Empty;
            ShowInTaskbar = true;
            Sizable = false;
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
        }
    }
}
