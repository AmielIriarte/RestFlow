using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BE;
using CTRL_UI;
using MaterialSkin.Controls;

namespace UI
{
    public partial class UserControlReportes : RestFlowUserControl
    {
        public UserControlReportes()
        {
            InitializeComponent();
            ConfigurarDashboardUi();
            ConfigurarGrids();
            AjustarLayoutResponsive(true);
        }

        private readonly CtrlReportes _controlador;
        private readonly TabControl tabsReportes = new TabControl();
        private readonly TabPage tabDashboard = new TabPage("Dashboard");
        private readonly TabPage tabDetalle = new TabPage("Detalle");
        private readonly Chart chartVentas = new Chart();
        private readonly Chart chartClientes = new Chart();
        private readonly Chart chartProductosMas = new Chart();
        private readonly Chart chartProveedores = new Chart();
        private readonly Chart chartCategorias = new Chart();
        private readonly Chart chartClientesHorario = new Chart();
        private readonly MaterialLabel lblRango = new MaterialLabel();
        private readonly MaterialLabel lblDesde = new MaterialLabel();
        private readonly MaterialLabel lblHasta = new MaterialLabel();
        private readonly MaterialComboBox comboRango = new MaterialComboBox();
        private readonly DateTimePicker dtpDesde = new DateTimePicker();
        private readonly DateTimePicker dtpHasta = new DateTimePicker();
        private readonly MaterialButton btnAplicarFiltro = new MaterialButton();
        private readonly MaterialLabel lblOrden = new MaterialLabel();
        private readonly MaterialLabel lblEstado = new MaterialLabel();
        private readonly MaterialLabel lblMetodo = new MaterialLabel();
        private readonly MaterialLabel lblLimite = new MaterialLabel();
        private readonly MaterialLabel lblClienteFiltro = new MaterialLabel();
        private readonly MaterialComboBox comboOrden = new MaterialComboBox();
        private readonly MaterialComboBox comboEstado = new MaterialComboBox();
        private readonly MaterialComboBox comboMetodo = new MaterialComboBox();
        private readonly MaterialComboBox comboLimite = new MaterialComboBox();
        private readonly MaterialComboBox comboClienteFiltro = new MaterialComboBox();
        private readonly TabControl tabsDetalle = new TabControl();
        private readonly TabPage tabFinanzas = new TabPage("Finanzas");
        private readonly TabPage tabVentasDetalle = new TabPage("Ventas / Clientes");
        private readonly TabPage tabOperacion = new TabPage("Operacion");
        private readonly TabPage tabStock = new TabPage("Stock");
        private readonly TabPage tabReservas = new TabPage("Reservas");
        private readonly TabPage tabRentabilidad = new TabPage("Rentabilidad");
        private readonly DataGridView gridProductos = new DataGridView();
        private readonly DataGridView gridClientesDetalle = new DataGridView();
        private readonly DataGridView gridPagosMetodo = new DataGridView();
        private readonly DataGridView gridHorarios = new DataGridView();
        private readonly DataGridView gridRentabilidad = new DataGridView();
        private readonly DataGridView gridReservasPeriodo = new DataGridView();
        private readonly MaterialLabel lblProductosTitulo = new MaterialLabel();
        private readonly MaterialLabel lblClientesDetalleTitulo = new MaterialLabel();
        private readonly MaterialLabel lblPagosMetodoTitulo = new MaterialLabel();
        private readonly MaterialLabel lblHorariosTitulo = new MaterialLabel();
        private readonly MaterialLabel lblRentabilidadTitulo = new MaterialLabel();
        private readonly MaterialLabel lblReservasPeriodoTitulo = new MaterialLabel();
        private bool _dashboardConfigurado;

        public UserControlReportes(UsuarioBE usuario) : this()
        {
            _controlador = new CtrlReportes();
            CargarClientesFiltro();
            CargarReportes();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AjustarLayoutResponsive();
        }

        private void ConfigurarDashboardUi()
        {
            if (_dashboardConfigurado)
                return;

            _dashboardConfigurado = true;

            ConfigurarFiltroFechas();
            ConfigurarFiltrosAvanzados();
            ConfigurarTabs();
            ConfigurarCharts();
        }

