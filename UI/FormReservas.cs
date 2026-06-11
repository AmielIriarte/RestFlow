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

        /// <summary>
        /// Carga la lista de clientes en el ComboBox. Se muestra el nombre del cliente, pero internamente se maneja su ID 
        /// para las operaciones de reserva.
        /// </summary>
        private void CargarClientes()
        {
            var clientes = _ctrlReservas.ObtenerClientes();
            comboClientes.DataSource = clientes;
            comboClientes.DisplayMember = "Nombre";
            comboClientes.ValueMember = "Id";
        }

        /// <summary>
        /// Carga las mesas disponibles según la cantidad de personas ingresada. Solo se mostrarán las mesas que puedan 
        /// acomodar a la cantidad de personas especificada.
        /// </summary>
        private void CargarMesasDisponibles()
        {
            var cantidad = (int)numPersonas.Value;
            var mesas = _ctrlReservas.ObtenerMesasDisponibles(cantidad);
            comboMesas.DataSource = mesas;
            comboMesas.DisplayMember = "NroMesa";
            comboMesas.ValueMember = "Id";
        }

        /// <summary>
        /// Carga las reservas en el DataGridView. Se muestra la fecha/hora, cliente, mesa, cantidad de personas y estado de 
        /// cada reserva.
        /// </summary>
        private void CargarReservas()
        {
            _reservas = _ctrlReservas.ObtenerReservas();
            var reservasData = _reservas.Select(r => new
            {
                r.Id,
                r.FechaHora,
                Cliente = r.Cliente?.Nombre,
                Mesa = r.Mesa?.NroMesa,
                r.CantidadPersonas,
                r.Estado,
                r.Observaciones,
            }).ToList();
            gridReservas.DataSource = reservasData;
        }

        /// <summary>
        /// Registra una nueva reserva con los datos ingresados en el formulario. El estado inicial de la reserva será "Pendiente".
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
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

        /// <summary>
        /// Modifica la reserva seleccionada. Solo se puede modificar si la reserva está en estado "Pendiente".
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnModificar_Click(object sender, EventArgs e)
        {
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

        /// <summary>
        /// Cancela la reserva seleccionada. Solo se puede cancelar si la reserva está en estado "Pendiente" o "Confirmada".
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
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

        /// <summary>
        /// Confirma la reserva seleccionada. Solo se puede confirmar si la reserva está en estado "Pendiente".
        /// Al confirmar, el estado de la reserva cambiará a "Confirmada".
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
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

        /// <summary>
        /// Carga los datos de la reserva seleccionada en el formulario para su visualización o edición.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
