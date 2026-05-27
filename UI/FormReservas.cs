using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;
using System.Drawing;

namespace UI
{
    public class FormReservas : FormUtils
    {
        private readonly UsuarioBE _usuario;
        private readonly CtrlReservas _ctrlReservas;

        private readonly ComboBox _comboClientes = new ComboBox();
        private readonly ComboBox _comboMesas = new ComboBox();
        private readonly DateTimePicker _dtpFecha = new DateTimePicker();
        private readonly NumericUpDown _numPersonas = new NumericUpDown();
        private readonly TextBox _txtObservaciones = new TextBox();
        private readonly DataGridView _gridReservas = new DataGridView();

        private readonly Button _btnRegistrar = new Button();
        private readonly Button _btnModificar = new Button();
        private readonly Button _btnCancelar = new Button();
        private readonly Button _btnConfirmar = new Button();
        private readonly Button _btnRefrescarMesas = new Button();

        private List<ReservaBE> _reservas = new List<ReservaBE>();
        private ReservaBE _reservaSeleccionada;

        public FormReservas(UsuarioBE usuario)
        {
            _usuario = usuario;
            _ctrlReservas = new CtrlReservas(usuario);

            InitializeComponent();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Text = "Gestión de Reservas";
            StartPosition = FormStartPosition.CenterParent;
            Width = 900;
            Height = 600;
            SuspendLayout();

            var lblCliente = new Label { Text = "Cliente", Left = 20, Top = 20, Width = 80 };
            _comboClientes.Left = 110; _comboClientes.Top = 18; _comboClientes.Width = 200;

            var lblMesa = new Label { Text = "Mesa", Left = 330, Top = 20, Width = 60 };
            _comboMesas.Left = 380; _comboMesas.Top = 18; _comboMesas.Width = 120;

            var lblFecha = new Label { Text = "Fecha/Hora", Left = 520, Top = 20, Width = 90 };
            _dtpFecha.Left = 610; _dtpFecha.Top = 18; _dtpFecha.Width = 200; _dtpFecha.Format = DateTimePickerFormat.Custom; _dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";

            var lblPersonas = new Label { Text = "Personas", Left = 20, Top = 55, Width = 80 };
            _numPersonas.Left = 110; _numPersonas.Top = 52; _numPersonas.Width = 80; _numPersonas.Minimum = 1; _numPersonas.Maximum = 20;

            var lblObs = new Label { Text = "Observaciones", Left = 210, Top = 55, Width = 100 };
            _txtObservaciones.Left = 310; _txtObservaciones.Top = 52; _txtObservaciones.Width = 500;

            _btnRegistrar.Text = "Registrar"; _btnRegistrar.Left = 20; _btnRegistrar.Top = 90; _btnRegistrar.Width = 100;
            _btnRegistrar.Click += BtnRegistrar_Click;
            _btnModificar.Text = "Modificar"; _btnModificar.Left = 130; _btnModificar.Top = 90; _btnModificar.Width = 100;
            _btnModificar.Click += BtnModificar_Click;
            _btnCancelar.Text = "Cancelar"; _btnCancelar.Left = 240; _btnCancelar.Top = 90; _btnCancelar.Width = 100;
            _btnCancelar.Click += BtnCancelar_Click;
            _btnConfirmar.Text = "Confirmar"; _btnConfirmar.Left = 350; _btnConfirmar.Top = 90; _btnConfirmar.Width = 100;
            _btnConfirmar.Click += BtnConfirmar_Click;
            _btnRefrescarMesas.Text = "Mesas"; _btnRefrescarMesas.Left = 460; _btnRefrescarMesas.Top = 90; _btnRefrescarMesas.Width = 100;
            _btnRefrescarMesas.Click += BtnRefrescarMesas_Click;

            _gridReservas.Left = 20; _gridReservas.Top = 130; _gridReservas.Width = 840; _gridReservas.Height = 400;
            _gridReservas.ReadOnly = true;
            _gridReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridReservas.MultiSelect = false;
            _gridReservas.AutoGenerateColumns = false;
            _gridReservas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            _gridReservas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = "FechaHora", Width = 150 });
            _gridReservas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cliente", DataPropertyName = "Cliente", Width = 180 });
            _gridReservas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mesa", DataPropertyName = "Mesa", Width = 80 });
            _gridReservas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Personas", DataPropertyName = "CantidadPersonas", Width = 80 });
            _gridReservas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Estado", Width = 100 });
            _gridReservas.SelectionChanged += GridReservas_SelectionChanged;

