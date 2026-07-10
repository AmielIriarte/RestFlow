using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;
using MaterialSkin.Controls;

namespace UI
{
    public partial class FormUsuarios : MaterialForm
    {
        private const string ClaveOculta = "********";

        private readonly CtrlUsuarios _controlador;
        private readonly UsuarioBE _usuarioAdmin;
        private List<UsuarioBE> _usuarios = new List<UsuarioBE>();
        private UsuarioBE _usuarioSeleccionado;
        private bool _actualizandoClave;

        public FormUsuarios(UsuarioBE usuarioAdmin)
        {
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
            var puedeGestionarUsuarios = CtrlUsuarios.PuedeGestionarUsuarios(_usuarioAdmin);
            _controlador = puedeGestionarUsuarios ? new CtrlUsuarios(usuarioAdmin) : null;

            InitializeComponent();
            RestFlowUserControl.ConfigurarFormulario(this);

            if (!puedeGestionarUsuarios)
            {
                RestFlowUserControl.MsgError("Acceso denegado", "Solo el Administrador y el Gerente pueden gestionar usuarios.");
                Shown += (_, _) => Close();
                return;
            }
            ConfigurarGrid();
            ConfigurarCampoClave();
            CargarUsuarios();
            AjustarLayout();
        }

        private void ConfigurarGrid()
        {
            dgvUsuarios.AutoGenerateColumns = false;
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.MultiSelect = false;

            dgvUsuarios.Columns.Clear();
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 60
            });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNombre",
                HeaderText = "Usuario",
                DataPropertyName = "Nombre",
                Width = 180
            });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTelefono",
                HeaderText = "Teléfono",
                DataPropertyName = "Telefono",
                Width = 140
            });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colEstado",
                HeaderText = "Estado",
                DataPropertyName = "Estado",
                Width = 110
            });
        }

        private void ConfigurarCampoClave()
        {
            txtClave.UseSystemPasswordChar = true;
            txtClave.Enter += txtClave_Enter;
            txtClave.TextChanged += txtClave_TextChanged;
        }

        private void CargarUsuarios()
        {
            _usuarios = _controlador.ObtenerTodosUsuarios()
                .OrderBy(u => u.Nombre)
                .ToList();

            dgvUsuarios.DataSource = _usuarios
                .Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    u.Telefono,
                    Estado = u.Activo ? "Activo" : "Inactivo"
                })
                .ToList();

            RestFlowUserControl.ReaplicarOrden(dgvUsuarios);
            LimpiarCampos();
        }

        private void MostrarUsuarioSeleccionado()
        {
            if (_usuarioSeleccionado == null)
                return;

            txtId.Text = _usuarioSeleccionado.Id.ToString();
            txtNombre.Text = _usuarioSeleccionado.Nombre;
            txtTelefono.Text = _usuarioSeleccionado.Telefono;
            chkDeshabilitar.Checked = !_usuarioSeleccionado.Activo;
            MostrarMarcadorClave();

            var esAdministradorBase = string.Equals(_usuarioSeleccionado.Nombre, "admin", StringComparison.OrdinalIgnoreCase);
            var esUsuarioActual = _usuarioSeleccionado.Id == _usuarioAdmin.Id;
            chkDeshabilitar.Enabled = !esAdministradorBase && !esUsuarioActual;
            btnDesactivar.Enabled = _usuarioSeleccionado.Activo && !esAdministradorBase && !esUsuarioActual;
        }

        private void MostrarMarcadorClave()
        {
            _actualizandoClave = true;
            try
            {
                txtClave.Text = ClaveOculta;
                txtClave.UseSystemPasswordChar = true;
            }
            finally
            {
                _actualizandoClave = false;
            }
        }

        private string ObtenerNuevaClave()
        {
            return string.Equals(txtClave.Text, ClaveOculta, StringComparison.Ordinal)
                ? null
                : txtClave.Text;
        }

        private bool ValidarCampos(bool requiereClave)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                RestFlowUserControl.MsgWarning("Validación", "Ingresá el nombre del usuario.");
                txtNombre.Focus();
                return false;
            }

            if (requiereClave && string.IsNullOrWhiteSpace(txtClave.Text))
            {
                RestFlowUserControl.MsgWarning("Validación", "Ingresá una contraseña.");
                txtClave.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            _usuarioSeleccionado = null;
            txtId.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            chkDeshabilitar.Checked = false;
            chkDeshabilitar.Enabled = true;
            btnDesactivar.Enabled = false;
            _actualizandoClave = true;
            try
            {
                txtClave.Clear();
                txtClave.UseSystemPasswordChar = true;
            }
            finally
            {
                _actualizandoClave = false;
            }

            dgvUsuarios.ClearSelection();
            dgvUsuarios.CurrentCell = null;
        }

        private void AjustarLayout()
        {
            const int margen = 18;
            const int separacion = 12;

            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            groupBoxListado.SetBounds(
                margen,
                74,
                Math.Max(360, (ClientSize.Width / 2) - (margen * 2)),
                ClientSize.Height - 100);

            groupBoxDatos.SetBounds(
                groupBoxListado.Right + separacion,
                groupBoxListado.Top,
                ClientSize.Width - groupBoxListado.Right - margen - separacion,
                groupBoxListado.Height);

            dgvUsuarios.SetBounds(
                10,
                24,
                groupBoxListado.ClientSize.Width - 20,
                groupBoxListado.ClientSize.Height - 34);

            var anchoCampo = Math.Max(180, groupBoxDatos.ClientSize.Width - 130);
            txtId.Width = 80;
            txtNombre.Width = anchoCampo;
            txtClave.Width = anchoCampo;
            txtTelefono.Width = anchoCampo;

            var botonAncho = Math.Max(110, (groupBoxDatos.ClientSize.Width - 44) / 2);
            btnAgregar.SetBounds(12, 182, botonAncho, 36);
            btnModificar.SetBounds(btnAgregar.Right + 10, 182, botonAncho, 36);
            btnDesactivar.SetBounds(12, 228, botonAncho, 36);
            btnLimpiar.SetBounds(btnDesactivar.Right + 10, 228, botonAncho, 36);
            btnCerrar.SetBounds(groupBoxDatos.ClientSize.Width - 122, groupBoxDatos.ClientSize.Height - 48, 110, 36);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado != null)
                {
                    RestFlowUserControl.MsgWarning("Aviso", "Limpiá los campos antes de crear un usuario nuevo.");
                    return;
                }

                if (!ValidarCampos(true))
                    return;

                _controlador.CrearUsuario(txtNombre.Text, txtTelefono.Text, txtClave.Text, !chkDeshabilitar.Checked);
                RestFlowUserControl.MsgInfo("Éxito", "Usuario creado correctamente.");
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                RestFlowUserControl.MsgError("Error", $"Error al crear usuario: {ex.Message}");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    RestFlowUserControl.MsgWarning("Aviso", "Seleccioná un usuario para modificar.");
                    return;
                }

                if (!ValidarCampos(false))
                    return;

                _controlador.ActualizarUsuario(
                    _usuarioSeleccionado.Id,
                    txtNombre.Text,
                    txtTelefono.Text,
                    ObtenerNuevaClave(),
                    !chkDeshabilitar.Checked);

                RestFlowUserControl.MsgInfo("Éxito", "Usuario actualizado correctamente.");
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                RestFlowUserControl.MsgError("Error", $"Error al modificar usuario: {ex.Message}");
            }
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    RestFlowUserControl.MsgWarning("Aviso", "Seleccioná un usuario para desactivar.");
                    return;
                }

                if (MessageBox.Show(
                    $"¿Desactivar el usuario '{_usuarioSeleccionado.Nombre}'?\nEsta es una baja lógica.",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                _controlador.DesactivarUsuario(_usuarioSeleccionado.Id);
                RestFlowUserControl.MsgInfo("Éxito", "Usuario desactivado correctamente.");
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                RestFlowUserControl.MsgError("Error", $"Error al desactivar usuario: {ex.Message}");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null || dgvUsuarios.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["colId"].Value);
            _usuarioSeleccionado = _usuarios.FirstOrDefault(u => u.Id == id);
            MostrarUsuarioSeleccionado();
        }

        private void txtClave_Enter(object sender, EventArgs e)
        {
            if (_usuarioSeleccionado == null || !string.Equals(txtClave.Text, ClaveOculta, StringComparison.Ordinal))
                return;

            _actualizandoClave = true;
            try
            {
                txtClave.Clear();
            }
            finally
            {
                _actualizandoClave = false;
            }
        }

        private void txtClave_TextChanged(object sender, EventArgs e)
        {
            if (_actualizandoClave)
                return;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RestFlowUserControl.AplicarEstilosFormulario(this);
            AjustarLayout();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AjustarLayout();
        }
    }
}
