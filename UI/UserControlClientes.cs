using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using BLL;

namespace UI
{
    public partial class UserControlClientes : RestFlowUserControl
    {
        public UserControlClientes()
        {
            InitializeComponent();
        }

        private readonly UsuarioBE _usuario;
        private readonly ClienteBLL _clienteBLL;

        private List<ClienteBE> _clientes = new List<ClienteBE>();
        private ClienteBE _clienteSeleccionado;

        public UserControlClientes(UsuarioBE usuario)
        {
            _usuario = usuario;
            _clienteBLL = new ClienteBLL();

            InitializeComponent();
            ConfigurarGrid();
            CargarClientes();
        }

        private void ConfigurarGrid()
        {
            gridClientes.AutoGenerateColumns = false;
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 150 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tel�fono", DataPropertyName = "Telefono", Width = 120 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email", DataPropertyName = "Email", Width = 180 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "F. Nacimiento", DataPropertyName = "FechaNacimiento", Width = 130 });
        }

        private void CargarClientes()
        {
            _clientes = _clienteBLL.ObtenerTodos();
            gridClientes.DataSource = _clientes.Select(c => new
            {
                c.Id,
                c.Nombre,
                c.Telefono,
                c.Email,
                FechaNacimiento = c.FechaNacimiento.ToString("dd/MM/yyyy")
            }).ToList();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            dtpFechaNacimiento.Value = DateTime.Now;
            _clienteSeleccionado = null;
        }

        private void SeleccionarCliente()
        {
            if (gridClientes.CurrentRow == null) return;
            var id = (int)gridClientes.CurrentRow.Cells[0].Value;
            _clienteSeleccionado = _clientes.FirstOrDefault(c => c.Id == id);
            if (_clienteSeleccionado == null) return;

            txtNombre.Text = _clienteSeleccionado.Nombre;
            txtTelefono.Text = _clienteSeleccionado.Telefono;
            txtEmail.Text = _clienteSeleccionado.Email;
            dtpFechaNacimiento.Value = _clienteSeleccionado.FechaNacimiento;
        }

        private void RegistrarCliente()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MsgError("Validaci�n", "Nombre requerido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MsgError("Validaci�n", "Tel�fono requerido.");
                return;
            }

            try
            {
                var cliente = new ClienteBE
                {
                    Id = _clientes.Any() ? _clientes.Max(c => c.Id) + 1 : 1,
                    Nombre = txtNombre.Text,
                    Telefono = txtTelefono.Text,
                    Email = txtEmail.Text,
                    FechaNacimiento = dtpFechaNacimiento.Value
                };

                _clienteBLL.Crear(cliente, _usuario.Id);
                MsgInfo("�xito", "Cliente registrado exitosamente.");
                LimpiarCampos();
                CargarClientes();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void ModificarCliente()
        {
            if (_clienteSeleccionado == null)
            {
                MsgError("Selecci�n", "Seleccione un cliente para modificar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MsgError("Validaci�n", "Nombre requerido.");
                return;
            }

            try
            {
                _clienteSeleccionado.Nombre = txtNombre.Text;
                _clienteSeleccionado.Telefono = txtTelefono.Text;
                _clienteSeleccionado.Email = txtEmail.Text;
                _clienteSeleccionado.FechaNacimiento = dtpFechaNacimiento.Value;

                _clienteBLL.Actualizar(_clienteSeleccionado, _usuario.Id);
                MsgInfo("�xito", "Cliente modificado exitosamente.");
                LimpiarCampos();
                CargarClientes();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void EliminarCliente()
        {
            if (_clienteSeleccionado == null)
            {
                MsgError("Selecci�n", "Seleccione un cliente para eliminar.");
                return;
            }

            var resultado = MessageBox.Show(
                $"�Est� seguro de que desea eliminar a {_clienteSeleccionado.Nombre}?",
                "Confirmaci�n", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    _clienteBLL.Eliminar(_clienteSeleccionado.Id, _usuario.Id);
                    MsgInfo("�xito", "Cliente eliminado exitosamente.");
                    LimpiarCampos();
                    CargarClientes();
                }
                catch (Exception ex)
                {
                    MsgError("Error", ex.Message);
                }
            }
        }

        private void BtnRegistrar_Click(object sender, EventArgs e) => RegistrarCliente();
        private void BtnModificar_Click(object sender, EventArgs e) => ModificarCliente();
        private void BtnEliminar_Click(object sender, EventArgs e) => EliminarCliente();
        private void BtnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();
        private void GridClientes_SelectionChanged(object sender, EventArgs e) => SeleccionarCliente();
    }
}


