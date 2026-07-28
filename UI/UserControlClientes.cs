using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlClientes : RestFlowUserControl
    {
        private readonly CtrlClientes _controlador;
        private List<ClienteBE> _clientes = new List<ClienteBE>();
        private ClienteBE _clienteSeleccionado;

        public UserControlClientes()
        {
            InitializeComponent();

            _controlador = new CtrlClientes();
            CargarClientes();
        }

        private void CargarClientes()
        {
            LimpiarCampos();
            _clientes = _controlador.ObtenerTodos();
            dgvClientes.DataSource = _controlador.FiltrarListaParaVista(_clientes);

            dgvClientes.Columns["FechaNacimiento"].HeaderText = "Fecha de Nacimiento";
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtPreferencias.Clear();
            txtComentarios.Clear();
            dgvHistorial.DataSource = null;
            dtpFechaNacimiento.Value = DateTime.Now;
            _clienteSeleccionado = null;
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                //// Si el cliente ya existe, lo selecciono y cargo su historial
                //var coincidencia = _controlador.BuscarCoincidencia(txtNombre.Text, txtEmail.Text);
                //if (coincidencia != null)
                //{
                //    _clienteSeleccionado = coincidencia;
                //    txtNombre.Text = coincidencia.Nombre;
                //    txtTelefono.Text = coincidencia.Telefono;
                //    txtEmail.Text = coincidencia.Email;
                //    dtpFechaNacimiento.Value = coincidencia.FechaNacimiento;
                //    txtPreferencias.Text = coincidencia.Historial?.Preferencias ?? string.Empty;
                //    txtComentarios.Text = coincidencia.Historial?.Comentarios ?? string.Empty;
                //    CargarHistorial(coincidencia);
                //    MsgInfo("Cliente existente", "El cliente ya estaba registrado y se cargó su historial.");
                //    return;
                //}

                // Instancio un nuevo cliente y lo registro
                var cliente = new ClienteBE
                {
                    Nombre = txtNombre.Text,
                    Telefono = txtTelefono.Text,
                    Email = txtEmail.Text,
                    FechaNacimiento = dtpFechaNacimiento.Value,
                    Historial = new ClienteBE.HistorialClienteBE
                    {
                        Preferencias = txtPreferencias.Text.Trim(),
                        Comentarios = txtComentarios.Text.Trim()
                    }
                };

                _controlador.Crear(cliente);
                MsgInfo("Éxito", "Cliente registrado con éxito.");
                CargarClientes();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                _clienteSeleccionado.Nombre = txtNombre.Text;
                _clienteSeleccionado.Telefono = txtTelefono.Text;
                _clienteSeleccionado.Email = txtEmail.Text;
                _clienteSeleccionado.FechaNacimiento = dtpFechaNacimiento.Value;
                _clienteSeleccionado.Historial ??= new ClienteBE.HistorialClienteBE();
                _clienteSeleccionado.Historial.Preferencias = txtPreferencias.Text.Trim();
                _clienteSeleccionado.Historial.Comentarios = txtComentarios.Text.Trim();

                _controlador.Actualizar(_clienteSeleccionado);
                MsgInfo("Éxito", "Cliente modificado exitosamente.");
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
                    _controlador.Eliminar(_clienteSeleccionado);
                    MsgInfo("Éxito", "Cliente eliminado exitosamente.");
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

        /// <summary>
        /// Manejo de la selección de cliente en el dgv; se cargan los datos del cliente en los labels y su historial en el dgvHistorial
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;
            var id = (int)dgvClientes.CurrentRow.Cells[0].Value;
            _clienteSeleccionado = _clientes.FirstOrDefault(c => c.Id == id);
            if (_clienteSeleccionado == null) return;

            txtNombre.Text = _clienteSeleccionado.Nombre;
            txtTelefono.Text = _clienteSeleccionado.Telefono;
            txtEmail.Text = _clienteSeleccionado.Email;
            dtpFechaNacimiento.Value = _clienteSeleccionado.FechaNacimiento;
            txtPreferencias.Text = _clienteSeleccionado.Historial?.Preferencias ?? string.Empty;
            txtComentarios.Text = _clienteSeleccionado.Historial?.Comentarios ?? string.Empty;
            CargarHistorial(_clienteSeleccionado);
        }

        private void CargarHistorial(ClienteBE cliente)
        {
            dgvHistorial.DataSource = _controlador.ObtenerHistorialVista(cliente?.Historial);

            dgvHistorial.Columns["Dato"].HeaderText = "Historial";
            dgvHistorial.Columns["Valor"].HeaderText = "Detalle";
            dgvHistorial.ClearSelection();
        }
    }
}
