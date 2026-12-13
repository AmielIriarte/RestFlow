using System;
using System.Collections.Generic;
using System.Linq;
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

            foreach (string accion in _controlador.ObtenerAcciones())
            {
                comboAccion.Items.Add(accion);
            }
            comboAccion.SelectedIndex = 0;

            ActualizarDateTimePickers();
        }

        private void ActualizarDateTimePickers()
        {
            // Seteo los datetimepicker desde la fecha del primer evento hasta la fecha de hoy
            // (si es que hay eventos)
            if (_eventosCompleto.Count > 0)
            {
                dtpDesde.Value = _eventosCompleto.Min(b => b.FechaHora).Date;
            }
            else
            {
                dtpDesde.Value = DateTime.Today;
            }
            dtpHasta.Value = DateTime.Today;
        }

        private void CargarBitacora()
        {
            string accion = comboAccion.SelectedItem?.ToString();
            // Cargo la lista según los filtros seleccionados
            _eventosFiltrado = _controlador.Filtrar(accion, txtUsuarioId.Text, dtpDesde.Value, dtpHasta.Value);

            gridBitacora.DataSource = _eventosFiltrado.Select(b => new {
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

            ActualizarDateTimePickers();
            CargarBitacora();
        }
    }
}