        private void ConfigurarFiltroFechas()
        {
            lblRango.Text = "Rango";
            lblDesde.Text = "Desde";
            lblHasta.Text = "Hasta";

            comboRango.AutoResize = false;
            comboRango.DropDownStyle = ComboBoxStyle.DropDownList;
            comboRango.DrawMode = DrawMode.OwnerDrawVariable;
            comboRango.FormattingEnabled = true;
            comboRango.IntegralHeight = false;
            comboRango.ItemHeight = 29;
            comboRango.Size = new Size(170, 35);
            comboRango.UseTallSize = false;
            comboRango.Items.AddRange(new object[] { "Hoy", "Ultimos 7 dias", "Ultimos 30 dias", "Personalizado" });
            comboRango.SelectedIndex = 2;
            comboRango.SelectedIndexChanged += ComboRango_SelectedIndexChanged;

            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Size = new Size(110, 22);
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Size = new Size(110, 22);

            btnAplicarFiltro.Text = "Aplicar";
            btnAplicarFiltro.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAplicarFiltro.Type = MaterialButton.MaterialButtonType.Contained;
            btnAplicarFiltro.Size = new Size(78, 36);
            btnAplicarFiltro.Click += BtnAplicarFiltro_Click;

            Controls.Add(lblRango);
            Controls.Add(comboRango);
            Controls.Add(lblDesde);
            Controls.Add(dtpDesde);
            Controls.Add(lblHasta);
            Controls.Add(dtpHasta);
            Controls.Add(btnAplicarFiltro);

            AplicarRangoSeleccionado();
        }

        private void ConfigurarFiltrosAvanzados()
        {
            lblOrden.AutoSize = true;
            lblEstado.AutoSize = true;
            lblMetodo.AutoSize = true;
            lblLimite.AutoSize = true;
            lblClienteFiltro.AutoSize = true;
            lblOrden.Text = "Orden";
            lblEstado.Text = "Estado";
            lblMetodo.Text = "Medio de pago";
            lblLimite.Text = "Mostrar";
            lblClienteFiltro.Text = "Cliente";

            ConfigurarComboFiltro(comboOrden, 180, new[]
            {
                "Mayor a menor", "Menor a mayor", "Alfabetico A-Z", "Alfabetico Z-A"
            });
            ConfigurarComboFiltro(comboEstado, 135, new[]
            {
                "Todos", FacturaBE.EstadoPendiente, FacturaBE.EstadoParcial, FacturaBE.EstadoPagada
            });
            ConfigurarComboFiltro(comboMetodo, 145, new[]
            {
                "Todos", "Efectivo", "Tarjeta", "Transferencia"
            });
            ConfigurarComboFiltro(comboLimite, 95, new[] { "Top 5", "Top 10", "Top 20", "Todos" });
            ConfigurarComboFiltro(comboClienteFiltro, 220, Array.Empty<string>());

            comboOrden.SelectedIndex = 0;
            comboEstado.SelectedIndex = 0;
            comboMetodo.SelectedIndex = 0;
            comboLimite.SelectedIndex = 1;

            comboOrden.SelectedIndexChanged += FiltroAvanzado_SelectedIndexChanged;
            comboEstado.SelectedIndexChanged += FiltroAvanzado_SelectedIndexChanged;
            comboMetodo.SelectedIndexChanged += FiltroAvanzado_SelectedIndexChanged;
            comboLimite.SelectedIndexChanged += FiltroAvanzado_SelectedIndexChanged;
            comboClienteFiltro.SelectedIndexChanged += FiltroAvanzado_SelectedIndexChanged;

            Controls.Add(lblOrden);
            Controls.Add(comboOrden);
            Controls.Add(lblEstado);
            Controls.Add(comboEstado);
            Controls.Add(lblMetodo);
            Controls.Add(comboMetodo);
            Controls.Add(lblLimite);
            Controls.Add(comboLimite);
            Controls.Add(lblClienteFiltro);
            Controls.Add(comboClienteFiltro);
        }

        private void CargarClientesFiltro()
        {
            var opciones = new List<ClienteFiltroReporteOpcion>
            {
                new ClienteFiltroReporteOpcion(0, "Todos")
            };

            opciones.AddRange(_controlador.ObtenerClientesDisponibles()
                .Select(c => new ClienteFiltroReporteOpcion(c.Id, c.Nombre)));

            comboClienteFiltro.DataSource = opciones;
            comboClienteFiltro.DisplayMember = "Nombre";
            comboClienteFiltro.ValueMember = "Id";
            comboClienteFiltro.SelectedIndex = 0;
        }

        private static void ConfigurarComboFiltro(MaterialComboBox combo, int ancho, string[] opciones)
        {
            combo.AutoResize = false;
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.DrawMode = DrawMode.OwnerDrawVariable;
            combo.FormattingEnabled = true;
            combo.IntegralHeight = false;
            combo.ItemHeight = 29;
            combo.Size = new Size(ancho, 35);
            combo.UseTallSize = false;
            combo.Items.AddRange(opciones);
        }

