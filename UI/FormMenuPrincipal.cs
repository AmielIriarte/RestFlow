using System;
using System.Drawing;
using System.Windows.Forms;
using CTRL_UI;
using BE;
using MaterialSkin.Controls;

namespace UI
{
    public class FormMenuPrincipal : FormUtils
    {
        private readonly CtrlMenuPrincipal _controlador;
        private readonly MenuPrincipalConfig _config;
        private readonly UsuarioBE _usuarioLogueado;

        // REEMPLAZO DEL MENUSTRIP POR CONTROLES NATIVOS DE MATERIALSKIN
        private readonly MaterialTabControl _tabControl = new MaterialTabControl();
        private readonly MaterialTabSelector _tabSelector = new MaterialTabSelector();

        // Las opciones del menú ahora son pestañas (TabPage)
        private readonly TabPage tabInicio = new TabPage("Inicio");
        private readonly TabPage tabReservas = new TabPage("Reservas");
        private readonly TabPage tabClientes = new TabPage("Clientes");
        private readonly TabPage tabFacturacion = new TabPage("Facturación");
        private readonly TabPage tabPagos = new TabPage("Pagos");
        private readonly TabPage tabMesas = new TabPage("Mesas");
        private readonly TabPage tabPedidos = new TabPage("Pedidos");
        private readonly TabPage tabCocina = new TabPage("Cocina");
        private readonly TabPage tabStock = new TabPage("Stock");
        private readonly TabPage tabInsumos = new TabPage("Insumos");
        private readonly TabPage tabProveedores = new TabPage("Proveedores");
        private readonly TabPage tabOrdenesCompra = new TabPage("Órdenes de Compra");
        private readonly TabPage tabReportes = new TabPage("Reportes");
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


        public FormMenuPrincipal(UsuarioBE usuario)
        {
            _usuarioLogueado = usuario;
            _controlador = new CtrlMenuPrincipal(usuario);
            _config = _controlador.ObtenerConfiguracion();

            //InitializeComponent();
            InitializeComponentDinamico();
            ConfigurarMenuSegunPermisos();
        }

        private void InitializeComponentDinamico()
        {
            SuspendLayout();

            // 1. CONFIGURACIÓN DEL TAB CONTROL (Contenedor de pantallas)
            _tabControl.Dock = DockStyle.Fill;
            _tabControl.Depth = 0;
            _tabControl.MouseState = MaterialSkin.MouseState.HOVER;

            // Agregamos las pestañas en orden al contenedor
            _tabControl.TabPages.AddRange(new TabPage[]
            {
                tabInicio, tabReservas, tabClientes, tabFacturacion, tabPagos, tabMesas,
                tabPedidos, tabCocina, tabStock, tabInsumos, tabProveedores, tabOrdenesCompra,
                tabReportes, tabAdministracion, tabPermisos, tabBackups, tabLogout, tabSalir
            });

            // Vinculamos el cambio de pestaña para abrir los formularios correspondientes
            _tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;

            // 2. CONFIGURACIÓN DEL TAB SELECTOR (La barra de menú visual superior)
            _tabSelector.Dock = DockStyle.Top;
            _tabSelector.Height = 40; // Altura para el menú de navegación
            _tabSelector.Width = 50; // Ancho para el menú de navegación
            _tabSelector.BaseTabControl = _tabControl; // Vinculamos visualmente el menú con el contenedor
            _tabSelector.Depth = 0;
            _tabSelector.MouseState = MaterialSkin.MouseState.HOVER;

            ConstruirLabelBienvenida();

            // 4. CONFIGURACIÓN GENERAL DEL FORMULARIO BASE (Heredado de FormUtils)
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1220, 700); // Ajustamos el tamaño del menú

            // El orden de adición es fundamental para que el Docking no se superponga incorrectamente
            Controls.Add(_tabControl);
            Controls.Add(_tabSelector);

            // Vinculamos el TabControl nativo a la barra superior del Formulario Material para un acabado limpio
            DrawerTabControl = _tabControl;

            StartPosition = FormStartPosition.CenterScreen;
            Text = "RestFlow";

            ResumeLayout(false);
            PerformLayout();
        }

        private void ConstruirLabelBienvenida()
        {
            tabInicio.BackColor = RestFlowTheme.FormBackColor;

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

            tabInicio.Controls.Clear();
            tabInicio.Controls.Add(panelInicio);
        }

        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabPage tabSeleccionada = _tabControl.SelectedTab;

