using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlUsuarios : RestFlowUserControl
    {
        protected override bool AplicarLayoutResponsivoEnRuntime => false;
        protected override bool PreservarLayoutDelDesigner => true;
        protected override bool HabilitarScrollAutomatico => true;

        private readonly CtrlUsuarios _controlador;
        private readonly UsuarioBE _usuarioAdmin;
        private List<UsuarioBE> _usuarios = new List<UsuarioBE>();
        private UsuarioBE _usuarioSeleccionado;
        private string _claveOriginalSeleccionada = string.Empty;

        public UserControlUsuarios()
        {
            InitializeComponent();
            if (EnModoDisenio)
                return;

            _usuarioAdmin = SesionUsuario.UsuarioActual;
            var puedeGestionarUsuarios = CtrlUsuarios.PuedeGestionarUsuarios(_usuarioAdmin);
            _controlador = puedeGestionarUsuarios ? new CtrlUsuarios() : null;

            if (!puedeGestionarUsuarios)
            {
                MsgError("Acceso denegado", "El usuario no tiene permiso para gestionar usuarios.");
                return;
            }

            ConfigurarLayoutEstatico();
            ConfigurarCampoClave();
            CargarUsuarios();
        }

        private void ConfigurarLayoutEstatico()
        {
            groupBoxDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            groupBoxListado.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            groupBoxListado.BringToFront();
            dgvUsuarios.BringToFront();
        }

        private void ConfigurarCampoClave()
        {
            ActualizarVisibilidadClave();
        }

        private void CargarUsuarios()
        {
            if (_controlador == null)
                return;

            _usuarios = _controlador.ObtenerTodosUsuarios()
                .OrderBy(u => u.Nombre)
                .ToList();

            dgvUsuarios.DataSource = _usuarios
                .Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    u.Clave,
                    u.Telefono,
                    Estado = u.Activo ? "Activo" : "Inactivo"
                })
                .ToList();

            ReaplicarOrden(dgvUsuarios);
            LimpiarCampos();
        }

        private void MostrarUsuarioSeleccionado()
        {
            if (_usuarioSeleccionado == null)
                return;

            txtId.Text = _usuarioSeleccionado.Id.ToString();
            txtNombre.Text = _usuarioSeleccionado.Nombre;
            txtTelefono.Text = _usuarioSeleccionado.Telefono;
            _claveOriginalSeleccionada = _controlador.ObtenerClaveDesencriptada(_usuarioSeleccionado.Id) ?? string.Empty;
            txtClave.Text = _claveOriginalSeleccionada;
            ActualizarVisibilidadClave();

            var esAdministradorBase = _controlador.EsUsuarioAdministradorBase(_usuarioSeleccionado);
            var esUsuarioActual = _usuarioSeleccionado.Id == _usuarioAdmin.Id;
            btnDesactivar.Enabled = _usuarioSeleccionado.Activo && !esAdministradorBase && !esUsuarioActual;
        }

        private void ActualizarVisibilidadClave()
        {
            txtClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
        }

        private string ObtenerNuevaClave()
        {
            return _usuarioSeleccionado != null
                && string.Equals(txtClave.Text, _claveOriginalSeleccionada, StringComparison.Ordinal)
                ? null
                : txtClave.Text;
        }

        private bool ValidarCampos(bool requiereClave)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MsgAlerta("Validacion", "Ingresa el nombre del usuario.");
                txtNombre.Focus();
                return false;
            }

            if (requiereClave && string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MsgAlerta("Validacion", "Ingresa una contrasena.");
                txtClave.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            _usuarioSeleccionado = null;
            _claveOriginalSeleccionada = string.Empty;
            txtId.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            btnDesactivar.Enabled = false;
            chkMostrarClave.Checked = false;
            txtClave.Clear();
            ActualizarVisibilidadClave();

            dgvUsuarios.ClearSelection();
            dgvUsuarios.CurrentCell = null;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado != null)
                {
                    MsgAlerta("Aviso", "Limpia los campos antes de crear un usuario nuevo.");
                    return;
                }

                if (!ValidarCampos(true))
                    return;

                _controlador.CrearUsuario(txtNombre.Text, txtTelefono.Text, txtClave.Text, true);
                MsgInfo("Exito", "Usuario creado correctamente.");
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al crear usuario: {ex.Message}");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    MsgAlerta("Aviso", "Selecciona un usuario para modificar.");
                    return;
                }

                if (!ValidarCampos(false))
                    return;

                _controlador.ActualizarUsuario(
                    _usuarioSeleccionado.Id,
                    txtNombre.Text,
                    txtTelefono.Text,
                    ObtenerNuevaClave(),
                    _usuarioSeleccionado.Activo);

                MsgInfo("Exito", "Usuario actualizado correctamente.");
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al modificar usuario: {ex.Message}");
            }
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    MsgAlerta("Aviso", "Selecciona un usuario para desactivar.");
                    return;
                }

                if (MessageBox.Show(
                    $"Desactivar el usuario '{_usuarioSeleccionado.Nombre}'?{Environment.NewLine}Esta es una baja logica.",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                _controlador.DesactivarUsuario(_usuarioSeleccionado.Id);
                MsgInfo("Exito", "Usuario desactivado correctamente.");
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al desactivar usuario: {ex.Message}");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            if (FindForm() is FormUsuarios formUsuarios)
            {
                formUsuarios.Close();
                return;
            }

            if (FindForm() is FormMenuPrincipal menuPrincipal)
            {
                menuPrincipal.MostrarInicio();
                return;
            }

            CerrarVista();
        }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null || dgvUsuarios.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["Id"].Value);
            _usuarioSeleccionado = _usuarios.FirstOrDefault(u => u.Id == id);
            MostrarUsuarioSeleccionado();
        }

        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarVisibilidadClave();
        }
    }
}