            Controls.Add(lblCliente);
            Controls.Add(_comboClientes);
            Controls.Add(lblMesa);
            Controls.Add(_comboMesas);
            Controls.Add(lblFecha);
            Controls.Add(_dtpFecha);
            Controls.Add(lblPersonas);
            Controls.Add(_numPersonas);
            Controls.Add(lblObs);
            Controls.Add(_txtObservaciones);
            Controls.Add(_btnRegistrar);
            Controls.Add(_btnModificar);
            Controls.Add(_btnCancelar);
            Controls.Add(_btnConfirmar);
            Controls.Add(_btnRefrescarMesas);
            Controls.Add(_gridReservas);

            ResumeLayout(false);
            PerformLayout();
        }

        private void BtnRegistrar_Click(object sender, EventArgs e) => RegistrarReserva();
        private void BtnModificar_Click(object sender, EventArgs e) => ModificarReserva();
        private void BtnCancelar_Click(object sender, EventArgs e) => CancelarReserva();
        private void BtnConfirmar_Click(object sender, EventArgs e) => ConfirmarReserva();
        private void BtnRefrescarMesas_Click(object sender, EventArgs e) => CargarMesasDisponibles();
        private void GridReservas_SelectionChanged(object sender, EventArgs e) => SeleccionarReserva();

        private void CargarDatos()
        {
            CargarClientes();
            CargarMesasDisponibles();
            CargarReservas();
        }

        private void CargarClientes()
        {
            var clientes = _ctrlReservas.ObtenerClientes();
            _comboClientes.DataSource = clientes;
            _comboClientes.DisplayMember = "Nombre";
            _comboClientes.ValueMember = "Id";
        }

        private void CargarMesasDisponibles()
        {
            var cantidad = (int)_numPersonas.Value;
            var mesas = _ctrlReservas.ObtenerMesasDisponibles(cantidad);
            _comboMesas.DataSource = mesas;
            _comboMesas.DisplayMember = "NroMesa";
            _comboMesas.ValueMember = "Id";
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
            _gridReservas.DataSource = data;
        }

        private void SeleccionarReserva()
        {
            if (_gridReservas.CurrentRow == null) return;
            var id = (int)_gridReservas.CurrentRow.Cells[0].Value;
            _reservaSeleccionada = _reservas.FirstOrDefault(r => r.Id == id);
            if (_reservaSeleccionada == null) return;

            _dtpFecha.Value = _reservaSeleccionada.FechaHora;
            _numPersonas.Value = _reservaSeleccionada.CantidadPersonas;
            _txtObservaciones.Text = _reservaSeleccionada.Observaciones;
            _comboClientes.SelectedValue = _reservaSeleccionada.Cliente?.Id ?? 0;
            _comboMesas.SelectedValue = _reservaSeleccionada.Mesa?.Id ?? 0;
        }

        private void RegistrarReserva()
        {
            var cliente = _comboClientes.SelectedItem as ClienteBE;
            var mesa = _comboMesas.SelectedItem as MesaBE;
            if (cliente == null || mesa == null)
            {
                MsgError("Error", "Cliente y mesa requeridos.");
                return;
            }

            var reserva = new ReservaBE
            {
                FechaHora = _dtpFecha.Value,
                CantidadPersonas = (int)_numPersonas.Value,
                Observaciones = _txtObservaciones.Text,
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

            _reservaSeleccionada.FechaHora = _dtpFecha.Value;
            _reservaSeleccionada.CantidadPersonas = (int)_numPersonas.Value;
            _reservaSeleccionada.Observaciones = _txtObservaciones.Text;
            _reservaSeleccionada.Cliente = _comboClientes.SelectedItem as ClienteBE;
            _reservaSeleccionada.Mesa = _comboMesas.SelectedItem as MesaBE;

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
    }
}