        private void ConfigurarTabs()
        {
            tabsReportes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabsReportes.TabPages.Add(tabDashboard);
            tabsReportes.TabPages.Add(tabDetalle);
            Controls.Add(tabsReportes);

            tabDashboard.BackColor = RestFlowTheme.FormBackColor;
            tabDashboard.AutoScroll = true;
            tabDetalle.BackColor = RestFlowTheme.FormBackColor;
            tabsDetalle.Dock = DockStyle.Fill;
            tabsDetalle.TabPages.AddRange(new[] { tabFinanzas, tabVentasDetalle, tabRentabilidad, tabOperacion, tabStock, tabReservas });
            tabDetalle.Controls.Add(tabsDetalle);

            ConfigurarPaginaDetalle(tabFinanzas, lblFacturacionTitulo, gridFacturacion, lblPagosMetodoTitulo, gridPagosMetodo);
            ConfigurarPaginaDetalle(tabVentasDetalle, lblProductosTitulo, gridProductos, lblClientesDetalleTitulo, gridClientesDetalle);
            ConfigurarPaginaUnica(tabRentabilidad, lblRentabilidadTitulo, gridRentabilidad);
            ConfigurarPaginaDetalle(tabOperacion, lblPedidosTitulo, gridPedidos, lblHorariosTitulo, gridHorarios);
            ConfigurarPaginaDetalle(tabStock, lblStockTitulo, gridStock, lblComprasTitulo, gridCompras);
            ConfigurarPaginaUnica(tabReservas, lblReservasPeriodoTitulo, gridReservasPeriodo);

            lblFacturacionTitulo.Text = "Facturacion detallada";
            lblPagosMetodoTitulo.Text = "Cobros por medio de pago";
            lblProductosTitulo.Text = "Platos mas consumidos";
            lblClientesDetalleTitulo.Text = "Comportamiento de clientes";
            lblRentabilidadTitulo.Text = "Margen estimado según ventas, recetas y costos actuales";
            lblPedidosTitulo.Text = "Pedidos por estado";
            lblHorariosTitulo.Text = "Actividad por horario";
            lblStockTitulo.Text = "Estado valorizado del stock";
            lblReservasPeriodoTitulo.Text = "Reservas por mes";
            lblComprasTitulo.Text = "Reposición";
        }

        private static void ConfigurarPaginaDetalle(
            TabPage pagina,
            MaterialLabel tituloSuperior,
            DataGridView gridSuperior,
            MaterialLabel tituloInferior,
            DataGridView gridInferior)
        {
            pagina.BackColor = RestFlowTheme.FormBackColor;
            tituloSuperior.AutoSize = true;
            tituloInferior.AutoSize = true;
            pagina.Controls.Add(tituloSuperior);
            pagina.Controls.Add(gridSuperior);
            pagina.Controls.Add(tituloInferior);
            pagina.Controls.Add(gridInferior);
        }

        private static void ConfigurarPaginaUnica(TabPage pagina, MaterialLabel titulo, DataGridView grid)
        {
            pagina.BackColor = RestFlowTheme.FormBackColor;
            titulo.AutoSize = true;
            pagina.Controls.Add(titulo);
            pagina.Controls.Add(grid);
        }

        private void ConfigurarCharts()
        {
            ConfigurarChart(chartVentas, "Ventas valorizadas", SeriesChartType.Column);
            ConfigurarChart(chartClientes, "Clientes que mas compraron", SeriesChartType.Pie);
            ConfigurarChart(chartProductosMas, "Platos mas consumidos", SeriesChartType.Bar);
            ConfigurarChart(chartProveedores, "Compras por proveedor", SeriesChartType.Column);
            ConfigurarChart(chartCategorias, "Distribución de ventas por categoría", SeriesChartType.Pie);
            ConfigurarChart(chartClientesHorario, "Clientes por horario", SeriesChartType.Column);

            tabDashboard.Controls.Add(chartVentas);
            tabDashboard.Controls.Add(chartClientes);
            tabDashboard.Controls.Add(chartProductosMas);
            tabDashboard.Controls.Add(chartProveedores);
            tabDashboard.Controls.Add(chartCategorias);
            tabDashboard.Controls.Add(chartClientesHorario);
        }

