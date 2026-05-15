using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CTRL_UI;
using BE;
using Services;

namespace UI
{
    public partial class FormPermisos : Form
    {
        private readonly CtrlPermisos _ctrlPermisos;
        private readonly UsuarioBE _usuarioAdmin;
        private List<UsuarioBE> _listaUsuarios;
        private UsuarioBE _usuarioSeleccionado;
        private string _claveDesencriptadaMostrada = "";

        public FormPermisos(UsuarioBE usuarioAdmin)
        {
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
            _ctrlPermisos = new CtrlPermisos(usuarioAdmin);
            InitializeComponent();

            ValidarAccesoAdmin();
            CargarDatos();
            ConfigurarEventos();
        }

        private void ValidarAccesoAdmin()
        {
            if (!_usuarioAdmin.TienePermiso("GestionarPermisos"))
            {
                Utils.MsgError("Acceso Denegado", "Solo administradores pueden acceder a esta ventana.");
                this.Close();
            }
        }

        private void ConfigurarEventos()
        {
            treeViewUsuarios.NodeMouseClick += TreeViewUsuarios_NodeMouseClick;
            checkBoxEnriptarDesencriptar.CheckedChanged += CheckBoxEnriptarDesencriptar_CheckedChanged;
            btnAgregarUsuario.Click += BtnAgregarUsuario_Click;
            btnModificarUsuario.Click += BtnModificarUsuario_Click;
            btnEliminarUsuario.Click += BtnEliminarUsuario_Click;
        }

        private void CargarDatos()
        {
            try
            {
                LimpiarFormulario();
                CargarTreeViewUsuarios();
                LlenarComboBoxRoles();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al cargar datos: {ex.Message}");
            }
        }

        /// <summary>
        /// Carga la lista de usuarios en el TreeView.
        /// </summary>
        private void CargarTreeViewUsuarios()
        {
            try
            {
                treeViewUsuarios.Nodes.Clear();
                _listaUsuarios = _ctrlPermisos.ObtenerTodosLosUsuarios();

                foreach (var usuario in _listaUsuarios.OrderBy(u => u.Nombre))
                {
                    var nodo = treeViewUsuarios.Nodes.Add($"{usuario.Nombre} (ID: {usuario.Id})");
                    nodo.Tag = usuario;
                    nodo.BackColor = usuario.Activo ? Color.White : Color.LightGray;

                    // Agregar roles como subnodos
                    foreach (var rol in usuario.Permisos.OfType<Rol>())
                    {
                        var nodoRol = nodo.Nodes.Add($"Rol: {rol.Nombre}");
                        nodoRol.BackColor = Color.LightBlue;
                    }
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al cargar usuarios: {ex.Message}");
            }
        }

        private void LlenarComboBoxRoles()
        {
            try
            {
                var roles = new List<string>
                {
                    "Administrador",
                    "Mozo",
                    "Cocinero",
                    "Cajero",
                    "Recepcionista"
                };

                comboBoxRol.DataSource = roles;
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al llenar roles: {ex.Message}");
            }
        }

        private void LimpiarFormulario()
        {
            textBoxIdUsuario.Clear();
            textBoxNombreUsuario.Clear();
            textBoxClaveUsuario.Clear();
            textBoxClaveDesencriptada.Clear();
            checkBoxActivo.Checked = true;
            checkBoxEnriptarDesencriptar.Checked = false;
            treeViewRolesPermisosUsuario.Nodes.Clear();
            _usuarioSeleccionado = null;
            _claveDesencriptadaMostrada = "";
        }

        // ==================== EVENTOS DEL TREEVIEW ====================

        private void TreeViewUsuarios_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            try
            {
                if (e.Node.Tag is UsuarioBE usuario)
                {
                    _usuarioSeleccionado = usuario;
                    MostrarDetallesUsuario(usuario);
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al seleccionar usuario: {ex.Message}");
            }
        }

        /// <summary>
        /// Muestra los detalles del usuario seleccionado en el formulario.
        /// </summary>
        private void MostrarDetallesUsuario(UsuarioBE usuario)
        {
            try
            {
                textBoxIdUsuario.Text = usuario.Id.ToString();
                textBoxNombreUsuario.Text = usuario.Nombre;
                textBoxTelefono.Text = usuario.Telefono;
                textBoxClaveUsuario.Text = "***" + (usuario.ClaveEncriptada ? " (Encriptada)" : " (Plana)");
                textBoxClaveDesencriptada.Clear();
                checkBoxActivo.Checked = usuario.Activo;
                checkBoxEnriptarDesencriptar.Checked = false;
                _claveDesencriptadaMostrada = "";

                // Cargar permisos/roles
                CargarPermisosDelUsuario(usuario.Id);
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al mostrar detalles: {ex.Message}");
            }
        }

        /// <summary>
        /// Carga y muestra los permisos del usuario en el TreeView.
        /// </summary>
        private void CargarPermisosDelUsuario(int usuarioId)
        {
            try
            {
                treeViewRolesPermisosUsuario.Nodes.Clear();
                var permisos = _ctrlPermisos.ObtenerPermisosDelUsuario(usuarioId);

                foreach (var permiso in permisos)
                {
                    if (permiso is Rol rol)
                    {
                        var nodoRol = treeViewRolesPermisosUsuario.Nodes.Add($"Rol: {rol.Nombre}");
                        nodoRol.Tag = rol;
                        nodoRol.BackColor = Color.LightBlue;

                        // Agregar permisos simples del rol
                        foreach (var permisoSimple in rol.ObtenerPermisos().OfType<PermisoSimple>())
                        {
                            var nodoPermiso = nodoRol.Nodes.Add($"? {permisoSimple.Nombre}");
                            nodoPermiso.BackColor = Color.LightGreen;
                        }
                    }
                    else if (permiso is PermisoSimple permisoSimple)
                    {
                        var nodoPermiso = treeViewRolesPermisosUsuario.Nodes.Add($"? {permisoSimple.Nombre}");
                        nodoPermiso.BackColor = Color.LightGreen;
                    }
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al cargar permisos: {ex.Message}");
            }
        }

        // ==================== EVENTOS DE CONTRASEÑA ====================

        private void CheckBoxEnriptarDesencriptar_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    checkBoxEnriptarDesencriptar.Checked = false;
                    Utils.MsgWarning("Aviso", "Selecciona un usuario primero");
                    return;
                }

                if (checkBoxEnriptarDesencriptar.Checked)
                {
                    // Mostrar contraseña desencriptada
                    _claveDesencriptadaMostrada = _ctrlPermisos.ObtenerClaveDesencriptada(_usuarioSeleccionado.Id);
                    textBoxClaveDesencriptada.Text = _claveDesencriptadaMostrada;
                    Utils.MsgInfo("Información", "Contraseña desencriptada mostrada (registrada en bitácora)");
                }
                else
                {
                    // Ocultar contraseña
                    textBoxClaveDesencriptada.Clear();
                    _claveDesencriptadaMostrada = "";
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al desencriptar contraseña: {ex.Message}");
                checkBoxEnriptarDesencriptar.Checked = false;
            }
        }