            if (tabSeleccionada == tabInicio)
                return;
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
            else if (tabSeleccionada == tabCocina)
                AbrirControlEnTab(tabCocina, () => new UserControlCocina(_usuarioLogueado));
            else if (tabSeleccionada == tabStock)
                AbrirControlEnTab(tabStock, () => new UserControlStock(_usuarioLogueado));
            else if (tabSeleccionada == tabInsumos)
                AbrirControlEnTab(tabInsumos, () => new UserControlInsumos(_usuarioLogueado));
            else if (tabSeleccionada == tabProveedores)
                AbrirControlEnTab(tabProveedores, () => new UserControlProveedores(_usuarioLogueado));
            else if (tabSeleccionada == tabOrdenesCompra)
                AbrirControlEnTab(tabOrdenesCompra, () => new UserControlOrdenesCompra(_usuarioLogueado));
            else if (tabSeleccionada == tabReportes)
                AbrirControlEnTab(tabReportes, () => new UserControlReportes(_usuarioLogueado));
            else if (tabSeleccionada == tabAdministracion)
                AbrirControlEnTab(tabAdministracion, () => new UserControlAdministracion(_usuarioLogueado));
            else if (tabSeleccionada == tabPermisos)
                AbrirControlEnTab(tabPermisos, () => new UserControlPermisos(_usuarioLogueado));
            else if (tabSeleccionada == tabBackups)
                AbrirControlEnTab(tabBackups, () => new UserControlBackup());
            else if (tabSeleccionada == tabSalir)
                    Close();
            else if (tabSeleccionada == tabLogout)
            {
                var resultado = MessageBox.Show("Está seguro de cerrar sesión?"); //! modificar
                //Hide(); //!!!
                var login = new FormLogin();
                login.Show();
            }
        }

        private void AbrirFormularioEnTab(TabPage tab, Func<Form> crearFormulario)
        {
            if (tab.Controls.Count > 0)
                return;

            var formulario = crearFormulario();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            //formulario.Padding = Padding.Empty;

            tab.Controls.Add(formulario);

            formulario.Show();
        }

        private void AbrirControlEnTab(TabPage tab, Func<UserControl> crearControl)
        {
            if (tab.Controls.Count > 0)
                return;

            tab.BackColor = RestFlowTheme.FormBackColor;

            var host = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = RestFlowTheme.FormBackColor,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };

            var control = crearControl();
            control.Dock = DockStyle.None;
            control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            control.Location = Point.Empty;
            control.Margin = Padding.Empty;

            host.Controls.Add(control);
            tab.Controls.Add(host);
        }

        private void ConfigurarMenuSegunPermisos()
        {
            // Ocultar opciones del menú removemos la pestaña del TabControl dinámicamente
            if (!_config.MostrarReservas) _tabControl.TabPages.Remove(tabReservas);
            if (!_config.MostrarClientes) _tabControl.TabPages.Remove(tabClientes);
            if (!_config.MostrarFacturacion) _tabControl.TabPages.Remove(tabFacturacion);
            if (!_config.MostrarPagos) _tabControl.TabPages.Remove(tabPagos);
            if (!_config.MostrarMesas) _tabControl.TabPages.Remove(tabMesas);
            if (!_config.MostrarPedidos) _tabControl.TabPages.Remove(tabPedidos);
            if (!_config.MostrarCocina) _tabControl.TabPages.Remove(tabCocina);
            if (!_config.MostrarStock) _tabControl.TabPages.Remove(tabStock);
            if (!_config.MostrarInsumos) _tabControl.TabPages.Remove(tabInsumos);
            if (!_config.MostrarProveedores) _tabControl.TabPages.Remove(tabProveedores);
            if (!_config.MostrarOrdenesCompra) _tabControl.TabPages.Remove(tabOrdenesCompra);
            if (!_config.MostrarReportes) _tabControl.TabPages.Remove(tabReportes);
            if (!_config.MostrarAdministracion) _tabControl.TabPages.Remove(tabAdministracion);
            if (!_config.MostrarPermisos) _tabControl.TabPages.Remove(tabPermisos);
            if (!_config.MostrarBackups) _tabControl.TabPages.Remove(tabBackups);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormMenuPrincipal
            // 
            this.ClientSize = new System.Drawing.Size(1415, 608);
            this.ControlBox = false;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormMenuPrincipal";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.ShowInTaskbar = false;
            this.Sizable = false;
            this.ResumeLayout(false);

        }
    }
}