        private void ConfigurarChart(Chart chart, string titulo, SeriesChartType tipo)
        {
            chart.BackColor = Color.White;
            chart.BorderlineColor = Color.FromArgb(230, 230, 230);
            chart.BorderlineDashStyle = ChartDashStyle.Solid;

            chart.ChartAreas.Clear();
            var area = new ChartArea("MainArea");
            area.BackColor = Color.White;
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = tipo == SeriesChartType.Pie ? 0 : -35;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(235, 235, 235);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(235, 235, 235);
            chart.ChartAreas.Add(area);

            chart.Legends.Clear();
            chart.Legends.Add(new Legend("MainLegend"));
            chart.Titles.Clear();
            chart.Titles.Add(titulo);
        }

        private void AjustarLayoutResponsive(bool forzarEnDisenio = false)
        {
            if ((!forzarEnDisenio && EnModoDisenio) || !_dashboardConfigurado || gridFacturacion == null || gridPedidos == null || gridStock == null || gridCompras == null)
                return;

            const int margen = 20;
            const int separacion = 12;
            const int separacionGrande = 24;
            var anchoDisponible = Math.Max(900, Width - (margen * 2));

            var anchoFilaFecha = lblRango.Width + comboRango.Width + lblDesde.Width + dtpDesde.Width
                + lblHasta.Width + dtpHasta.Width + btnAplicarFiltro.Width + (separacion * 6);
            var xFecha = Math.Max(lblTitulo.Right + 30, Width - margen - anchoFilaFecha);
            var yFecha = 14;

            lblRango.Location = new Point(xFecha, yFecha + 10);
            comboRango.Location = new Point(lblRango.Right + separacion, yFecha);
            lblDesde.Location = new Point(comboRango.Right + separacion, yFecha + 10);
            dtpDesde.Location = new Point(lblDesde.Right + 8, yFecha + 8);
            lblHasta.Location = new Point(dtpDesde.Right + separacion, yFecha + 10);
            dtpHasta.Location = new Point(lblHasta.Right + 8, yFecha + 8);
            btnAplicarFiltro.Location = new Point(dtpHasta.Right + separacion, yFecha - 2);

            var filaResumen1Bottom = PosicionarControlesEnFila(
                new Control[] { lblFacturado, lblCobrado, lblPendiente },
                64,
                margen,
                Width - margen,
                separacionGrande,
                6);
            var filaResumen2Bottom = PosicionarControlesEnFila(
                new Control[] { lblFacturas, lblPedidos, lblStock, lblCompras },
                filaResumen1Bottom + 6,
                margen,
                Width - margen,
                separacionGrande,
                6);

            var botonesY = filaResumen2Bottom + 14;
            btnExportar.Location = new Point(margen, botonesY);

            var filtrosY = btnExportar.Bottom + 16;
            var xFiltro = margen;
            PosicionarParFiltro(lblOrden, comboOrden, ref xFiltro, ref filtrosY, margen, Width - margen, separacion, 12);
            PosicionarParFiltro(lblEstado, comboEstado, ref xFiltro, ref filtrosY, margen, Width - margen, separacion, 12);
            PosicionarParFiltro(lblMetodo, comboMetodo, ref xFiltro, ref filtrosY, margen, Width - margen, separacion, 12);
            PosicionarParFiltro(lblLimite, comboLimite, ref xFiltro, ref filtrosY, margen, Width - margen, separacion, 12);
            PosicionarParFiltro(lblClienteFiltro, comboClienteFiltro, ref xFiltro, ref filtrosY, margen, Width - margen, separacion, 12);
            var filtrosBottom = Math.Max(
                Math.Max(comboOrden.Bottom, comboEstado.Bottom),
                Math.Max(Math.Max(comboMetodo.Bottom, comboLimite.Bottom), comboClienteFiltro.Bottom));

            tabsReportes.Location = new Point(margen, filtrosBottom + 16);
            tabsReportes.Size = new Size(anchoDisponible, Math.Max(320, Height - tabsReportes.Top - 22));

            AjustarCharts();
            AjustarDetalle();
        }

        private static int PosicionarControlesEnFila(
            Control[] controles,
            int y,
            int inicioX,
            int limiteX,
            int separacionHorizontal,
            int separacionVertical)
        {
            var x = inicioX;
            var baseY = y;
            var altoFila = 0;

            foreach (var control in controles)
            {
                if (x > inicioX && x + control.Width > limiteX)
                {
                    x = inicioX;
                    y = baseY + altoFila + separacionVertical;
                    baseY = y;
                    altoFila = 0;
                }

                control.Location = new Point(x, y);
                x = control.Right + separacionHorizontal;
                altoFila = Math.Max(altoFila, control.Height);
            }

            return baseY + altoFila;
        }

