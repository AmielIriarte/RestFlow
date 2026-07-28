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
        private CtrlBitacora _controlador = new CtrlBitacora();
        private List<BitacoraBE> _eventosCompleto = new List<BitacoraBE>();
        private List<BitacoraBE> _eventosFiltrado = new List<BitacoraBE>();

        public UserControlBitacora()
        {
            InitializeComponent();

            _eventosCompleto = _controlador.ObtenerTodos();
            _eventosFiltrado = _eventosCompleto.ToList();
            ConfigurarFiltros();
            CargarBitacora();
        }

        /// <summary>
        /// Cargo los filtros de la bitácora en el combobox y los datetimepickers.
        /// </summary>
        private void ConfigurarFiltros()
        {
            comboAccion.Items.Clear();
            comboAccion.Items.Add("Todas");
            foreach (var accion in _controlador.ObtenerAcciones())
                comboAccion.Items.Add(accion);
            comboAccion.SelectedIndex = 0;

            // Seteo los datetimepicker desde la fecha del primer evento hasta la fecha de hoy
            dtpDesde.Value = _eventosCompleto.Min(b => b.FechaHora).Date;
            dtpHasta.Value = DateTime.Today;
        }

        private void CargarBitacora()
        {
            var accion = comboAccion.SelectedItem?.ToString();
            // Cargo la lista según los filtros seleccionados
            _eventosFiltrado = _controlador.Filtrar(accion, txtUsuarioId.Text, dtpDesde.Value, dtpHasta.Value);

            gridBitacora.DataSource = _eventosFiltrado.Select(b => new
            {
                b.Id,
                Fecha = b.FechaHora.ToString("dd/MM/yyyy HH:mm:ss"),
                b.Accion,
                IdUsuario = b.UsuarioId,
                b.Detalle
            }).ToList();

            lblTotal.Text = $"Eventos encontrados: {_eventosFiltrado.Count}";
        }

        private void Filtros_Changed(object sender, EventArgs e)
        {
            CargarBitacora();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpio los filtros y vuelvo a cargar la bitácora
            comboAccion.SelectedIndex = 0;
            txtUsuarioId.Clear();
            _eventosFiltrado.Clear();

            // Filtro los datetimepickers por el rango de fecha de la lista completa
            dtpDesde.Value = _eventosCompleto.Min(b => b.FechaHora).Date;
            dtpHasta.Value = DateTime.Today;
            CargarBitacora();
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

                _controlador.ExportarCsv(dialog.FileName, _eventosFiltrado);
                MsgInfo("Exportación completa", "Bitácora exportada correctamente.");
            }
        }
    }
}
