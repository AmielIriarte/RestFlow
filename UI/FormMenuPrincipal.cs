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

        private readonly FlowLayoutPanel panelBienvenida = new FlowLayoutPanel();
        private readonly MaterialLabel lblFijo = new MaterialLabel();
        private readonly MaterialLabel lblNombre = new MaterialLabel();
        private readonly MaterialLabel lblRoles = new MaterialLabel();


        public FormMenuPrincipal(UsuarioBE usuario)
        {
            _usuarioLogueado = usuario;
            _controlador = new CtrlMenuPrincipal(usuario);
            _config = _controlador.ObtenerConfiguracion();

            // Asignamos los textos del label de bienvenida
            

            InitializeComponent();
            ConfigurarMenuSegunPermisos();
        }

        private void InitializeComponent()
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
            _tabSelector.Height = 48; // Altura estándar y elegante para el menú de navegación
            _tabSelector.BaseTabControl = _tabControl; // Vinculamos visualmente el menú con el contenedor
            _tabSelector.Depth = 0;
            _tabSelector.MouseState = MaterialSkin.MouseState.HOVER;

            ConstruirLabelBienvenida();

            // 4. CONFIGURACIÓN GENERAL DEL FORMULARIO BASE (Heredado de FormUtils)
            AutoScaleDimensions = new SizeF(7F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 850); // Ajustamos el tamaño para una visualización óptima del menú horizontal

            // El orden de adición es fundamental para que el Docking no se superponga incorrectamente
            Controls.Add(_tabControl);
            Controls.Add(_tabSelector);

            // Vinculamos el TabControl nativo a la barra superior del Formulario Material para un acabado limpio
            DrawerTabControl = _tabControl;

            StartPosition = FormStartPosition.CenterScreen;
            Text = "RestFlow - Menú Principal";

            ResumeLayout(false);
            PerformLayout();
        }

        private void ConstruirLabelBienvenida()
        {
            lblFijo.Text = _config.TextoFijoBienvenida;
            lblNombre.Text = _config.NombreUsuarioBienvenida;
            lblRoles.Text = _config.DetalleRolesBienvenida;

            // CONFIGURACIÓN DEL CONTENEDOR DE BIENVENIDA (FlowLayoutPanel)
            panelBienvenida.Dock = DockStyle.None;
            panelBienvenida.Anchor = AnchorStyles.None;
            panelBienvenida.FlowDirection = FlowDirection.LeftToRight;
            panelBienvenida.WrapContents = true;
            panelBienvenida.AutoSize = true;

            // CONFIGURACIÓN DE LOS LABELS INDEPENDIENTES
            lblFijo.AutoSize = true;
            lblFijo.FontType = MaterialSkin.MaterialSkinManager.fontType.H5;
            // Nombre del Usuario (Este llevará la negrita)
            lblNombre.AutoSize = true;
            lblNombre.FontType = MaterialSkin.MaterialSkinManager.fontType.H5;
            // Detalle de Roles (Forzamos un salto de línea antes de este control)
            lblRoles.AutoSize = true;
            lblRoles.FontType = MaterialSkin.MaterialSkinManager.fontType.H5;

            panelBienvenida.Controls.Add(lblFijo);
            panelBienvenida.Controls.Add(lblNombre);
            panelBienvenida.SetFlowBreak(lblNombre, true); // Rompe la línea justo después del nombre para que los roles vayan abajo
            panelBienvenida.Controls.Add(lblRoles);

            // Añado el panel de bienvenida al contenedor, y este a la pestaña de inicio del menú
            if (!tabInicio.Controls.Contains(panelBienvenida))
            {
                tabInicio.Controls.Add(panelBienvenida);
            }
        }

        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabPage tabSeleccionada = _tabControl.SelectedTab;

            if (tabSeleccionada == tabInicio)
                return;
            if (tabSeleccionada == tabReservas)
                AbrirFormularioEnTab(tabReservas, () => new FormReservas(_usuarioLogueado));
            else if (tabSeleccionada == tabClientes)
                AbrirFormularioEnTab(tabClientes, () => new FormClientes(_usuarioLogueado));
            else if (tabSeleccionada == tabFacturacion)
                AbrirFormularioEnTab(tabFacturacion, () => new FormFacturacion(_usuarioLogueado));
            else if (tabSeleccionada == tabPagos)
                AbrirFormularioEnTab(tabPagos, () => new FormPagos(_usuarioLogueado));
            else if (tabSeleccionada == tabMesas)
                AbrirFormularioEnTab(tabMesas, () => new FormMesas(_usuarioLogueado));
            else if (tabSeleccionada == tabPedidos)
                AbrirFormularioEnTab(tabPedidos, () => new FormPedidos(_usuarioLogueado));
            else if (tabSeleccionada == tabCocina)
                AbrirFormularioEnTab(tabCocina, () => new FormCocina(_usuarioLogueado));
            else if (tabSeleccionada == tabStock)
                AbrirFormularioEnTab(tabStock, () => new FormStock(_usuarioLogueado));
            else if (tabSeleccionada == tabInsumos)
                AbrirFormularioEnTab(tabInsumos, () => new FormInsumos(_usuarioLogueado));
            else if (tabSeleccionada == tabProveedores)
                AbrirFormularioEnTab(tabProveedores, () => new FormProveedores(_usuarioLogueado));
            else if (tabSeleccionada == tabOrdenesCompra)
                AbrirFormularioEnTab(tabOrdenesCompra, () => new FormOrdenesCompra(_usuarioLogueado));
            else if (tabSeleccionada == tabReportes)
                AbrirFormularioEnTab(tabReportes, () => new FormReportes(_usuarioLogueado));
            else if (tabSeleccionada == tabAdministracion)
                AbrirFormularioEnTab(tabAdministracion, () => new FormAdministracion(_usuarioLogueado));
            else if (tabSeleccionada == tabPermisos)
                AbrirFormularioEnTab(tabPermisos, () => new FormPermisos(_usuarioLogueado));
            else if (tabSeleccionada == tabBackups)
                AbrirFormularioEnTab(tabBackups, () => new FormBackup());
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
    }
}
