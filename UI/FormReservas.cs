using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class FormReservas : FormUtils
    {
        private readonly UsuarioBE _usuario;
        private readonly CtrlReservas _ctrlReservas;

        private List<ReservaBE> _reservas = new List<ReservaBE>();
        private ReservaBE _reservaSeleccionada;

        public FormReservas(UsuarioBE usuario)
        {
            _usuario = usuario;
            _ctrlReservas = new CtrlReservas(usuario);

            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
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
            var data = _reservas.Select(r => new
            {
                r.Id,
                r.FechaHora,
                Cliente = r.Cliente?.Nombre,
                Mesa = r.Mesa?.NroMesa,
                r.CantidadPersonas,
                r.Estado
            }).ToList();
            gridReservas.DataSource = data;
        }

        private void SeleccionarReserva()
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

        private void RegistrarReserva()
        {
            var cliente = comboClientes.SelectedItem as ClienteBE;
            var mesa = comboMesas.SelectedItem as MesaBE;
            if (cliente == null || mesa == null)
            {
                MsgError("Error", "Cliente y mesa requeridos.");
                return;
            }

            var reserva = new ReservaBE
            {
                FechaHora = dtpFecha.Value,
                CantidadPersonas = (int)numPersonas.Value,
                Observaciones = txtObservaciones.Text,
                Cliente = cliente,
                Mesa = mesa,
                Recepcionista = _usuario as BERecepcionista
            };

            _ctrlReservas.RegistrarReserva(reserva);
            CargarDatos();
        }

        private void ModificarReserva()
        {
            if (_reservaSeleccionada == null) return;

            _reservaSeleccionada.FechaHora = dtpFecha.Value;
            _reservaSeleccionada.CantidadPersonas = (int)numPersonas.Value;
            _reservaSeleccionada.Observaciones = txtObservaciones.Text;
            _reservaSeleccionada.Cliente = comboClientes.SelectedItem as ClienteBE;
            _reservaSeleccionada.Mesa = comboMesas.SelectedItem as MesaBE;

            _ctrlReservas.ModificarReserva(_reservaSeleccionada);
            CargarDatos();
        }

        private void ConfirmarReserva()
        {
            if (_reservaSeleccionada == null) return;
            _ctrlReservas.ConfirmarReserva(_reservaSeleccionada.Id);
            CargarDatos();
        }

        private void CancelarReserva()
        {
            if (_reservaSeleccionada == null) return;
            _ctrlReservas.CancelarReserva(_reservaSeleccionada.Id);
            CargarDatos();
        }

        private void BtnRegistrar_Click(object sender, EventArgs e) => RegistrarReserva();
        private void BtnModificar_Click(object sender, EventArgs e) => ModificarReserva();
        private void BtnCancelar_Click(object sender, EventArgs e) => CancelarReserva();
        private void BtnConfirmar_Click(object sender, EventArgs e) => ConfirmarReserva();
        private void BtnRefrescarMesas_Click(object sender, EventArgs e) => CargarMesasDisponibles();
        private void GridReservas_SelectionChanged(object sender, EventArgs e) => SeleccionarReserva();
    }
}
