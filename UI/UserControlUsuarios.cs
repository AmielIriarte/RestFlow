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
        private readonly CtrlUsuarios _controlador;
        private readonly UsuarioBE _usuarioAdmin;
        private List<UsuarioBE> _usuarios = new List<UsuarioBE>();
        private UsuarioBE _usuarioSeleccionado = null;
        private string _claveEncriptadaSeleccionada = string.Empty;
        private string _claveDesencriptadaSeleccionada = string.Empty;

        public UserControlUsuarios()
        {
            InitializeComponent();

            _usuarioAdmin = CtrlSesionUsuario.UsuarioActual;
            _controlador = new CtrlUsuarios();

            txtClave.UseSystemPasswordChar = false;
            ActualizarVisibilidadClave();
            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            if (_controlador != null)
            {
                _usuarios = _controlador.ObtenerTodosUsuarios().OrderBy(u => u.Nombre).ToList();

                dgvUsuarios.DataSource = _usuarios.Select(u => new {
                    u.Id,
                    u.Nombre,
                    u.Clave,
                    u.Telefono,
                    Estado = u.Activo ? "Activo" : "Inactivo"
                }).ToList();

                ReaplicarOrden(dgvUsuarios);
                LimpiarCampos();
            }
        }

        private void MostrarUsuarioSeleccionado()
        {
            if (_usuarioSeleccionado != null)
            {
                txtNombre.Text = _usuarioSeleccionado.Nombre;
                txtTelefono.Text = _usuarioSeleccionado.Telefono;

                _claveEncriptadaSeleccionada = _usuarioSeleccionado.Clave ?? string.Empty;
                _claveDesencriptadaSeleccionada = string.Empty;

                chkMostrarClave.Checked = false;
                ActualizarVisibilidadClave();

                bool esUsuarioActual = _usuarioSeleccionado.Id == _usuarioAdmin.Id;
                btnDesactivar.Enabled = _usuarioSeleccionado.Activo && !esUsuarioActual;
            }
        }

        private void ActualizarVisibilidadClave()
        {
            if (_usuarioSeleccionado != null)
            {
                if (chkMostrarClave.Checked)
                {
                    if (string.IsNullOrEmpty(_claveDesencriptadaSeleccionada))
                    {
                        _claveDesencriptadaSeleccionada =
                            _controlador.ObtenerClaveDesencriptada(_usuarioSeleccionado) ?? string.Empty;
                    }

                    txtClave.Text = _claveDesencriptadaSeleccionada;
                }
                else
                {
                    txtClave.Text = _claveEncriptadaSeleccionada;
                }
            }
        }

        private string ObtenerNuevaClave()
        {
            if (_usuarioSeleccionado == null)
            {
                return txtClave.Text;
            }

            if (string.IsNullOrEmpty(_claveDesencriptadaSeleccionada))
            {
                _claveDesencriptadaSeleccionada =
                    _controlador.ObtenerClaveDesencriptada(_usuarioSeleccionado) ?? string.Empty;
            }

            // Si la clave ingresada coincide con la clave encriptada o desencriptada, no se considera una nueva clave
            bool coincideEncriptada = string.Equals(
                txtClave.Text,
                _claveEncriptadaSeleccionada,
                StringComparison.Ordinal);

            bool coincideDesencriptada = string.Equals(
                txtClave.Text,
                _claveDesencriptadaSeleccionada,
                StringComparison.Ordinal);

            return (coincideEncriptada || coincideDesencriptada) ? null : txtClave.Text;
        }

        private void LimpiarCampos()
        {
            _usuarioSeleccionado = null;
            _claveEncriptadaSeleccionada = string.Empty;
            _claveDesencriptadaSeleccionada = string.Empty;

            txtNombre.Clear();
            txtTelefono.Clear();
            txtClave.Clear();
            btnDesactivar.Enabled = false;
            chkMostrarClave.Checked = false;
            ActualizarVisibilidadClave();

            dgvUsuarios.ClearSelection();
            dgvUsuarios.CurrentCell = null;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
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
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            if (!(dgvUsuarios.CurrentRow == null || dgvUsuarios.CurrentRow.IsNewRow))
            {
                int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["Id"].Value);
                _usuarioSeleccionado = _usuarios.FirstOrDefault(u => u.Id == id);
                MostrarUsuarioSeleccionado();
            }
        }

        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarVisibilidadClave();
        }
    }
}
