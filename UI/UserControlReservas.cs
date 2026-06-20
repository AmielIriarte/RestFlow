using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlReservas : UserControl
    {
        private UsuarioBE _usuario;
        private CtrlReservas _ctrlReservas;

        private List<ReservaBE> _reservas = new List<ReservaBE>();
        private ReservaBE _reservaSeleccionada;

        public event EventHandler CerrarSolicitado;

        public UserControlReservas()
        {
            InitializeComponent();
        }

        public UserControlReservas(UsuarioBE usuario)
        {
            _usuario = usuario;
            _ctrlReservas = new CtrlReservas(usuario);

            InitializeComponent();
            CargarDatos();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            BackColor = RestFlowTheme.FormBackColor;
            FormUtils.AplicarEstilos(Controls);
        }

        private void CargarDatos()
        {
            if (_ctrlReservas == null)
                return;

            CargarClientes();
            CargarMesasDisponibles();
            CargarReservas();
        }

        private void CargarClientes()
        {
            var clientes = _ctrlReservas.ObtenerClientes();
            comboClientes.DataSource = clientes;
            comboClientes.DisplayMember = "Nombre";
            comboClientes.ValueMember = "Id";
        }

        private void CargarMesasDisponibles()
        {
            var cantidad = (int)numPersonas.Value;
            var mesas = _ctrlReservas.ObtenerMesasDisponibles(cantidad);
            comboMesas.DataSource = mesas;
            comboMesas.DisplayMember = "NroMesa";
            comboMesas.ValueMember = "Id";
        }

        private void CargarReservas()
        {
            _reservas = _ctrlReservas.ObtenerReservas();
            gridReservas.DataSource = _reservas.Select(r => new
            {
                r.Id,
                r.FechaHora,
                Cliente = r.Cliente?.Nombre,
                Mesa = r.Mesa?.NroMesa,
                r.CantidadPersonas,
                r.Estado,
                r.Observaciones,
            }).ToList();
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            if (_ctrlReservas == null) return;

            var cliente = comboClientes.SelectedItem as ClienteBE;
            var mesa = comboMesas.SelectedItem as MesaBE;

            var reserva = new ReservaBE
            {
                FechaHora = dtpFecha.Value,
                CantidadPersonas = (int)numPersonas.Value,
                Observaciones = txtObservaciones.Text,
                Cliente = cliente,
                Mesa = mesa,
                Recepcionista = _usuario as BERecepcionista
            };

            try
            {
                _ctrlReservas.RegistrarReserva(reserva);
                CargarDatos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (_ctrlReservas == null) return;
            if (_reservaSeleccionada == null) return;

            _reservaSeleccionada.FechaHora = dtpFecha.Value;
            _reservaSeleccionada.CantidadPersonas = (int)numPersonas.Value;
            _reservaSeleccionada.Observaciones = txtObservaciones.Text;
            _reservaSeleccionada.Cliente = comboClientes.SelectedItem as ClienteBE;
            _reservaSeleccionada.Mesa = comboMesas.SelectedItem as MesaBE;

            try
            {
                _ctrlReservas.ModificarReserva(_reservaSeleccionada);
                CargarDatos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            if (_ctrlReservas == null) return;
            if (_reservaSeleccionada == null) return;

            try
            {
                _ctrlReservas.CancelarReserva(_reservaSeleccionada.Id);
                CargarDatos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            if (_ctrlReservas == null)
                return;

            if (_reservaSeleccionada == null) return;

            try
            {
                _ctrlReservas.ConfirmarReserva(_reservaSeleccionada.Id);
                CargarDatos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void GridReservas_SelectionChanged(object sender, EventArgs e)
        {
            if (gridReservas.CurrentRow == null) return;
            var id = (int)gridReservas.CurrentRow.Cells[0].Value;
            _reservaSeleccionada = _reservas.FirstOrDefault(r => r.Id == id);
            if (_reservaSeleccionada == null) return;

            dtpFecha.Value = _reservaSeleccionada.FechaHora;
            numPersonas.Value = _reservaSeleccionada.CantidadPersonas;
            txtObservaciones.Text = _reservaSeleccionada.Observaciones;
            comboClientes.SelectedValue = _reservaSeleccionada.Cliente?.Id ?? 0;
            comboMesas.SelectedValue = _reservaSeleccionada.Mesa?.Id ?? 0;
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            CerrarSolicitado?.Invoke(this, EventArgs.Empty);
        }

        private void MsgError(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void MsgInfo(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