        private static void PosicionarParFiltro(
            Control etiqueta,
            Control combo,
            ref int x,
            ref int y,
            int inicioX,
            int limiteX,
            int separacionHorizontal,
            int separacionVertical)
        {
            var anchoPar = etiqueta.Width + separacionHorizontal + combo.Width;
            if (x > inicioX && x + anchoPar > limiteX)
            {
                x = inicioX;
                y += combo.Height + separacionVertical;
            }

            etiqueta.Location = new Point(x, y + 10);
            combo.Location = new Point(etiqueta.Right + separacionHorizontal, y);
            x = combo.Right + (separacionHorizontal * 2);
        }

        private void AjustarCharts()
        {
            if (tabDashboard.ClientSize.Width <= 0)
                return;

            const int margen = 12;
            const int separacion = 16;
            var anchoColumna = Math.Max(420, (tabDashboard.ClientSize.Width - (margen * 2) - separacion) / 2);
            var altoChart = Math.Max(200, Math.Min(260, (tabDashboard.ClientSize.Height - 72) / 2));
            var altoGrande = Math.Max(250, altoChart + 40);
            var segundaColumnaX = margen + anchoColumna + separacion;
            var segundaFilaY = margen + altoChart + separacion;
            var terceraFilaY = segundaFilaY + altoChart + separacion;
            var cuartaFilaY = terceraFilaY + altoGrande + separacion;
            var anchoCompleto = anchoColumna * 2 + separacion;

            chartVentas.SetBounds(margen, margen, anchoColumna, altoChart);
            chartClientes.SetBounds(segundaColumnaX, margen, anchoColumna, altoChart);
            chartProveedores.SetBounds(margen, segundaFilaY, anchoColumna, altoChart);
            chartCategorias.SetBounds(segundaColumnaX, segundaFilaY, anchoColumna, altoChart);
            chartProductosMas.SetBounds(margen, terceraFilaY, anchoCompleto, altoGrande);
            chartClientesHorario.SetBounds(margen, cuartaFilaY, anchoCompleto, altoChart);
            tabDashboard.AutoScrollMinSize = new Size(0, cuartaFilaY + altoChart + margen);
        }

        private void AjustarDetalle()
        {
            AjustarPaginaDetalle(tabFinanzas, lblFacturacionTitulo, gridFacturacion, lblPagosMetodoTitulo, gridPagosMetodo);
            AjustarPaginaDetalle(tabVentasDetalle, lblProductosTitulo, gridProductos, lblClientesDetalleTitulo, gridClientesDetalle);
            AjustarPaginaUnica(tabRentabilidad, lblRentabilidadTitulo, gridRentabilidad);
            AjustarPaginaDetalle(tabOperacion, lblPedidosTitulo, gridPedidos, lblHorariosTitulo, gridHorarios);
            AjustarPaginaDetalle(tabStock, lblStockTitulo, gridStock, lblComprasTitulo, gridCompras);
            AjustarPaginaUnica(tabReservas, lblReservasPeriodoTitulo, gridReservasPeriodo);
        }

        private static void AjustarPaginaDetalle(
            TabPage pagina,
            Control tituloSuperior,
            Control gridSuperior,
            Control tituloInferior,
            Control gridInferior)
        {
            const int margen = 12;
            const int espacioTitulo = 30;
            const int separacion = 16;
            var altoGrid = Math.Max(150, (pagina.ClientSize.Height - 92) / 2);
            var ancho = Math.Max(600, pagina.ClientSize.Width - (margen * 2));
            var segundoTituloY = margen + espacioTitulo + altoGrid + separacion;

            tituloSuperior.Location = new Point(margen, margen);
            gridSuperior.SetBounds(margen, margen + espacioTitulo, ancho, altoGrid);
            tituloInferior.Location = new Point(margen, segundoTituloY);
            gridInferior.SetBounds(margen, segundoTituloY + espacioTitulo, ancho, altoGrid);
        }

        private static void AjustarPaginaUnica(TabPage pagina, Control titulo, Control grid)
        {
            const int margen = 12;
            const int espacioTitulo = 30;
            var ancho = Math.Max(600, pagina.ClientSize.Width - (margen * 2));
            var alto = Math.Max(220, pagina.ClientSize.Height - espacioTitulo - (margen * 2));

            titulo.Location = new Point(margen, margen);
            grid.SetBounds(margen, margen + espacioTitulo, ancho, alto);
        }

