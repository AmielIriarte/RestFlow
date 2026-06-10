using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class FormClientes : FormUtils
    {
        private readonly UsuarioBE _usuario;
        private readonly CtrlCliente _ctrlCliente = new CtrlCliente();

        private List<ClienteBE> _clientes = new List<ClienteBE>();
        private ClienteBE _clienteSeleccionado;

        public FormClientes(UsuarioBE usuario)
        {
            _usuario = usuario;

            InitializeComponent();
            ConfigurarGrid();
            ConfigurarOrden();
            CargarClientes();

            gridClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void ConfigurarGrid()
        {
            gridClientes.AutoGenerateColumns = false;
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 150 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Teléfono", DataPropertyName = "Telefono", Width = 120 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email", DataPropertyName = "Email", Width = 180 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "F. Nacimiento", DataPropertyName = "FechaNacimiento", Width = 130 });
        }

        private void ConfigurarOrden()
        {
            cmbOrden.Items.Add("Nombre A-Z");
            cmbOrden.Items.Add("Nombre Z-A");
            cmbOrden.Items.Add("Id menor a mayor");
            cmbOrden.Items.Add("Id mayor a menor");

            cmbOrden.SelectedIndex = 0; // Por default: A-Z
        }


        private void CargarClientes()
        {
            _clientes = _ctrlCliente.ObtenerClientes();

            gridClientes.DataSource = _ctrlCliente.ObtenerClientesOrdenados(
                _clientes,
                cmbOrden.SelectedItem?.ToString()
            );
        }

        private void CargarClientes(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            dtpFechaNacimiento.Value = DateTime.Now;
            _clienteSeleccionado = null;
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MsgError("Validación", "Nombre requerido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MsgError("Validación", "Teléfono requerido.");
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

                _ctrlCliente.RegistrarCliente(cliente, _usuario);
                MsgInfo("Éxito", "Cliente registrado exitosamente.");
                LimpiarCampos();
                CargarClientes();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (_clienteSeleccionado == null)
            {
                MsgError("Selección", "Seleccione un cliente para modificar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MsgError("Validación", "Nombre requerido.");
                return;
            }

            try
            {
                _clienteSeleccionado.Nombre = txtNombre.Text;
                _clienteSeleccionado.Telefono = txtTelefono.Text;
                _clienteSeleccionado.Email = txtEmail.Text;
                _clienteSeleccionado.FechaNacimiento = dtpFechaNacimiento.Value;

                _ctrlCliente.ModificarCliente(_clienteSeleccionado, _usuario);
                MsgInfo("Éxito", "Cliente modificado exitosamente.");
                LimpiarCampos();
                CargarClientes();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (_clienteSeleccionado == null)
            {
                MsgError("Selección", "Seleccione un cliente para eliminar.");
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Está seguro de que desea eliminar a {_clienteSeleccionado.Nombre}?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    _ctrlCliente.EliminarCliente(_clienteSeleccionado.Id, _usuario);
                    MsgInfo("Éxito", "Cliente eliminado exitosamente.");
                    LimpiarCampos();
                    CargarClientes();
                }
                catch (Exception ex)
                {
                    MsgError("Error", ex.Message);
                }
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void GridClientes_SelectionChanged(object sender, EventArgs e)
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
    }
}