        // ==================== BOTONES ABM USUARIOS ====================

        private void BtnAgregarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                var nombre = PromptUsuario.Mostrar("Nuevo Usuario", "Ingresa el nombre del usuario:");
                if (string.IsNullOrWhiteSpace(nombre))
                    return;

                var clave = PromptUsuario.Mostrar("Contraseña", "Ingresa la contraseña del usuario:");
                if (string.IsNullOrWhiteSpace(clave) || clave.Length < 4)
                {
                    Utils.MsgError("Error", "La contraseña debe tener al menos 4 caracteres");
                    return;
                }

                var telefono = PromptUsuario.Mostrar("Teléfono", "Ingresa el teléfono del usuario (opcional):");

                var permisos = new List<PermisoComponent>();
                if (comboBoxRol.SelectedItem != null)
                {
                    var nombreRol = comboBoxRol.SelectedItem.ToString();
                    permisos.Add(_ctrlPermisos.CrearRol(nombreRol, new List<PermisoComponent>()));
                }

                _ctrlPermisos.CrearUsuario(nombre, telefono, clave, permisos);
                Utils.MsgInfo("Éxito", $"Usuario '{nombre}' creado correctamente");
                CargarTreeViewUsuarios();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al crear usuario: {ex.Message}");
            }
        }

        private void BtnModificarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    Utils.MsgWarning("Aviso", "Selecciona un usuario para modificar");
                    return;
                }

                _usuarioSeleccionado.Telefono = textBoxTelefono.Text;
                _usuarioSeleccionado.Activo = checkBoxActivo.Checked;

                _ctrlPermisos.ActualizarUsuario(_usuarioSeleccionado);
                Utils.MsgInfo("Éxito", "Usuario modificado correctamente");
                CargarTreeViewUsuarios();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al modificar usuario: {ex.Message}");
            }
        }

        private void BtnEliminarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    Utils.MsgWarning("Aviso", "Selecciona un usuario para eliminar");
                    return;
                }

                var confirmacion = MessageBox.Show(
                    $"¿Desactivas el usuario '{_usuarioSeleccionado.Nombre}'?\\nEsta es una baja lógica (no se elimina)",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    _ctrlPermisos.DesactivarUsuario(_usuarioSeleccionado.Id);
                    Utils.MsgInfo("Éxito", "Usuario desactivado correctamente");
                    CargarTreeViewUsuarios();
                    LimpiarFormulario();
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al eliminar usuario: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Formulario auxiliar para ingresar datos.
    /// </summary>
    public static class PromptUsuario
    {
        public static string Mostrar(string titulo, string mensaje)
        {
            var form = new Form
            {
                Text = titulo,
                Width = 300,
                Height = 150,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var label = new Label { Left = 20, Top = 20, Text = mensaje, Width = 250 };
            var textBox = new TextBox { Left = 20, Top = 50, Width = 250 };
            var okButton = new Button { Text = "OK", Left = 120, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            var cancelButton = new Button { Text = "Cancelar", Left = 200, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

            form.Controls.Add(label);
            form.Controls.Add(textBox);
            form.Controls.Add(okButton);
            form.Controls.Add(cancelButton);
            form.AcceptButton = okButton;
            form.CancelButton = cancelButton;

            return form.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }
    }
}
