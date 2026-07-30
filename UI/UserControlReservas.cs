using BE;
using CTRL_UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class UserControlReservas : RestFlowUserControl
    {
        private CtrlReservas _ctrlReservas;

        private List<ReservaBE> _reservas = new List<ReservaBE>();
        private List<DisponibilidadMesaBE> _disponibilidad = new List<DisponibilidadMesaBE>();
        private ReservaBE _reservaSeleccionada;

        public UserControlReservas()
        {
            InitializeComponent();

            _ctrlReservas = new CtrlReservas();
            if (dtpFecha.Value <= DateTime.Now)
            {
                dtpFecha.Value = DateTime.Now.AddHours(1);
            }
            CargarClientes();
            CargarDatos();
        }

        private void CargarDatos()
        {
            CargarReservas();
            CargarMesasDisponibles();
        }

        private void CargarClientes()
        {
            var clientes = _ctrlReservas.ObtenerClientes();
            comboClientes.DataSource = clientes;
            comboClientes.DisplayMember = "NombreEmail";
            comboClientes.ValueMember = "Id";
        }

        private void CargarMesasDisponibles()
        {
            var cantidad = (int)numPersonas.Value;
            var reservaExcluidaId = _reservaSeleccionada?.Id ?? 0;
            _disponibilidad = _ctrlReservas.ObtenerDisponibilidad(dtpFecha.Value, cantidad, reservaExcluidaId);
            var mesas = _disponibilidad.Where(d => d.Disponible).Select(d => d.Mesa).ToList();
            comboMesas.DataSource = mesas;
            comboMesas.DisplayMember = "NroMesa";
            comboMesas.ValueMember = "Id";
            comboMesas.Format -= ComboMesa_Format;
            comboMesas.Format += ComboMesa_Format;

            lblDisponibilidad.Text = _ctrlReservas.ConstruirLabelDisponibilidad(_disponibilidad);
            ActualizarAccionesReserva();
        }

        /// <summary>
        /// Evento para formatear la vista de las mesas en el combobox, mostrando el número de mesa y su estado.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ComboMesa_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is MesaBE mesa)
            {
                if (mesa.Id == 0)
                {
                    e.Value = "Sin mesa";
                }
                else
                {
                    e.Value = $"Mesa {mesa.NroMesa}";
                }
            }
        }


        private void CargarReservas()
        {
            _reservas = _ctrlReservas.ObtenerReservas();
            DGVReservas.DataSource = _reservas.Select(
                r => new {
                    r.Id,
                    r.FechaHora,
                    Cliente = r.Cliente?.Nombre,
                    Mesa = r.Mesa?.NroMesa,
                    r.CantidadPersonas,
                    r.Estado,
                    r.Observaciones,
                }).ToList();
            ActualizarAccionesReserva();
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
                Mesa = mesa
            };

            try
            {
                _ctrlReservas.RegistrarReserva(reserva);
                _reservaSeleccionada = null;
                CargarDatos();
                MsgInfo("Éxito", "Reserva registrada por 2 horas.");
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
                _reservaSeleccionada = null;
                CargarDatos();
                MsgInfo("Éxito", "Reserva modificada.");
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
                _reservaSeleccionada = null;
                CargarDatos();
                MsgInfo("Éxito", "Reserva cancelada.");
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            if (_ctrlReservas == null) return;

            if (_reservaSeleccionada == null) return;

            try
            {
                var resultado = _ctrlReservas.ConfirmarReserva(_reservaSeleccionada.Id);
                CargarDatos();
                if (resultado.Enviada)
                    MsgInfo("Reserva confirmada", resultado.Mensaje);
                else
                    MsgAlerta("Reserva confirmada", $"La reserva quedó confirmada, pero el correo no se envió.\n{resultado.Mensaje}");
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void DGVReservas_SelectionChanged(object sender, EventArgs e)
        {
            if (DGVReservas.CurrentRow == null) return;
            var id = (int)DGVReservas.CurrentRow.Cells[0].Value;
            _reservaSeleccionada = _reservas.FirstOrDefault(r => r.Id == id);
            if (_reservaSeleccionada == null) return;

            dtpFecha.Value = _reservaSeleccionada.FechaHora;
            numPersonas.Value = _reservaSeleccionada.CantidadPersonas;
            txtObservaciones.Text = _reservaSeleccionada.Observaciones;
            comboClientes.SelectedValue = _reservaSeleccionada.Cliente?.Id ?? 0;
            CargarMesasDisponibles();
            comboMesas.SelectedValue = _reservaSeleccionada.Mesa?.Id ?? 0;

            ActualizarAccionesReserva();
        }

        private void FiltroDisponibilidad_Changed(object sender, EventArgs e)
        {
           CargarMesasDisponibles();
        }

        private void ActualizarAccionesReserva()
        {
            var hayMesasDisponibles = comboMesas.Items.Count > 0;
            btnRegistrar.Enabled = hayMesasDisponibles;
            btnModificar.Enabled = hayMesasDisponibles && _reservaSeleccionada != null;
        }
    }
}