        private void ConfigurarGrids()
        {
            ConfigurarGridFacturacion();
            ConfigurarGridPedidos();
            ConfigurarGridStock();
            ConfigurarGridCompras();
            ConfigurarGridProductos();
            ConfigurarGridClientes();
            ConfigurarGridPagosMetodo();
            ConfigurarGridHorarios();
            ConfigurarGridRentabilidad();
            ConfigurarGridReservasPeriodo();
            AplicarEstiloGridsReportes();
        }

        private void CargarReportes()
        {
            if (_controlador == null)
                return;

            try
            {
                var filtro = ObtenerFiltroSeleccionado();

                CargarResumen(filtro);
                CargarDashboard(filtro);
                gridFacturacion.DataSource = _controlador.ObtenerFacturacion(filtro);
                gridPedidos.DataSource = _controlador.ObtenerPedidosPorEstado(filtro);
                gridStock.DataSource = _controlador.ObtenerStockDetalle(filtro);
                gridCompras.DataSource = _controlador.ObtenerCompras(filtro);
                gridProductos.DataSource = _controlador.ObtenerProductosVendidosDetalle(filtro);
                gridClientesDetalle.DataSource = _controlador.ObtenerClientesDetalle(filtro);
                gridPagosMetodo.DataSource = _controlador.ObtenerPagosPorMetodo(filtro);
                gridHorarios.DataSource = _controlador.ObtenerActividadHoraria(filtro);
                gridRentabilidad.DataSource = _controlador.ObtenerRentabilidadProductos(filtro);
                gridReservasPeriodo.DataSource = _controlador.ObtenerReservasPorPeriodo(filtro);
                AjustarLayoutResponsive();
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar reportes", ex.Message);
            }
        }

        private void CargarResumen(ReporteFiltroDTO filtro)
        {
            var resumen = _controlador.ObtenerResumen(filtro);
            lblFacturado.Text = $"Facturado: ${resumen.TotalFacturado:N2}";
            lblCobrado.Text = $"Cobrado: ${resumen.TotalCobrado:N2}";
            lblPendiente.Text = $"Pendiente: ${resumen.TotalPendiente:N2}";
            lblFacturas.Text = $"Facturas: {resumen.CantidadFacturas} | Pagadas/Pendientes: {resumen.FacturasPagadas}/{resumen.FacturasPendientes}";
            lblPedidos.Text = $"Pedidos activos/completados: {resumen.PedidosActivos}/{resumen.PedidosCompletados}";
            lblStock.Text = $"Stock bajo: {resumen.StockBajo}";
            lblCompras.Text = $"Órdenes de compra pendientes/recibidas: {resumen.OrdenesPendientes}/{resumen.OrdenesRecibidas}";
        }

        private void CargarDashboard(ReporteFiltroDTO filtro)
        {
            CargarSerie(chartVentas, "Ventas", SeriesChartType.Column, _controlador.ObtenerVentasPorFecha(filtro), p => p.Valor);
            CargarSerie(chartClientes, "Clientes", SeriesChartType.Pie, _controlador.ObtenerClientesTop(filtro), p => p.Valor);
            CargarSerie(chartProductosMas, "Cantidad", SeriesChartType.Bar, _controlador.ObtenerProductosMasVendidos(filtro), p => p.Cantidad);
            CargarSerie(chartProveedores, "Compras", SeriesChartType.Column, _controlador.ObtenerProveedoresTop(filtro), p => p.Valor);
            CargarSerie(chartCategorias, "Ventas", SeriesChartType.Pie, _controlador.ObtenerVentasPorCategoria(filtro), p => p.Valor);
            CargarSerie(chartClientesHorario, "Clientes", SeriesChartType.Column, _controlador.ObtenerClientesPorHorario(filtro), p => p.Cantidad);
        }

        private void CargarSerie(Chart chart, string nombreSerie, SeriesChartType tipo, List<DashboardPuntoDTO> puntos, Func<DashboardPuntoDTO, decimal> obtenerValor)
        {
            chart.Series.Clear();
            var serie = chart.Series.Add(nombreSerie);
            serie.ChartType = tipo;
            serie.IsValueShownAsLabel = true;
            serie.ChartArea = "MainArea";

            if (tipo == SeriesChartType.Pie)
                serie["PieLabelStyle"] = "Outside";

            if (puntos == null || puntos.Count == 0)
            {
                serie.Points.AddXY("Sin datos", 0);
                return;
            }

            foreach (var punto in puntos)
            {
                var valor = (double)obtenerValor(punto);
                var indice = serie.Points.AddXY(punto.Etiqueta, valor);
                serie.Points[indice].ToolTip = $"{punto.Etiqueta}: {valor:N2}";
            }
        }

