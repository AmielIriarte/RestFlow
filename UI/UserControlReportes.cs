using System;
using System.Collections.Generic;
using System.Drawing;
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
        }

        private readonly CtrlReportes _controlador;
        private readonly TabControl tabsReportes = new TabControl();
        private readonly TabPage tabDashboard = new TabPage("Dashboard");
        private readonly TabPage tabDetalle = new TabPage("Detalle");
        private readonly Chart chartVentas = new Chart();
        private readonly Chart chartClientes = new Chart();
        private readonly Chart chartProductosMas = new Chart();
        private readonly Chart chartProveedores = new Chart();
        private readonly Chart chartFacturasEstado = new Chart();
        private readonly Chart chartClientesHorario = new Chart();
        private readonly MaterialLabel lblRango = new MaterialLabel();
        private readonly MaterialLabel lblDesde = new MaterialLabel();
        private readonly MaterialLabel lblHasta = new MaterialLabel();
        private readonly MaterialComboBox comboRango = new MaterialComboBox();
        private readonly DateTimePicker dtpDesde = new DateTimePicker();
        private readonly DateTimePicker dtpHasta = new DateTimePicker();
        private readonly MaterialButton btnAplicarFiltro = new MaterialButton();
        private bool _dashboardConfigurado;

        public UserControlReportes(UsuarioBE usuario)
        {
            _controlador = new CtrlReportes();

            InitializeComponent();
            ConfigurarDashboardUi();
            ConfigurarGrids();
            AjustarLayoutResponsive();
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

        private void ConfigurarTabs()
        {
            tabsReportes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabsReportes.TabPages.Add(tabDashboard);
            tabsReportes.TabPages.Add(tabDetalle);
            Controls.Add(tabsReportes);

            tabDashboard.BackColor = RestFlowTheme.FormBackColor;
            tabDashboard.AutoScroll = true;
            tabDetalle.BackColor = RestFlowTheme.FormBackColor;

            tabDetalle.Controls.Add(lblFacturacionTitulo);
            tabDetalle.Controls.Add(lblPedidosTitulo);
            tabDetalle.Controls.Add(lblStockTitulo);
            tabDetalle.Controls.Add(lblComprasTitulo);
            tabDetalle.Controls.Add(gridFacturacion);
            tabDetalle.Controls.Add(gridPedidos);
            tabDetalle.Controls.Add(gridStock);
            tabDetalle.Controls.Add(gridCompras);
        }

        private void ConfigurarCharts()
        {
            ConfigurarChart(chartVentas, "Ventas valorizadas", SeriesChartType.Column);
            ConfigurarChart(chartClientes, "Clientes que mas compraron", SeriesChartType.Pie);
            ConfigurarChart(chartProductosMas, "Productos mas vendidos", SeriesChartType.Bar);
            ConfigurarChart(chartProveedores, "Compras por proveedor", SeriesChartType.Column);
            ConfigurarChart(chartFacturasEstado, "Facturas por estado", SeriesChartType.Pie);
            ConfigurarChart(chartClientesHorario, "Clientes por horario", SeriesChartType.Column);

            tabDashboard.Controls.Add(chartVentas);
            tabDashboard.Controls.Add(chartClientes);
            tabDashboard.Controls.Add(chartProductosMas);
            tabDashboard.Controls.Add(chartProveedores);
            tabDashboard.Controls.Add(chartFacturasEstado);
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

        private void AjustarLayoutResponsive()
        {
            if (EnModoDisenio || !_dashboardConfigurado || gridFacturacion == null || gridPedidos == null || gridStock == null || gridCompras == null)
                return;

            const int margen = 20;
            var anchoDisponible = Math.Max(900, Width - (margen * 2));

            lblRango.Location = new Point(Math.Max(620, Width - 760), 24);
            comboRango.Location = new Point(lblRango.Right + 10, 14);
            lblDesde.Location = new Point(comboRango.Right + 12, 24);
            dtpDesde.Location = new Point(lblDesde.Right + 8, 22);
            lblHasta.Location = new Point(dtpDesde.Right + 12, 24);
            dtpHasta.Location = new Point(lblHasta.Right + 8, 22);
            btnAplicarFiltro.Location = new Point(dtpHasta.Right + 12, 12);

            tabsReportes.Location = new Point(margen, 168);
            tabsReportes.Size = new Size(anchoDisponible, Math.Max(420, Height - 190));

            AjustarCharts();
            AjustarDetalle();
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
            chartFacturasEstado.SetBounds(segundaColumnaX, segundaFilaY, anchoColumna, altoChart);
            chartProductosMas.SetBounds(margen, terceraFilaY, anchoCompleto, altoGrande);
            chartClientesHorario.SetBounds(margen, cuartaFilaY, anchoCompleto, altoChart);
            tabDashboard.AutoScrollMinSize = new Size(0, cuartaFilaY + altoChart + margen);
        }

        private void AjustarDetalle()
        {
            const int margen = 12;
            const int separacion = 18;
            var anchoColumna = Math.Max(420, (tabDetalle.ClientSize.Width - (margen * 2) - separacion) / 2);
            var altoSuperior = Math.Max(180, (tabDetalle.ClientSize.Height - 82) / 2);
            var yInferior = gridFacturacion.Top + altoSuperior + 46;
            var altoInferior = Math.Max(150, tabDetalle.ClientSize.Height - yInferior - 18);
            var segundaColumnaX = margen + anchoColumna + separacion;

            lblFacturacionTitulo.Location = new Point(margen, 12);
            gridFacturacion.Left = margen;
            gridFacturacion.Top = 40;
            gridFacturacion.Width = anchoColumna;
            gridFacturacion.Height = altoSuperior;

            lblPedidosTitulo.Location = new Point(segundaColumnaX, 12);
            gridPedidos.Left = segundaColumnaX;
            gridPedidos.Top = 40;
            gridPedidos.Width = anchoColumna;
            gridPedidos.Height = altoSuperior;

            lblStockTitulo.Location = new Point(margen, yInferior - 28);
            gridStock.Left = margen;
            gridStock.Width = anchoColumna;
            gridStock.Height = altoInferior;
            gridStock.Top = yInferior;

            lblComprasTitulo.Location = new Point(segundaColumnaX, yInferior - 28);
            gridCompras.Top = yInferior;
            gridCompras.Left = segundaColumnaX;
            gridCompras.Width = anchoColumna;
            gridCompras.Height = altoInferior;
        }

        private void ConfigurarGrids()
        {
            ConfigurarGridFacturacion();
            ConfigurarGridPedidos();
            ConfigurarGridStock();
            ConfigurarGridCompras();
        }

        private void CargarReportes()
        {
            if (_controlador == null)
                return;

            try
            {
                var desde = dtpDesde.Value.Date;
                var hasta = dtpHasta.Value.Date;

                CargarResumen(desde, hasta);
                CargarDashboard(desde, hasta);
                gridFacturacion.DataSource = _controlador.ObtenerFacturacion(desde, hasta);
                gridPedidos.DataSource = _controlador.ObtenerPedidosPorEstado(desde, hasta);
                gridStock.DataSource = _controlador.ObtenerStockBajo();
                gridCompras.DataSource = _controlador.ObtenerCompras(desde, hasta);
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar reportes", ex.Message);
            }
        }

        private void CargarResumen(DateTime desde, DateTime hasta)
        {
            var resumen = _controlador.ObtenerResumen(desde, hasta);
            lblFacturado.Text = $"Facturado: ${resumen.TotalFacturado:N2}";
            lblCobrado.Text = $"Cobrado: ${resumen.TotalCobrado:N2}";
            lblPendiente.Text = $"Pendiente: ${resumen.TotalPendiente:N2}";
            lblFacturas.Text = $"Facturas: {resumen.CantidadFacturas} | Pagadas/Pendientes: {resumen.FacturasPagadas}/{resumen.FacturasPendientes}";
            lblPedidos.Text = $"Pedidos activos/completados: {resumen.PedidosActivos}/{resumen.PedidosCompletados}";
            lblStock.Text = $"Stock bajo: {resumen.StockBajo}";
            lblCompras.Text = $"Compras pendientes/recibidas: {resumen.OrdenesPendientes}/{resumen.OrdenesRecibidas}";
        }

        private void CargarDashboard(DateTime desde, DateTime hasta)
        {
            CargarSerie(chartVentas, "Ventas", SeriesChartType.Column, _controlador.ObtenerVentasPorFecha(desde, hasta), p => p.Valor);
            CargarSerie(chartClientes, "Clientes", SeriesChartType.Pie, _controlador.ObtenerClientesTop(desde, hasta), p => p.Valor);
            CargarSerie(chartProductosMas, "Cantidad", SeriesChartType.Bar, _controlador.ObtenerProductosMasVendidos(desde, hasta), p => p.Cantidad);
            CargarSerie(chartProveedores, "Compras", SeriesChartType.Column, _controlador.ObtenerProveedoresTop(desde, hasta), p => p.Valor);
            CargarSerie(chartFacturasEstado, "Facturas", SeriesChartType.Pie, _controlador.ObtenerFacturasPorEstado(desde, hasta), p => p.Cantidad);
            CargarSerie(chartClientesHorario, "Clientes", SeriesChartType.Column, _controlador.ObtenerClientesPorHorario(desde, hasta), p => p.Cantidad);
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
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna4", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cobrado", DataPropertyName = "Columna5", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Pendiente", DataPropertyName = "Columna6", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna7", Width = 90 });
            gridFacturacion.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Columna8", Width = 130 });
        }

        private void ConfigurarGridPedidos()
        {
            gridPedidos.AutoGenerateColumns = false;
            gridPedidos.Columns.Clear();
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna1", Width = 140 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cantidad", DataPropertyName = "Columna2", Width = 90 });
            gridPedidos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna3", Width = 110 });
        }

        private void ConfigurarGridStock()
        {
            gridStock.AutoGenerateColumns = false;
            gridStock.Columns.Clear();
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Insumo", DataPropertyName = "Columna1", Width = 160 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Actual", DataPropertyName = "Columna2", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mínimo", DataPropertyName = "Columna3", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidad", DataPropertyName = "Columna4", Width = 90 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna5", Width = 100 });
        }

        private void ConfigurarGridCompras()
        {
            gridCompras.AutoGenerateColumns = false;
            gridCompras.Columns.Clear();
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Orden", DataPropertyName = "Columna1", Width = 70 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Proveedor", DataPropertyName = "Columna2", Width = 150 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Columna3", Width = 100 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Columna4", Width = 90 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Columna5", Width = 130 });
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

        private void BtnActualizar_Click(object sender, EventArgs e) => CargarReportes();

        private void BtnAplicarFiltro_Click(object sender, EventArgs e) => CargarReportes();

        private void BtnExportar_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Archivo CSV (*.csv)|*.csv";
                dialog.FileName = $"reportes_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                _controlador.ExportarCsv(dialog.FileName, dtpDesde.Value.Date, dtpHasta.Value.Date);
                MsgInfo("Exportación completa", "Reporte exportado correctamente.");
            }
        }
    }
}
