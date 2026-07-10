using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;
using Services;

namespace UI
{
    public partial class UserControlClientes : RestFlowUserControl
    {
        public UserControlClientes()
        {
            InitializeComponent();
        }

        private readonly CtrlClientes _controlador;

        private List<ClienteBE> _clientes = new List<ClienteBE>();
        private ClienteBE _clienteSeleccionado;

        public UserControlClientes(UsuarioBE usuario)
        {
            _controlador = new CtrlClientes(usuario);

            InitializeComponent();
            ConfigurarGrid();
            CargarClientes();
            AplicarPermisosVista();
        }

        private void ConfigurarGrid()
        {
            gridClientes.AutoGenerateColumns = false;
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 150 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Teléfono", DataPropertyName = "Telefono", Width = 120 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email", DataPropertyName = "Email", Width = 180 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "F. Nacimiento", DataPropertyName = "FechaNacimiento", Width = 130 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Visitas", DataPropertyName = "Visitas", Width = 75 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mesa favorita", DataPropertyName = "MesaFavorita", Width = 120 });
            gridClientes.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Plato más consumido", DataPropertyName = "PlatoFavorito", Width = 180 });
        }

        private void CargarClientes()
        {
            _clientes = _controlador.ObtenerTodos();
            foreach (var cliente in _clientes)
                _controlador.SincronizarHistorial(cliente.Id);
            _clientes = _controlador.ObtenerTodos();
            gridClientes.DataSource = _clientes.Select(c => new
            {
                c.Id,
                c.Nombre,
                c.Telefono,
                c.Email,
                FechaNacimiento = c.FechaNacimiento.ToString("dd/MM/yyyy"),
                Visitas = c.Historial?.FrecuenciaVisitas ?? 0,
                MesaFavorita = c.Historial?.MesaFavorita ?? "-",
                PlatoFavorito = c.Historial?.PlatoMasConsumido ?? "-"
            }).ToList();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtPreferencias.Clear();
            txtComentarios.Clear();
            lblHistorial.Text = "Historial: seleccione un cliente";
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
            txtPreferencias.Text = _clienteSeleccionado.Historial?.Preferencias ?? string.Empty;
            txtComentarios.Text = _clienteSeleccionado.Historial?.Comentarios ?? string.Empty;
            MostrarHistorial(_clienteSeleccionado);
        }

        private void RegistrarCliente()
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
                var coincidencia = _controlador.BuscarCoincidencia(txtNombre.Text, txtTelefono.Text, txtEmail.Text);
                if (coincidencia != null)
                {
                    _clienteSeleccionado = coincidencia;
                    txtNombre.Text = coincidencia.Nombre;
                    txtTelefono.Text = coincidencia.Telefono;
                    txtEmail.Text = coincidencia.Email;
                    dtpFechaNacimiento.Value = coincidencia.FechaNacimiento;
                    txtPreferencias.Text = coincidencia.Historial?.Preferencias ?? string.Empty;
                    txtComentarios.Text = coincidencia.Historial?.Comentarios ?? string.Empty;
                    MostrarHistorial(coincidencia);
                    MsgInfo("Cliente existente", "El cliente ya estaba registrado y se cargó su historial.");
                    return;
                }

                var cliente = new ClienteBE
                {
                    Id = _clientes.Any() ? _clientes.Max(c => c.Id) + 1 : 1,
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
                MsgInfo("Éxito", "Cliente registrado exitosamente.");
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
                _clienteSeleccionado.Historial ??= new ClienteBE.HistorialClienteBE();
                _clienteSeleccionado.Historial.Preferencias = txtPreferencias.Text.Trim();
                _clienteSeleccionado.Historial.Comentarios = txtComentarios.Text.Trim();

                _controlador.Actualizar(_clienteSeleccionado);
                MsgInfo("Éxito", "Cliente modificado exitosamente.");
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
                    _controlador.Eliminar(_clienteSeleccionado.Id);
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

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            RegistrarCliente();
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            ModificarCliente();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            EliminarCliente();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void GridClientes_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarCliente();
        }

        private void MostrarHistorial(ClienteBE cliente)
        {
            var historial = cliente?.Historial ?? new ClienteBE.HistorialClienteBE();
            var ultimaVisita = historial.UltimaVisita.HasValue
                ? historial.UltimaVisita.Value.ToString("dd/MM/yyyy HH:mm")
                : "Sin visitas";
            lblHistorial.Text = $"Historial: {historial.ReservasRegistradas} reservas ({historial.ReservasCanceladas} canceladas) | "
                + $"{historial.PedidosRealizados} pedidos | {historial.FacturasEmitidas} facturas | Última visita: {ultimaVisita}";
        }
        private void AplicarPermisosVista()
        {
            if (_controlador == null)
                return;

            var puedeRegistrar = _controlador.TieneAlguno(PermisosSistema.GestionarClientes, PermisosSistema.RegistrarCliente);
            var puedeModificar = _controlador.TieneAlguno(PermisosSistema.GestionarClientes, PermisosSistema.ModificarCliente);
            var puedeEliminar = _controlador.TieneAlguno(PermisosSistema.GestionarClientes, PermisosSistema.EliminarCliente);
            var puedeEditar = puedeRegistrar || puedeModificar;

            AplicarPermisoEdicion(puedeEditar, txtNombre, txtTelefono, txtEmail, dtpFechaNacimiento, txtPreferencias, txtComentarios);
            AplicarPermisoAccion(puedeRegistrar, btnRegistrar);
            AplicarPermisoAccion(puedeModificar, btnModificar);
            AplicarPermisoAccion(puedeEliminar, btnEliminar);
        }
    }
}