        private void ConfigurarGridFacturacion()
        {
            gridFacturacion.AutoGenerateColumns = false;
            gridFacturacion.Columns.Clear();
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Factura", DataPropertyName = "Columna1", Width = 110 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cliente", DataPropertyName = "Columna2", Width = 160 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pedido", DataPropertyName = "Columna3", Width = 80 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Subtotal", DataPropertyName = "Columna4", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Descuento", DataPropertyName = "Columna5", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna6", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cobrado", DataPropertyName = "Columna7", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pendiente", DataPropertyName = "Columna8", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna9", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Columna10", Width = 130 });
        }

        private void ConfigurarGridPedidos()
        {
            gridPedidos.AutoGenerateColumns = false;
            gridPedidos.Columns.Clear();
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna1", Width = 140 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pedidos", DataPropertyName = "Columna2", Width = 90 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Items", DataPropertyName = "Columna3", Width = 90 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna4", Width = 110 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ticket promedio", DataPropertyName = "Columna5", Width = 120 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ultimo", DataPropertyName = "Columna6", Width = 140 });
        }

        private void ConfigurarGridStock()
        {
            gridStock.AutoGenerateColumns = false;
            gridStock.Columns.Clear();
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Insumo", DataPropertyName = "Columna1", Width = 160 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Actual", DataPropertyName = "Columna2", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Minimo", DataPropertyName = "Columna3", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Diferencia", DataPropertyName = "Columna4", Width = 90 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidad", DataPropertyName = "Columna5", Width = 90 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Costo unitario", DataPropertyName = "Columna6", Width = 110 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Valorizado", DataPropertyName = "Columna7", Width = 110 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna8", Width = 100 });
        }

        private void ConfigurarGridCompras()
        {
            gridCompras.AutoGenerateColumns = false;
            gridCompras.Columns.Clear();
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Orden", DataPropertyName = "Columna1", Width = 70 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Proveedor", DataPropertyName = "Columna2", Width = 150 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna3", Width = 100 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna4", Width = 90 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidades", DataPropertyName = "Columna5", Width = 90 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Insumos", DataPropertyName = "Columna6", Width = 90 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Columna7", Width = 130 });
        }

        private void ConfigurarGridProductos()
        {
            PrepararGrid(gridProductos);
            gridProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Plato", DataPropertyName = "Columna1", Width = 220 });
            gridProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidades", DataPropertyName = "Columna2", Width = 90 });
            gridProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ingresos", DataPropertyName = "Columna3", Width = 110 });
            gridProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio promedio", DataPropertyName = "Columna4", Width = 120 });
            gridProductos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "% ventas", DataPropertyName = "Columna5", Width = 90 });
        }

        private void ConfigurarGridClientes()
        {
            PrepararGrid(gridClientesDetalle);
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cliente", DataPropertyName = "Columna1", Width = 200 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Facturas", DataPropertyName = "Columna2", Width = 85 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Comprado", DataPropertyName = "Columna3", Width = 105 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cobrado", DataPropertyName = "Columna4", Width = 105 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pendiente", DataPropertyName = "Columna5", Width = 105 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ticket promedio", DataPropertyName = "Columna6", Width = 120 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ultima compra", DataPropertyName = "Columna7", Width = 140 });
            gridClientesDetalle.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Contacto", DataPropertyName = "Columna8", Width = 200 });
        }

        private void ConfigurarGridPagosMetodo()
        {
            PrepararGrid(gridPagosMetodo);
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Medio", DataPropertyName = "Columna1", Width = 150 });
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Operaciones", DataPropertyName = "Columna2", Width = 95 });
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cobrado", DataPropertyName = "Columna3", Width = 110 });
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Promedio", DataPropertyName = "Columna4", Width = 110 });
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "% cobros", DataPropertyName = "Columna5", Width = 90 });
            gridPagosMetodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ultimo pago", DataPropertyName = "Columna6", Width = 140 });
        }

        private void ConfigurarGridHorarios()
        {
            PrepararGrid(gridHorarios);
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Horario", DataPropertyName = "Columna1", Width = 130 });
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Clientes", DataPropertyName = "Columna2", Width = 90 });
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pedidos", DataPropertyName = "Columna3", Width = 90 });
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Items", DataPropertyName = "Columna4", Width = 90 });
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ventas", DataPropertyName = "Columna5", Width = 110 });
            gridHorarios.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ticket promedio", DataPropertyName = "Columna6", Width = 120 });
        }

        private void ConfigurarGridRentabilidad()
        {
            PrepararGrid(gridRentabilidad);
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Producto", DataPropertyName = "Columna1", Width = 220 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidades", DataPropertyName = "Columna2", Width = 90 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ingresos", DataPropertyName = "Columna3", Width = 110 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Costo unitario", DataPropertyName = "Columna4", Width = 120 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Costo total", DataPropertyName = "Columna5", Width = 110 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Margen", DataPropertyName = "Columna6", Width = 110 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "% margen", DataPropertyName = "Columna7", Width = 90 });
            gridRentabilidad.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna8", Width = 130 });
        }

        private void ConfigurarGridReservasPeriodo()
        {
            PrepararGrid(gridReservasPeriodo);
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Periodo", DataPropertyName = "Columna1", Width = 110 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Reservas", DataPropertyName = "Columna2", Width = 90 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Confirmadas", DataPropertyName = "Columna3", Width = 100 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pendientes", DataPropertyName = "Columna4", Width = 100 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Canceladas", DataPropertyName = "Columna5", Width = 100 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Clientes", DataPropertyName = "Columna6", Width = 90 });
            gridReservasPeriodo.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Prom. personas", DataPropertyName = "Columna7", Width = 120 });
        }

        private void AplicarEstiloGridsReportes()
        {
            foreach (var grid in ObtenerGridsReportes())
                RestFlowUserControl.ConfigurarGrilla(grid);
        }

        private IEnumerable<DataGridView> ObtenerGridsReportes()
        {
            yield return gridFacturacion;
            yield return gridPagosMetodo;
            yield return gridProductos;
            yield return gridClientesDetalle;
            yield return gridRentabilidad;
            yield return gridPedidos;
            yield return gridHorarios;
            yield return gridStock;
            yield return gridCompras;
            yield return gridReservasPeriodo;
        }

        private static void PrepararGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.Columns.Clear();
        }

        private ReporteFiltroDTO ObtenerFiltroSeleccionado()
        {
            var orden = ReporteOrden.MayorAMenor;

            if (comboOrden.SelectedIndex == 1)
                orden = ReporteOrden.MenorAMayor;
            else if (comboOrden.SelectedIndex == 2)
                orden = ReporteOrden.AlfabeticoAZ;
            else if (comboOrden.SelectedIndex == 3)
                orden = ReporteOrden.AlfabeticoZA;

            var limites = new[] { 5, 10, 20, int.MaxValue };
            var indiceLimite = comboLimite.SelectedIndex < 0 ? 1 : comboLimite.SelectedIndex;

            return new ReporteFiltroDTO
            {
                Desde = dtpDesde.Value.Date,
                Hasta = dtpHasta.Value.Date,
                ClienteId = (comboClienteFiltro.SelectedItem as ClienteFiltroReporteOpcion)?.Id ?? 0,
                EstadoFactura = comboEstado.SelectedItem?.ToString() ?? "Todos",
                MetodoPago = comboMetodo.SelectedItem?.ToString() ?? "Todos",
                Orden = orden,
                Limite = limites[indiceLimite]
            };
        }

        private void AplicarRangoSeleccionado()
        {
            var hoy = DateTime.Today;
            var personalizado = comboRango.SelectedIndex == 3;

            if (comboRango.SelectedIndex == 0)
            {
                dtpDesde.Value = hoy;
                dtpHasta.Value = hoy;
            }
            else if (comboRango.SelectedIndex == 1)
            {
                dtpDesde.Value = hoy.AddDays(-6);
                dtpHasta.Value = hoy;
            }
            else if (comboRango.SelectedIndex == 2)
            {
                dtpDesde.Value = hoy.AddDays(-29);
                dtpHasta.Value = hoy;
            }

            dtpDesde.Enabled = personalizado;
            dtpHasta.Enabled = personalizado;
        }

        private void ComboRango_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarRangoSeleccionado();
            CargarReportes();
        }

        private void FiltroAvanzado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarReportes();
        }

        private void BtnAplicarFiltro_Click(object sender, EventArgs e)
        {
            CargarReportes();
        }

        private void BtnExportar_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Archivo CSV (*.csv)|*.csv";
                dialog.FileName = $"reportes_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                _controlador.ExportarCsv(dialog.FileName, ObtenerFiltroSeleccionado());
                MsgInfo("Exportación completa", "Reporte exportado correctamente.");
            }
        }

        /// <summary>
        /// Clase interna para representar una opción de cliente en el filtro de reportes.
        /// </summary>
        private class ClienteFiltroReporteOpcion
        {
            public ClienteFiltroReporteOpcion(int id, string nombre)
            {
                Id = id;
                Nombre = nombre;
            }

            public int Id { get; }
            public string Nombre { get; }
        }
    }
}
