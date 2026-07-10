using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlBitacora : RestFlowUserControl
    {
        private UsuarioBE _usuario;
        private CtrlBitacora _controlador;
        private List<BitacoraBE> _eventos = new List<BitacoraBE>();
        private bool _cargaInicialRealizada;

        public UserControlBitacora()
        {
            InitializeComponent();
            AjustarLayoutResponsive();
        }

        public UserControlBitacora(UsuarioBE usuario) : this()
        {
            _usuario = usuario;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AjustarLayoutResponsive();

            if (EnModoDisenio || _cargaInicialRealizada)
                return;

            _controlador = new CtrlBitacora();
            ConfigurarGrid();
            CargarFiltros();
            CargarBitacora();
            _cargaInicialRealizada = true;
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AjustarLayoutResponsive();
        }

        private void AjustarLayoutResponsive()
        {
            if (EnModoDisenio || gridBitacora == null)
                return;

            btnFiltrar.Location = new System.Drawing.Point(20, 105);
            btnLimpiar.Location = new System.Drawing.Point(116, 105);
            btnExportar.Location = new System.Drawing.Point(219, 105);
            lblTotal.Location = new System.Drawing.Point(330, 114);
            gridBitacora.SetBounds(20, 155, Math.Max(500, Width - 40), Math.Max(240, Height - 175));
        }

        private void ConfigurarGrid()
        {
            gridBitacora.AutoGenerateColumns = false;
            gridBitacora.Columns.Clear();
            gridBitacora.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 70 });
            gridBitacora.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "Fecha", Width = 150 });
            gridBitacora.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Accion", DataPropertyName = "Accion", Width = 120 });
            gridBitacora.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id Usuario", DataPropertyName = "IdUsuario", Width = 90 });
            gridBitacora.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Detalle", DataPropertyName = "Detalle", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        }

        private void CargarFiltros()
        {
            comboAccion.Items.Clear();
            comboAccion.Items.Add("Todas");

            foreach (var accion in _controlador.ObtenerAcciones())
                comboAccion.Items.Add(accion);

            comboAccion.SelectedIndex = 0;
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
        }

        private void CargarBitacora()
        {
            if (_controlador == null)
                return;

            var accion = comboAccion.SelectedItem?.ToString();
            _eventos = _controlador.Filtrar(accion, txtUsuarioId.Text, dtpDesde.Value, dtpHasta.Value);

            gridBitacora.DataSource = _eventos.Select(b => new
            {
                b.Id,
                Fecha = b.FechaHora.ToString("dd/MM/yyyy HH:mm:ss"),
                b.Accion,
                IdUsuario = b.UsuarioId,
                b.Detalle
            }).ToList();

            lblTotal.Text = $"Eventos encontrados: {_eventos.Count}";
        }

        private void LimpiarFiltros()
        {
            comboAccion.SelectedIndex = comboAccion.Items.Count > 0 ? 0 : -1;
            txtUsuarioId.Clear();
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            CargarBitacora();
        }

        private void BtnFiltrar_Click(object sender, EventArgs e)
        {
            CargarBitacora();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFiltros();
        }

        private void BtnExportar_Click(object sender, EventArgs e)
        {
            if (_controlador == null)
                return;

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Archivo CSV (*.csv)|*.csv";
                dialog.FileName = $"bitacora_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                _controlador.ExportarCsv(dialog.FileName, _eventos);
                MsgInfo("Exportación completa", "Bitácora exportada correctamente.");
            }
        }
    }
}
