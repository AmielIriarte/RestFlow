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
        private List<UsuarioBE> _listaUsuarios = new List<UsuarioBE>();
        private List<Rol> _listaRoles = new List<Rol>();
        private List<PermisoSimple> _listaPermisos = new List<PermisoSimple>();
        private UsuarioBE _usuarioSeleccionado;
        private Rol _rolSeleccionado;
        private PermisoSimple _permisoSeleccionado;

        public FormPermisos(UsuarioBE usuarioAdmin)
        {
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
            _ctrlPermisos = new CtrlPermisos(usuarioAdmin);
            InitializeComponent();
            ValidarAccesoAdmin();
            ConfigurarEventos();
            CargarDatos();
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
            // Usuarios
            treeViewUsuarios.NodeMouseClick += TreeViewUsuarios_NodeMouseClick;
            btnAgregarUsuario.Click += BtnAgregarUsuario_Click;
            btnModificarUsuario.Click += BtnModificarUsuario_Click;
            btnEliminarUsuario.Click += BtnEliminarUsuario_Click;
            checkBoxEnriptarDesencriptar.CheckedChanged += CheckBoxEnriptarDesencriptar_CheckedChanged;

            // Roles
            treeViewRoles.NodeMouseClick += TreeViewRoles_NodeMouseClick;
            btnAgregarRol.Click += BtnAgregarRol_Click;
            btnModificarRol.Click += BtnModificarRol_Click;
            btnEliminarRol.Click += BtnEliminarRol_Click;

            // Permisos
            treeViewPermisos.NodeMouseClick += TreeViewPermisos_NodeMouseClick;
            btnAgregarPermiso.Click += BtnAgregarPermiso_Click;
            btnModificarPermiso.Click += BtnModificarPermiso_Click;
            btnEliminarPermiso.Click += BtnEliminarPermiso_Click;

            // Relaciones
            btnAgregarRolAUsuario.Click += BtnAgregarRolAUsuario_Click;
            btnQuitarRolAUsuario.Click += BtnQuitarRolAUsuario_Click;
            btnAgregarPermisoAUsuario.Click += BtnAgregarPermisoAUsuario_Click;
            btnQuitarPermisoAUsuario.Click += BtnQuitarPermisoAUsuario_Click;
            btnAsociarPermisoARol.Click += BtnAsociarPermisoARol_Click;
            btnQuitarPermisoARol.Click += BtnQuitarPermisoARol_Click;

            // Opciones generales
            btnLimpiar.Click += BtnLimpiar_Click;
            btnSalir.Click += (s, e) => this.Close();
        }

        private void CargarDatos()
        {
            try
            {
                _listaUsuarios = _ctrlPermisos.ObtenerTodosUsuarios();
                _listaRoles = _ctrlPermisos.ObtenerTodosRoles();
                _listaPermisos = _ctrlPermisos.ObtenerTodosPermisos();

                CargarTreeViewUsuarios();
                CargarTreeViewRoles();
                CargarTreeViewPermisos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error al cargar datos", ex.Message);
            }
        }

        // ==================== TREEVIEWS ====================

        private void CargarTreeViewUsuarios()
        {
            treeViewUsuarios.Nodes.Clear();

            foreach (var usuario in _listaUsuarios.OrderBy(u => u.Nombre))
            {
                var nodo = treeViewUsuarios.Nodes.Add($"{usuario.Nombre} (ID:{usuario.Id})");
                nodo.Tag = usuario;
                nodo.BackColor = usuario.Activo ? Color.White : Color.LightGray;
            }
        }

        private void CargarTreeViewRoles()
        {
            treeViewRoles.Nodes.Clear();

            foreach (var rol in _listaRoles.OrderBy(r => r.Nombre))
            {
                var nodo = treeViewRoles.Nodes.Add($"{rol.Nombre} (ID:{rol.Id})");
                nodo.Tag = rol;
                nodo.BackColor = Color.LightBlue;
            }
        }

        private void CargarTreeViewPermisos()
        {
            treeViewPermisos.Nodes.Clear();

            foreach (var permiso in _listaPermisos.OrderBy(p => p.Nombre))
            {
                var nodo = treeViewPermisos.Nodes.Add($"{permiso.Nombre} (ID:{permiso.Id})");
                nodo.Tag = permiso;
                nodo.BackColor = Color.LightGreen;
            }
        }

        private void CargarPermisosPorRol(int rolId)
        {
            treeViewPermisosPorRol.Nodes.Clear();
            var rol = _listaRoles.FirstOrDefault(r => r.Id == rolId);

            if (rol == null) return;

            foreach (var permiso in rol.ObtenerPermisos().OrderBy(p => p.Nombre))
            {
                var nodo = treeViewPermisosPorRol.Nodes.Add($"{permiso.Nombre} (ID:{permiso.Id})");
                nodo.Tag = permiso;
                nodo.BackColor = Color.LightGreen;
            }
        }

        private void CargarRolesPermisosDelUsuario(int usuarioId)
        {
            treeViewRolesPermisosUsuario.Nodes.Clear();
            var usuario = _listaUsuarios.FirstOrDefault(u => u.Id == usuarioId);

            if (usuario == null) return;

            foreach (var permiso in usuario.Permisos.OrderBy(p => p.Nombre))
            {
                if (permiso is Rol rol)
                {
                    var nodoRol = treeViewRolesPermisosUsuario.Nodes.Add($"Rol: {rol.Nombre} (ID:{rol.Id})");
                    nodoRol.Tag = rol;
                    nodoRol.BackColor = Color.LightBlue;

                    foreach (var permisoSimple in rol.ObtenerPermisos().OrderBy(p => p.Nombre))
                    {
                        var nodoPermiso = nodoRol.Nodes.Add($"? {permisoSimple.Nombre} (ID:{permisoSimple.Id})");
                        nodoPermiso.Tag = permisoSimple;
                        nodoPermiso.BackColor = Color.LightGreen;
                    }
                }
                else if (permiso is PermisoSimple permisoSimple)
                {
                    var nodo = treeViewRolesPermisosUsuario.Nodes.Add($"? {permisoSimple.Nombre} (ID:{permisoSimple.Id})");
                    nodo.Tag = permisoSimple;
                    nodo.BackColor = Color.LightGreen;
                }
            }
        }

        // ==================== EVENTOS TREEVIEW ====================

        private void TreeViewUsuarios_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is UsuarioBE usuario)
            {
                _usuarioSeleccionado = usuario;
                MostrarDetallesUsuario(usuario);
            }
        }

        private void TreeViewRoles_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is Rol rol)
            {
                _rolSeleccionado = rol;
                MostrarDetallesRol(rol);
            }
        }

        private void TreeViewPermisos_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is PermisoSimple permiso)
            {
                _permisoSeleccionado = permiso;
                textBoxIdPermiso.Text = permiso.Id.ToString();
                textBoxNombrePermiso.Text = permiso.Nombre;
            }
        }

        // ==================== MOSTRAR DETALLES ====================

        private void MostrarDetallesUsuario(UsuarioBE usuario)
        {
            textBoxIdUsuario.Text = usuario.Id.ToString();
            textBoxNombreUsuario.Text = usuario.Nombre;
            textBox1.Text = usuario.Telefono;
            textBoxClaveUsuario.Text = usuario.ClaveEncriptada ? "••••••••" : usuario.Clave;
            checkBoxDeshabilitar.Checked = !usuario.Activo;
            checkBoxEnriptarDesencriptar.Checked = false;

            CargarRolesPermisosDelUsuario(usuario.Id);
        }

        private void MostrarDetallesRol(Rol rol)
        {
            textBoxIdRol.Text = rol.Id.ToString();
            textBoxNombreRol.Text = rol.Nombre;

            CargarPermisosPorRol(rol.Id);
        }

        // ==================== CONTRASEÑA ====================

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
                    var claveDesencriptada = _ctrlPermisos.ObtenerClaveDesencriptada(_usuarioSeleccionado.Id);
                    textBoxClaveUsuario.Text = claveDesencriptada;
                    Utils.MsgInfo("Información", "Contraseña mostrada (acción registrada en bitácora)");
                }
                else
                {
                    textBoxClaveUsuario.Text = _usuarioSeleccionado.ClaveEncriptada ? "••••••••" : _usuarioSeleccionado.Clave;
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al mostrar contraseña: {ex.Message}");
                checkBoxEnriptarDesencriptar.Checked = false;
            }
        }

        // ==================== USUARIOS ====================

        private void BtnAgregarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxNombreUsuario.Text))
                {
                    Utils.MsgError("Validación", "El nombre del usuario no puede estar vacío.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxClaveUsuario.Text) || textBoxClaveUsuario.Text.Length < 4)
                {
                    Utils.MsgError("Validación", "La contraseña debe tener al menos 4 caracteres.");
                    return;
                }

                var nuevoUsuario = new UsuarioBE
                {
                    Nombre = textBoxNombreUsuario.Text,
                    Clave = textBoxClaveUsuario.Text,
                    Telefono = textBox1.Text,
                    Activo = !checkBoxDeshabilitar.Checked
                };

                _ctrlPermisos.CrearUsuario(nuevoUsuario.Nombre, nuevoUsuario.Telefono, nuevoUsuario.Clave, new List<PermisoComponent>());
                Utils.MsgInfo("Éxito", "Usuario creado correctamente.");
                CargarDatos();
                LimpiarCampos();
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
                    Utils.MsgWarning("Aviso", "Selecciona un usuario para modificar.");
                    return;
                }

                _usuarioSeleccionado.Nombre = textBoxNombreUsuario.Text;
                _usuarioSeleccionado.Telefono = textBox1.Text;
                _usuarioSeleccionado.Activo = !checkBoxDeshabilitar.Checked;

                // Si cambió la contraseña
                if (!checkBoxEnriptarDesencriptar.Checked && textBoxClaveUsuario.Text != _usuarioSeleccionado.ObtenerClaveDesencriptada())
                {
                    _usuarioSeleccionado.Clave = textBoxClaveUsuario.Text;
                    _usuarioSeleccionado.ClaveEncriptada = false;
                    _usuarioSeleccionado.EncriptarClave();
                }

                _ctrlPermisos.ActualizarUsuario(_usuarioSeleccionado);
                Utils.MsgInfo("Éxito", "Usuario modificado correctamente.");
                CargarDatos();
                LimpiarCampos();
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
                    Utils.MsgWarning("Aviso", "Selecciona un usuario para eliminar.");
                    return;
                }

                var confirmacion = MessageBox.Show(
                    $"¿Desactivas el usuario '{_usuarioSeleccionado.Nombre}'?\nEsta es una baja lógica (no se elimina)",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    _ctrlPermisos.DesactivarUsuario(_usuarioSeleccionado.Id);
                    Utils.MsgInfo("Éxito", "Usuario desactivado correctamente.");
                    CargarDatos();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al eliminar usuario: {ex.Message}");
            }
        }

        // ==================== ROLES ====================

        private void BtnAgregarRol_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxNombreRol.Text))
                {
                    Utils.MsgError("Validación", "El nombre del rol no puede estar vacío.");
                    return;
                }

                _ctrlPermisos.CrearRol(textBoxNombreRol.Text);
                Utils.MsgInfo("Éxito", "Rol creado correctamente.");
                LimpiarCampos();
                CargarDatos();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al crear rol: {ex.Message}");
            }
        }

        private void BtnModificarRol_Click(object sender, EventArgs e)
        {
            try
            {
                if (_rolSeleccionado == null || string.IsNullOrWhiteSpace(textBoxNombreRol.Text))
                {
                    Utils.MsgWarning("Aviso", "Selecciona un rol y completa los datos.");
                    return;
                }

                _ctrlPermisos.ActualizarRol(_rolSeleccionado.Id, textBoxNombreRol.Text);
                Utils.MsgInfo("Éxito", "Rol modificado correctamente.");
                LimpiarCampos();
                CargarDatos();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al modificar rol: {ex.Message}");
            }
        }

        private void BtnEliminarRol_Click(object sender, EventArgs e)
        {
            try
            {
                if (_rolSeleccionado == null)
                {
                    Utils.MsgWarning("Aviso", "Selecciona un rol para eliminar.");
                    return;
                }

                var confirmacion = MessageBox.Show(
                    $"¿Eliminas el rol '{_rolSeleccionado.Nombre}'?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    _ctrlPermisos.EliminarRol(_rolSeleccionado.Id);
                    Utils.MsgInfo("Éxito", "Rol eliminado correctamente.");
                    LimpiarCampos();
                    CargarDatos();
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al eliminar rol: {ex.Message}");
            }
        }

        // ==================== PERMISOS ====================

        private void BtnAgregarPermiso_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxNombrePermiso.Text))
                {
                    Utils.MsgError("Validación", "El nombre del permiso no puede estar vacío.");
                    return;
                }

                _ctrlPermisos.CrearPermiso(textBoxNombrePermiso.Text);
                Utils.MsgInfo("Éxito", "Permiso creado correctamente.");
                LimpiarCampos();
                CargarDatos();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al crear permiso: {ex.Message}");
            }
        }

        private void BtnModificarPermiso_Click(object sender, EventArgs e)
        {
            try
            {
                if (_permisoSeleccionado == null || string.IsNullOrWhiteSpace(textBoxNombrePermiso.Text))
                {
                    Utils.MsgWarning("Aviso", "Selecciona un permiso y completa los datos.");
                    return;
                }

                _permisoSeleccionado.Nombre = textBoxNombrePermiso.Text;
                _ctrlPermisos.ActualizarRol(_permisoSeleccionado.Id, textBoxNombrePermiso.Text);
                Utils.MsgInfo("Éxito", "Permiso modificado correctamente.");
                LimpiarCampos();
                CargarDatos();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al modificar permiso: {ex.Message}");
            }
        }

        private void BtnEliminarPermiso_Click(object sender, EventArgs e)
        {
            try
            {
                if (_permisoSeleccionado == null)
                {
                    Utils.MsgWarning("Aviso", "Selecciona un permiso para eliminar.");
                    return;
                }

                var confirmacion = MessageBox.Show(
                    $"¿Eliminas el permiso '{_permisoSeleccionado.Nombre}'?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    _ctrlPermisos.EliminarPermiso(_permisoSeleccionado.Id);
                    Utils.MsgInfo("Éxito", "Permiso eliminado correctamente.");
                    LimpiarCampos();
                    CargarDatos();
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al eliminar permiso: {ex.Message}");
            }
        }

        // ==================== RELACIONES ====================

        private void BtnAgregarRolAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null || _rolSeleccionado == null)
                {
                    Utils.MsgWarning("Aviso", "Selecciona un usuario y un rol.");
                    return;
                }

                _ctrlPermisos.AsignarRolAUsuario(_usuarioSeleccionado.Id, _rolSeleccionado);
                Utils.MsgInfo("Éxito", $"Rol '{_rolSeleccionado.Nombre}' asignado al usuario.");
                CargarDatos();
                CargarRolesPermisosDelUsuario(_usuarioSeleccionado.Id);
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al asignar rol: {ex.Message}");
            }
        }

        private void BtnQuitarRolAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null || _rolSeleccionado == null)
                {
                    Utils.MsgWarning("Aviso", "Selecciona un usuario y un rol.");
                    return;
                }

                _ctrlPermisos.EliminarRolDeUsuario(_usuarioSeleccionado.Id, _rolSeleccionado);
                Utils.MsgInfo("Éxito", $"Rol '{_rolSeleccionado.Nombre}' quitado del usuario.");
                CargarDatos();
                CargarRolesPermisosDelUsuario(_usuarioSeleccionado.Id);
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al quitar rol: {ex.Message}");
            }
        }

        private void BtnAgregarPermisoAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null || _permisoSeleccionado == null)
                {
                    Utils.MsgWarning("Aviso", "Selecciona un usuario y un permiso.");
                    return;
                }

                _ctrlPermisos.AsignarPermisoAUsuario(_usuarioSeleccionado.Id, _permisoSeleccionado);
                Utils.MsgInfo("Éxito", $"Permiso '{_permisoSeleccionado.Nombre}' asignado al usuario.");
                CargarDatos();
                CargarRolesPermisosDelUsuario(_usuarioSeleccionado.Id);
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al asignar permiso: {ex.Message}");
            }
        }

        private void BtnQuitarPermisoAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null || _permisoSeleccionado == null)
                {
                    Utils.MsgWarning("Aviso", "Selecciona un usuario y un permiso.");
                    return;
                }

                _ctrlPermisos.EliminarPermisoDeUsuario(_usuarioSeleccionado.Id, _permisoSeleccionado);
                Utils.MsgInfo("Éxito", $"Permiso '{_permisoSeleccionado.Nombre}' quitado del usuario.");
                CargarDatos();
                CargarRolesPermisosDelUsuario(_usuarioSeleccionado.Id);
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al quitar permiso: {ex.Message}");
            }
        }

        private void BtnAsociarPermisoARol_Click(object sender, EventArgs e)
        {
            try
            {
                if (_rolSeleccionado == null || _permisoSeleccionado == null)
                {
                    Utils.MsgWarning("Aviso", "Selecciona un rol y un permiso.");
                    return;
                }

                _ctrlPermisos.AgregarPermisoARol(_rolSeleccionado.Id, _permisoSeleccionado);
                Utils.MsgInfo("Éxito", $"Permiso '{_permisoSeleccionado.Nombre}' asociado al rol.");
                CargarDatos();
                CargarPermisosPorRol(_rolSeleccionado.Id);
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al asociar permiso: {ex.Message}");
            }
        }

        private void BtnQuitarPermisoARol_Click(object sender, EventArgs e)
        {
            try
            {
                if (_rolSeleccionado == null || _permisoSeleccionado == null)
                {
                    Utils.MsgWarning("Aviso", "Selecciona un rol y un permiso.");
                    return;
                }

                _ctrlPermisos.EliminarPermisoDeRol(_rolSeleccionado.Id, _permisoSeleccionado);
                Utils.MsgInfo("Éxito", $"Permiso '{_permisoSeleccionado.Nombre}' quitado del rol.");
                CargarDatos();
                CargarPermisosPorRol(_rolSeleccionado.Id);
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al quitar permiso: {ex.Message}");
            }
        }

        // ==================== UTILIDADES ====================

        private void LimpiarCampos()
        {
            textBoxIdUsuario.Clear();
            textBoxNombreUsuario.Clear();
            textBoxClaveUsuario.Clear();
            textBox1.Clear();
            checkBoxDeshabilitar.Checked = false;
            checkBoxEnriptarDesencriptar.Checked = false;

            textBoxIdRol.Clear();
            textBoxNombreRol.Clear();

            textBoxIdPermiso.Clear();
            textBoxNombrePermiso.Clear();

            treeViewPermisosPorRol.Nodes.Clear();
            treeViewRolesPermisosUsuario.Nodes.Clear();

            _usuarioSeleccionado = null;
            _rolSeleccionado = null;
            _permisoSeleccionado = null;
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LlenarComboBoxRoles()
        {
            // Método auxiliar si se necesita en el futuro
        }
    }
}
