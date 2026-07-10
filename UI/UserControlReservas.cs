using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using CTRL_UI;
using Services;

namespace UI
{
    public partial class UserControlReservas : RestFlowUserControl
    {
        private UsuarioBE _usuario;
        private CtrlReservas _ctrlReservas;

        private List<ReservaBE> _reservas = new List<ReservaBE>();
        private List<DisponibilidadMesaBE> _disponibilidad = new List<DisponibilidadMesaBE>();
        private ReservaBE _reservaSeleccionada;
        private bool _actualizandoFormulario;
        private string _ultimoFiltroSinDisponibilidad;
        private bool _puedeRegistrarReserva;
        private bool _puedeModificarReserva;
        private bool _puedeCancelarReserva;
        private bool _puedeConfirmarReserva;

        public event EventHandler CerrarSolicitado;

        public UserControlReservas()
        {
            InitializeComponent();
        }

        public UserControlReservas(UsuarioBE usuario)
        {
            _usuario = usuario;
            _ctrlReservas = new CtrlReservas(usuario);

            _actualizandoFormulario = true;
            try
            {
                InitializeComponent();
                if (dtpFecha.Value <= DateTime.Now)
                    dtpFecha.Value = DateTime.Now.AddHours(1);
                CargarDatos();
                AplicarPermisosVista();
            }
            finally
            {
                _actualizandoFormulario = false;
            }
        }

        private void CargarDatos()
        {
            if (_ctrlReservas == null)
                return;

            CargarClientes();
            CargarReservas();
            CargarMesasDisponibles();
        }

        private void CargarClientes()
        {
            var clientes = _ctrlReservas.ObtenerClientes();
            comboClientes.DataSource = clientes;
            comboClientes.DisplayMember = "Nombre";
            comboClientes.ValueMember = "Id";
        }

        private void CargarMesasDisponibles(bool notificarSinDisponibilidad = false)
        {
            var cantidad = (int)numPersonas.Value;
            var reservaExcluidaId = _reservaSeleccionada?.Id ?? 0;
            _disponibilidad = _ctrlReservas.ObtenerDisponibilidad(dtpFecha.Value, cantidad, reservaExcluidaId);
            var mesas = _disponibilidad
                .Where(d => d.Disponible)
                .Select(d => d.Mesa)
                .ToList();
            comboMesas.DataSource = mesas;
            comboMesas.DisplayMember = "NroMesa";
            comboMesas.ValueMember = "Id";

            var disponibles = _disponibilidad.Count(d => d.Disponible);
            var reservadas = _disponibilidad.Count(d => d.Estado == "Reservada");
            var ocupadas = _disponibilidad.Count(d => d.Estado == "Ocupada");
            var sinCapacidad = _disponibilidad.Count(d => d.Estado == "Sin capacidad");
            var deshabilitadas = _disponibilidad.Count(d => d.Estado == "Deshabilitada");
            lblDisponibilidad.Text = $"Disponibles: {disponibles} | Reservadas: {reservadas} | Ocupadas: {ocupadas} | Sin capacidad: {sinCapacidad} | Deshabilitadas: {deshabilitadas}";
            ActualizarAccionesReserva();

            if (mesas.Count > 0)
            {
                _ultimoFiltroSinDisponibilidad = null;
                return;
            }

            if (notificarSinDisponibilidad)
                NotificarSinDisponibilidad(cantidad);
        }

        private void NotificarSinDisponibilidad(int cantidad)
        {
            var filtro = $"{dtpFecha.Value:yyyyMMddHHmm}|{cantidad}";
            if (string.Equals(_ultimoFiltroSinDisponibilidad, filtro, StringComparison.Ordinal))
                return;

            _ultimoFiltroSinDisponibilidad = filtro;
            var todasSinCapacidad = _disponibilidad.Count > 0
                && _disponibilidad.All(d => d.Estado == "Sin capacidad");
            var mensaje = todasSinCapacidad
                ? $"No hay mesas con capacidad para {cantidad} personas."
                : $"No hay mesas disponibles para el {dtpFecha.Value:dd/MM/yyyy} a las {dtpFecha.Value:HH:mm}.";

            MsgWarning("Sin mesas disponibles", mensaje);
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
                Mesa = mesa,
                Recepcionista = CrearRecepcionistaDesdeUsuario()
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
            if (_ctrlReservas == null)
                return;

            if (_reservaSeleccionada == null) return;

            try
            {
                var resultado = _ctrlReservas.ConfirmarReserva(_reservaSeleccionada.Id);
                CargarDatos();
                if (resultado.Enviada)
                    MsgInfo("Reserva confirmada", resultado.Mensaje);
                else
                    MsgWarning("Reserva confirmada", $"La reserva quedó confirmada, pero el correo no se envió.\n{resultado.Mensaje}");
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

            _actualizandoFormulario = true;
            try
            {
                dtpFecha.Value = _reservaSeleccionada.FechaHora;
                numPersonas.Value = _reservaSeleccionada.CantidadPersonas;
                txtObservaciones.Text = _reservaSeleccionada.Observaciones;
                comboClientes.SelectedValue = _reservaSeleccionada.Cliente?.Id ?? 0;
                CargarMesasDisponibles();
                comboMesas.SelectedValue = _reservaSeleccionada.Mesa?.Id ?? 0;
            }
            finally
            {
                _actualizandoFormulario = false;
            }

            ActualizarAccionesReserva();
        }

        private RecepcionistaBE CrearRecepcionistaDesdeUsuario()
        {
            return new RecepcionistaBE(_usuario.Id, _usuario.Nombre, _usuario.Telefono, _usuario.Clave);
        }

        private void FiltroDisponibilidad_Changed(object sender, EventArgs e)
        {
            if (_ctrlReservas != null && !_actualizandoFormulario)
                CargarMesasDisponibles(true);
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            CerrarSolicitado?.Invoke(this, EventArgs.Empty);
        }

        private void AplicarPermisosVista()
        {
            if (_ctrlReservas == null)
                return;

            _puedeRegistrarReserva = _ctrlReservas.TieneAlguno(PermisosSistema.ReservarMesa, PermisosSistema.RegistrarReserva);
            _puedeModificarReserva = _ctrlReservas.TieneAlguno(PermisosSistema.ReservarMesa, PermisosSistema.ModificarReserva);
            _puedeCancelarReserva = _ctrlReservas.TieneAlguno(PermisosSistema.ReservarMesa, PermisosSistema.CancelarReserva);
            _puedeConfirmarReserva = _ctrlReservas.TieneAlguno(PermisosSistema.ReservarMesa, PermisosSistema.ConfirmarReserva);

            var puedeEditarReserva = _puedeRegistrarReserva || _puedeModificarReserva;
            AplicarPermisoEdicion(puedeEditarReserva, comboClientes, comboMesas, dtpFecha, numPersonas, txtObservaciones);
            ActualizarAccionesReserva();
        }

        private void ActualizarAccionesReserva()
        {
            var hayMesasDisponibles = comboMesas.Items.Count > 0;
            btnRegistrar.Enabled = _puedeRegistrarReserva && hayMesasDisponibles;
            btnModificar.Enabled = _puedeModificarReserva && hayMesasDisponibles && _reservaSeleccionada != null;
            btnCancelar.Enabled = _puedeCancelarReserva && _reservaSeleccionada != null;
            btnConfirmar.Enabled = _puedeConfirmarReserva && _reservaSeleccionada != null;
        }
    }
}
