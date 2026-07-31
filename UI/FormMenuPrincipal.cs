using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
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

        // Degino los paneles y diccionarios para el menú lateral y el contenido
        private readonly FlowLayoutPanel panelMenuLateral = new FlowLayoutPanel();
        private readonly Panel panelContenido = new Panel();
        private readonly Panel panelPantallaBlanca = new Panel();
        private readonly Dictionary<TabPage, Button> _botonesMenu = new Dictionary<TabPage, Button>();
        private readonly Dictionary<string, Button> _botonesSeccion = new Dictionary<string, Button>(StringComparer.Ordinal);
        private readonly Dictionary<string, FlowLayoutPanel> _submenusPorSeccion = new Dictionary<string, FlowLayoutPanel>(StringComparer.Ordinal);
        private readonly Dictionary<TabPage, string> _seccionPorTab = new Dictionary<TabPage, string>();
        // Defino variables para el control actual, la tab seleccionada, la última vista de contenido, el estado de logout y la sección expandida
        private Control _vistaActual;
        private TabPage _tabSeleccionada;
        private TabPage _ultimaVistaContenido;
        private bool _logoutRegistrado;
        private string _seccionExpandida;
        // Defino las TabPages para cada sección del menú
        private readonly TabPage tabInicio = new TabPage("Inicio");
        private readonly TabPage tabUsuarios = new TabPage("ABM Usuarios");
        private readonly TabPage tabReservas = new TabPage("Reservas");
        private readonly TabPage tabClientes = new TabPage("ABM Clientes");
        private readonly TabPage tabFacturacion = new TabPage("Facturación");
        private readonly TabPage tabPagos = new TabPage("Pagos");
        private readonly TabPage tabMesas = new TabPage("Mesas");
        private readonly TabPage tabPedidos = new TabPage("Pedidos");
        private readonly TabPage tabMenu = new TabPage("Menú");
        private readonly TabPage tabCocina = new TabPage("Cocina");
        private readonly TabPage tabStock = new TabPage("Stock");
        private readonly TabPage tabInsumos = new TabPage("Insumos");
        private readonly TabPage tabRecetas = new TabPage("Recetas");
        private readonly TabPage tabProveedores = new TabPage("ABM Proveedores");
        private readonly TabPage tabOrdenesCompra = new TabPage("Reposición");
        private readonly TabPage tabDashboard = new TabPage("Dashboard");
        private readonly TabPage tabBitacora = new TabPage("Bitácora");
        private readonly TabPage tabPermisos = new TabPage("Gestión Roles/Permisos");
        private readonly TabPage tabBackupRestore = new TabPage("Backup/Restore");
        private readonly TabPage tabLogout = new TabPage("Cerrar sesión");
        private readonly TabPage tabSalir = new TabPage("Salir");
        // Defino los paneles y labels para la pantalla de bienvenida
        private readonly TableLayoutPanel panelInicio = new TableLayoutPanel();
        private readonly TableLayoutPanel panelBienvenida = new TableLayoutPanel();
        private readonly FlowLayoutPanel panelLineaBienvenida = new FlowLayoutPanel();
        private readonly MaterialLabel lblFijo = new MaterialLabel();
        private readonly MaterialLabel lblNombre = new MaterialLabel();
        private readonly MaterialLabel lblRoles = new MaterialLabel();
        // Defino constantes para el alto de los botones y el ancho del menú
        private const int AltoBotonMenu = 34;
        private const int AltoBotonSeccion = 38;
        private const int AnchoMenu = 220;

        public FormMenuPrincipal(UsuarioBE usuario)
        {
            RestFlowUserControl.ConfigurarForm(this);
            //_usuarioLogueado = usuario;
            CtrlSesionUsuario.Iniciar(usuario);
            _controlador = new CtrlMenuPrincipal();
            _config = _controlador.ObtenerConfiguracion();

            InitializeComponentDinamico();
            ConstruirMenuLateral();
            SeleccionarTab(tabInicio);
        }

        /// <summary>
        /// Aplica los estilos del formulario y bloquea la ventana en pantalla completa al mostrar el formulario
        /// </summary>
        /// <param name="e"></param>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            RestFlowUserControl.AplicarEstilosFormulario(this);
            BloquearPantallaCompleta();
        }

        /// <summary>
        /// Registra el logout al cerrar el formulario, asegurando que se registre la acción en la bitácora
        /// </summary>
        /// <param name="e"></param>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            RegistrarLogoutSeguro();
            base.OnFormClosing(e);
        }

        /// <summary>
        /// Bloquea la ventana en pantalla completa, deshabilitando la opción de minimizar, maximizar y cambiar el tamaño
        /// </summary>
        private void BloquearPantallaCompleta()
        {
            WindowState = FormWindowState.Maximized;
            MinimizeBox = false;
            MaximizeBox = false;
            Sizable = false;
        }

        /// <summary>
        /// Inicializa los componentes del formulario dinámico, configurando el panel lateral, de contenido y la bienvenida
        /// </summary>
        private void InitializeComponentDinamico()
        {
            SuspendLayout();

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

            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1220, 700);
            MinimumSize = new Size(1220, 700);
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(panelContenido);
            Controls.Add(panelMenuLateral);

            ResumeLayout(false);
            PerformLayout();
        }

        /// <summary>
        /// Construye los labels de bienvenida con el nombre del usuario y los roles asignados, y los organiza en un panel centrado
        /// </summary>
        private void ConstruirLabelBienvenida()
        {
            lblFijo.Text = _config.TextoFijoBienvenida;
            lblNombre.Text = _config.NombreUsuarioBienvenida;
            lblRoles.Text = _config.DetalleRolesBienvenida;
            lblFijo.Tag = "WelcomeText";
            lblNombre.Tag = "WelcomeName";
            lblRoles.Tag = "WelcomeText";

            // Configuro el panelInicio en donde va a estar el panelBienvenida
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
            // Configuro el panelBienvenida en donde van a estar los labels de bienvenida centrados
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
            // Configuro el panelLineaBienvenida en donde van a estar los labels lblFijo y lblNombre horizontalmente
            panelLineaBienvenida.AutoSize = true;
            panelLineaBienvenida.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelLineaBienvenida.Anchor = AnchorStyles.None;
            panelLineaBienvenida.BackColor = RestFlowTheme.FormBackColor;
            panelLineaBienvenida.FlowDirection = FlowDirection.LeftToRight;
            panelLineaBienvenida.Margin = Padding.Empty;
            panelLineaBienvenida.Padding = Padding.Empty;
            panelLineaBienvenida.WrapContents = false;
            // Configuro los labels y los agrego al panelLineaBienvenida y al panelBienvenida
            lblFijo.AutoSize = true;
            lblFijo.Font = RestFlowTheme.TextFontBienvenida;
            lblFijo.ForeColor = RestFlowTheme.MutedTextColor;
            lblFijo.Margin = new Padding(0, 0, 6, 0);

            lblNombre.AutoSize = true;
            lblNombre.Font = RestFlowTheme.NameFontBienvenida;
            lblNombre.ForeColor = RestFlowTheme.TextColorRemarcado;
            lblNombre.Margin = Padding.Empty;

            lblRoles.AutoSize = true;
            lblRoles.Font = RestFlowTheme.TextFontBienvenida;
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

        /// <summary>
        /// Acá se construye el menú lateral de forma dinámica según la configuración de permisos 
        /// del usuario, agregando secciones y botones correspondientes
        /// </summary>
        private void ConstruirMenuLateral()
        {
            panelMenuLateral.SuspendLayout();
            panelMenuLateral.Controls.Clear();
            _botonesMenu.Clear();
            _botonesSeccion.Clear();
            _submenusPorSeccion.Clear();
            _seccionPorTab.Clear();
            _seccionExpandida = null;

            AgregarBotonMenu(tabInicio);
            AgregarSeparadorMenu(10);

            AgregarSeccionMenu(
                "Usuarios",
                (_config.MostrarUsuarios, tabUsuarios),
                (_config.MostrarPermisos, tabPermisos));

            AgregarSeccionMenu(
                "Reservación",
                (_config.MostrarClientes, tabClientes),
                (_config.MostrarReservas, tabReservas));

            AgregarSeccionMenu(
                "Servicio",
                (_config.MostrarMesas, tabMesas),
                (_config.MostrarPedidos, tabPedidos));

            AgregarSeccionMenu(
                "Facturación",
                (_config.MostrarFacturacion, tabFacturacion),
                (_config.MostrarPagos, tabPagos));

            AgregarSeccionMenu(
                "Operación",
                (_config.MostrarCocina, tabCocina),
                (_config.MostrarMenu, tabMenu),
                (_config.MostrarRecetas, tabRecetas),
                (_config.MostrarInsumos, tabInsumos));

            AgregarSeccionMenu(
                "Suministro",
                (_config.MostrarProveedores, tabProveedores),
                (_config.MostrarOrdenesCompra, tabOrdenesCompra),
                (_config.MostrarStock, tabStock));

            AgregarSeccionMenu(
                "Reporte",
                (_config.MostrarReportes, tabDashboard));

            AgregarSeccionMenu(
                "Sistema",
                (_config.MostrarBitacora, tabBitacora),
                (_config.MostrarBackups, tabBackupRestore));

            AgregarSeparadorMenu(8);
            AgregarBotonMenu(tabLogout);
            AgregarBotonMenu(tabSalir);

            ActualizarEstadoSecciones();
            panelMenuLateral.ResumeLayout(true);
        }

        /// <summary>
        /// Agrega una sección al menú lateral con un título y una lista de items (botones) 
        /// que pueden ser visibles o no según la configuración de permisos del usuario.
        /// </summary>
        /// <param name="titulo"></param>
        /// <param name="items"></param>
        private void AgregarSeccionMenu(string titulo, params (bool Visible, TabPage Tab)[] items)
        {
            var visibles = items.Where(item => item.Visible).ToList();
            if (visibles.Count == 0) return;

            var botonSeccion = CrearBotonSeccion(titulo);
            var panelSubmenu = CrearPanelSubmenu();

            _botonesSeccion[titulo] = botonSeccion;
            _submenusPorSeccion[titulo] = panelSubmenu;

            panelMenuLateral.Controls.Add(botonSeccion);
            foreach (var item in visibles)
            {
                var botonSubitem = CrearBotonMenu(item.Tab, true);
                _botonesMenu[item.Tab] = botonSubitem;
                _seccionPorTab[item.Tab] = titulo;
                panelSubmenu.Controls.Add(botonSubitem);
            }

            panelMenuLateral.Controls.Add(panelSubmenu);
        }

        /// <summary>
        /// Agrega un botón al menú lateral para una tab específica, y lo relaciona al diccionario de botones del menú
        /// </summary>
        /// <param name="tab"></param>
        /// <param name="esSubitem"></param>
        private void AgregarBotonMenu(TabPage tab, bool esSubitem = false)
        {
            var boton = CrearBotonMenu(tab, esSubitem);
            _botonesMenu[tab] = boton;
            panelMenuLateral.Controls.Add(boton);
        }

        /// Acá se crean distintos controles con un estilo y configuración específicas.
        /// Se retornan para agregarse al menú principal

        private Button CrearBotonSeccion(string texto)
        {
            var boton = new Button
            {
                Text = $"+ {texto}",
                Tag = texto,
                Width = AnchoMenu - 17,
                Height = AltoBotonSeccion,
                Margin = new Padding(2, 1, 2, 1),
                Padding = new Padding(10, 0, 4, 0),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = RestFlowTheme.FontBoldControl,
                BackColor = Color.White,
                ForeColor = RestFlowTheme.ColorTexto,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = RestFlowTheme.GridSelectionBackColor;
            boton.FlatAppearance.MouseDownBackColor = RestFlowTheme.GridSelectionBackColor;
            boton.Click += BotonSeccion_Click;

            return boton;
        }

        private FlowLayoutPanel CrearPanelSubmenu()
        {
            return new FlowLayoutPanel
            {
                Width = AnchoMenu - 12,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Visible = false,
                Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(0, 0, 0, 0),
                BackColor = Color.White
            };
        }

        private void AgregarSeparadorMenu(int alto)
        {
            panelMenuLateral.Controls.Add(new Panel
            {
                Width = AnchoMenu - 16,
                Height = alto,
                Margin = Padding.Empty,
                BackColor = Color.White
            });
        }

        private Button CrearBotonMenu(TabPage tab, bool esSubitem)
        {
            var boton = new Button
            {
                Text = tab.Text,
                Tag = tab,
                Width = AnchoMenu - (esSubitem ? 28 : 16),
                Height = AltoBotonMenu,
                Margin = new Padding(esSubitem ? 12 : 2, 1, 2, 1),
                Padding = new Padding(esSubitem ? 16 : 10, 0, 4, 0),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = RestFlowTheme.FontControl,
                BackColor = Color.White,
                ForeColor = RestFlowTheme.ColorTexto,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = RestFlowTheme.GridSelectionBackColor;
            boton.FlatAppearance.MouseDownBackColor = RestFlowTheme.GridSelectionBackColor;
            boton.Click += BotonMenu_Click;

            return boton;
        }


        private void BotonMenu_Click(object sender, EventArgs e)
        {   // Cuando se hace click en un botón del menú, se selecciona la tab correspondiente
            if (sender is Button boton && boton.Tag is TabPage tab)
            {
                SeleccionarTab(tab);
            }
        }

        private void BotonSeccion_Click(object sender, EventArgs e)
        {   // Cuando se hace click en un botón de sección, se alterna la expansión de la sección correspondiente
            if (sender is Button botonSeccion && botonSeccion.Tag is string nombreSeccion)
            {
                AlternarSeccion(nombreSeccion);
            }
        }

        private void AlternarSeccion(string nombreSeccion)
        {   // Alterna la expansión de la sección del menú lateral, mostrando u ocultando los submenús correspondientes
            if (string.Equals(_seccionExpandida, nombreSeccion, StringComparison.Ordinal))
                _seccionExpandida = null;
            else
                _seccionExpandida = nombreSeccion;

            ActualizarEstadoSecciones();
        }

        private void ExpandirSeccionDeTab(TabPage tab)
        {   // Expande la sección del menú lateral correspondiente a la tab seleccionada
            if (tab != null && _seccionPorTab.TryGetValue(tab, out var seccion))
                _seccionExpandida = seccion;
        }

        private void ActualizarEstadoSecciones()
        {   // Actualiza el estado de visibilidad de los submenús y el estilo de los botones de sección según la sección expandida y la tab seleccionada
            foreach (var item in _submenusPorSeccion)
            {
                var expandida = string.Equals(item.Key, _seccionExpandida, StringComparison.Ordinal);
                item.Value.Visible = expandida;
            }

            foreach (var item in _botonesSeccion)
            {
                var expandida = string.Equals(item.Key, _seccionExpandida, StringComparison.Ordinal);
                var contieneSeleccionActual = _tabSeleccionada != null
                    && _seccionPorTab.TryGetValue(_tabSeleccionada, out var seccionActual)
                    && string.Equals(item.Key, seccionActual, StringComparison.Ordinal);

                item.Value.Text = $"{(expandida ? "-" : "+")} {item.Key}";
                item.Value.BackColor = expandida || contieneSeleccionActual
                    ? RestFlowTheme.GridSelectionBackColor
                    : Color.White;
                item.Value.ForeColor = RestFlowTheme.ColorTexto;
            }
        }

        private void SeleccionarTab(TabPage tabSeleccionada)
        {   // Selecciona la tab correspondiente al botón del menú lateral, actualizando el contenido y el estado de los botones
            if (tabSeleccionada == null)
                return;

            if (tabSeleccionada == tabSalir)
            {
                MarcarAccionTemporal(tabSalir);
                RegistrarLogoutSeguro();
                Close();
                return;
            }

            if (tabSeleccionada == tabLogout)
            {
                MarcarAccionTemporal(tabLogout);
                var resultado = MessageBox.Show("¿Está seguro de cerrar sesión?", "Cerrar sesión", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (resultado == DialogResult.OK)
                    CerrarSesion();
                else
                    RestaurarSeleccionContenido();

                return;
            }

            if (tabSeleccionada == tabInicio)
                _seccionExpandida = null;
            else
                ExpandirSeccionDeTab(tabSeleccionada);

            _tabSeleccionada = tabSeleccionada;
            _ultimaVistaContenido = tabSeleccionada;
            ActualizarEstadoSecciones();
            ActualizarEstadoMenu();

            // Muestra el contenido correspondiente a la tab seleccionada, creando el control si es necesario
            if (tabSeleccionada == tabInicio)
            {
                Text = "RestFlow - Inicio";
                MostrarControl(panelInicio);
            }
            else if (tabSeleccionada == tabUsuarios)
                AbrirControlEnTab(tabUsuarios, () => new UserControlUsuarios());
            else if (tabSeleccionada == tabReservas)
                AbrirControlEnTab(tabReservas, () => new UserControlReservas());
            else if (tabSeleccionada == tabClientes)
                AbrirControlEnTab(tabClientes, () => new UserControlClientes());
            else if (tabSeleccionada == tabFacturacion)
                AbrirControlEnTab(tabFacturacion, () => new UserControlFacturacion());
            else if (tabSeleccionada == tabPagos)
                AbrirControlEnTab(tabPagos, () => new UserControlPagos());
            else if (tabSeleccionada == tabMesas)
                AbrirControlEnTab(tabMesas, () => new UserControlMesas());
            else if (tabSeleccionada == tabPedidos)
                AbrirControlEnTab(tabPedidos, () => new UserControlPedidos());
            else if (tabSeleccionada == tabMenu)
                AbrirControlEnTab(tabMenu, () => new UserControlItemsMenu());
            else if (tabSeleccionada == tabCocina)
                AbrirControlEnTab(tabCocina, () => new UserControlCocina());
            else if (tabSeleccionada == tabStock)
                AbrirControlEnTab(tabStock, () => new UserControlStock());
            else if (tabSeleccionada == tabInsumos)
                AbrirControlEnTab(tabInsumos, () => new UserControlInsumos());
            else if (tabSeleccionada == tabRecetas)
                AbrirControlEnTab(tabRecetas, () => new UserControlRecetas());
            else if (tabSeleccionada == tabProveedores)
                AbrirControlEnTab(tabProveedores, () => new UserControlProveedores());
            else if (tabSeleccionada == tabOrdenesCompra)
                AbrirControlEnTab(tabOrdenesCompra, () => new UserControlOrdenesCompra());
            else if (tabSeleccionada == tabDashboard)
                AbrirControlEnTab(tabDashboard, () => new UserControlReportes());
            else if (tabSeleccionada == tabBitacora)
                AbrirControlEnTab(tabBitacora, () => new UserControlBitacora());
            else if (tabSeleccionada == tabPermisos)
                AbrirControlEnTab(tabPermisos, () => new UserControlPermisos());
            else if (tabSeleccionada == tabBackupRestore)
                AbrirControlEnTab(tabBackupRestore, () => new UserControlBackup());
        }

        /// <summary>
        /// Marca la acción de seleccionar una tab específica temporalmente, actualizando el estado de las secciones y el menú
        /// </summary>
        /// <param name="tabAccion"></param>
        private void MarcarAccionTemporal(TabPage tabAccion)
        {
            _tabSeleccionada = tabAccion;
            ActualizarEstadoSecciones();
            ActualizarEstadoMenu();
        }

        /// <summary>
        /// Restaura la selección de contenido a la última vista de contenido válida (o al inicio si no hay ninguna)
        /// actualizando el estado de las secciones y el menú
        /// </summary>
        private void RestaurarSeleccionContenido()
        {
            _tabSeleccionada = _ultimaVistaContenido ?? tabInicio;
            if (_tabSeleccionada == tabInicio)
                _seccionExpandida = null;
            else
                ExpandirSeccionDeTab(_tabSeleccionada);

            ActualizarEstadoSecciones();
            ActualizarEstadoMenu();
        }

        /// <summary>
        /// Cierra la sesión del usuario actual, registrando el logout y mostrando el formulario de login nuevamente
        /// </summary>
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
            if (_logoutRegistrado) return;

            _logoutRegistrado = true;

            try
            {
                _controlador.RegistrarLogout();
            }
            catch (Exception)
            {
                // No bloquea el cierre de sesión si la bitácora no está disponible.
            }
        }

        private void ActualizarEstadoMenu()
        {   // Actualiza el estilo de los botones del menú lateral según la tab seleccionada
            foreach (var item in _botonesMenu)
            {
                var seleccionado = item.Key == _tabSeleccionada;
                item.Value.BackColor = seleccionado ? RestFlowTheme.GridSelectionBackColor : Color.White;
                item.Value.ForeColor = RestFlowTheme.ColorTexto;
                item.Value.Font = seleccionado ? RestFlowTheme.FontBoldControl : RestFlowTheme.FontControl;
            }
        }

        private void AbrirControlEnTab(TabPage tab, Func<UserControl> crearControl)
        {   // Crea y muestra el control correspondiente a la tab seleccionada, agregándolo al panel de contenido
            var control = crearControl();
            control.Dock = DockStyle.Fill;
            control.Margin = Padding.Empty;
            control.BackColor = RestFlowTheme.FormBackColor;
            Text = "RestFlow - " + tab.Text;
            MostrarControl(control);
        }

        private void MostrarControl(Control control)
        {   // Muestra el control en el panel de contenido, eliminando el control anterior si es necesario y actualizando la vista actual
            if (control == null || _vistaActual == control) return;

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
        {   // Muestra un panel blanco temporal mientras se carga el nuevo control, para evitar parpadeos o contenido residual
            if (!panelContenido.IsHandleCreated)
            {
                return;
            }

            panelPantallaBlanca.Visible = true;
            panelPantallaBlanca.BringToFront();
            panelPantallaBlanca.Refresh();
            Application.DoEvents();
        }

        /// <summary>
        /// Método que se genera de forma automática en los WinForms (lo ignoro ya que se genera el menú de forma dinámica)
        /// </summary>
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
