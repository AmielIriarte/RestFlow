using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CTRL_UI;
using BE;
using Services;

namespace UI
{
    public partial class FormPermisos : FormUtils
    {
        private readonly CtrlPermisos _ctrlPermisos;
        private readonly UsuarioBE _usuarioAdmin;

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
                MsgError("Acceso Denegado", "Solo administradores pueden acceder a esta ventana.");
                this.Close();
            }
        }

        private void ConfigurarEventos()
        {
            // Usuarios
            treeViewUsuarios.NodeMouseClick += (s, e) => SeleccionarUsuario(e);
            btnModificarUsuario.Click += (s, e) => ModificarUsuario();
            btnEliminarUsuario.Click += (s, e) => EliminarUsuario();
            checkBoxEnriptarDesencriptar.CheckedChanged += (s, e) => MostrarOcultarContraseña();

            // Roles
            treeViewRoles.NodeMouseClick += (s, e) => SeleccionarRol(e);
            btnAgregarRol.Click += (s, e) => AgregarRol();
            btnModificarRol.Click += (s, e) => ModificarRol();
            btnEliminarRol.Click += (s, e) => EliminarRol();

            // Permisos
            treeViewPermisos.NodeMouseClick += (s, e) => SeleccionarPermiso(e);
            btnAgregarPermiso.Click += (s, e) => AgregarPermiso();
            btnModificarPermiso.Click += (s, e) => ModificarPermiso();
            btnEliminarPermiso.Click += (s, e) => EliminarPermiso();

            // Relaciones
            btnAgregarRolAUsuario.Click += (s, e) => AgregarRolAUsuario();
            btnQuitarRolAUsuario.Click += (s, e) => QuitarRolAUsuario();
            btnAgregarPermisoAUsuario.Click += (s, e) => AgregarPermisoAUsuario();
            btnQuitarPermisoAUsuario.Click += (s, e) => QuitarPermisoAUsuario();
            btnAsociarPermisoARol.Click += (s, e) => AsociarPermisoARol();
            btnQuitarPermisoARol.Click += (s, e) => QuitarPermisoARol();

            // Opciones
            btnLimpiar.Click += (s, e) => LimpiarCampos();
            btnSalir.Click += (s, e) => this.Close();
        }

        private void CargarDatos()
        {
            try
            {
                CargarTreeViewUsuarios();
                CargarTreeViewRoles();
                CargarTreeViewPermisos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al cargar datos: {ex.Message}");
            }
        }

        // ==================== CARGAR TREEVIEWS ====================

        private void CargarTreeViewUsuarios()
        {
            treeViewUsuarios.Nodes.Clear();
            var usuarios = _ctrlPermisos.ObtenerTodosUsuarios();

            foreach (var usuario in usuarios.OrderBy(u => u.Nombre))
            {
                var nodo = treeViewUsuarios.Nodes.Add($"{usuario.Nombre} (ID:{usuario.Id})");
                nodo.Tag = usuario;
            }
        }

        private void CargarTreeViewRoles()
        {
            treeViewRoles.Nodes.Clear();
            var roles = _ctrlPermisos.ObtenerTodosRoles();

            foreach (var rol in roles.OrderBy(r => r.Nombre))
            {
                var nodo = treeViewRoles.Nodes.Add($"{rol.Nombre} (ID:{rol.Id})");
                nodo.Tag = rol;
            }
        }

        private void CargarTreeViewPermisos()
        {
            treeViewPermisos.Nodes.Clear();
            var permisos = _ctrlPermisos.ObtenerTodosPermisos();

            foreach (var permiso in permisos.OrderBy(p => p.Nombre))
            {
                var nodo = treeViewPermisos.Nodes.Add($"{permiso.Nombre} (ID:{permiso.Id})");
                nodo.Tag = permiso;
            }
        }

        private void CargarPermisosPorRol()
        {
            treeViewPermisosPorRol.Nodes.Clear();
            if (_rolSeleccionado == null) return;

            foreach (var permiso in _rolSeleccionado.ObtenerPermisos().OrderBy(p => p.Nombre))
            {
                var nodo = treeViewPermisosPorRol.Nodes.Add($"{permiso.Nombre} (ID:{permiso.Id})");
                nodo.Tag = permiso;
            }
        }

        private void CargarRolesPermisosDelUsuario()
        {
            treeViewRolesPermisosUsuario.Nodes.Clear();
            if (_usuarioSeleccionado == null) return;

            foreach (var permiso in _usuarioSeleccionado.Permisos.OrderBy(p => p.Nombre))
            {
                if (permiso is Rol rol)
                {
                    var nodoRol = treeViewRolesPermisosUsuario.Nodes.Add($"Rol: {rol.Nombre} (ID:{rol.Id})");
                    nodoRol.Tag = rol;

                    foreach (var permisoSimple in rol.ObtenerPermisos().OrderBy(p => p.Nombre))
                    {
                        var nodoPermiso = nodoRol.Nodes.Add($"{permisoSimple.Nombre} (ID:{permisoSimple.Id})");
                        nodoPermiso.Tag = permisoSimple;
                    }
                }
                else if (permiso is PermisoSimple permisoSimple)
                {
                    var nodo = treeViewRolesPermisosUsuario.Nodes.Add($"{permisoSimple.Nombre} (ID:{permisoSimple.Id})");
                    nodo.Tag = permisoSimple;
                }
            }
        }

        // ==================== EVENTOS TREEVIEW ====================

        private void SeleccionarUsuario(TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is UsuarioBE usuario)
            {
                _usuarioSeleccionado = usuario;
                MostrarDetallesUsuario();
            }
        }

        private void SeleccionarRol(TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is Rol rol)
            {
                _rolSeleccionado = rol;
                MostrarDetallesRol();
            }
        }

        private void SeleccionarPermiso(TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is PermisoSimple permiso)
            {
                _permisoSeleccionado = permiso;
                textBoxIdPermiso.Text = permiso.Id.ToString();
                textBoxNombrePermiso.Text = permiso.Nombre;
            }
        }

        // ==================== MOSTRAR DETALLES ====================
        private void MostrarDetallesUsuario()
        {
            textBoxIdUsuario.Text = _usuarioSeleccionado.Id.ToString();
            textBoxNombreUsuario.Text = _usuarioSeleccionado.Nombre;
            textBox1.Text = _usuarioSeleccionado.Telefono;
            textBoxClaveUsuario.Text = _usuarioSeleccionado.ClaveEncriptada ? "••••••••" : _usuarioSeleccionado.Clave;
            checkBoxDeshabilitar.Checked = !_usuarioSeleccionado.Activo;
            checkBoxEnriptarDesencriptar.Checked = false;

            CargarRolesPermisosDelUsuario();
        }

        private void MostrarDetallesRol()
        {
            textBoxIdRol.Text = _rolSeleccionado.Id.ToString();
            textBoxNombreRol.Text = _rolSeleccionado.Nombre;
            CargarPermisosPorRol();
        }

        private void MostrarOcultarContraseña()
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    checkBoxEnriptarDesencriptar.Checked = false;
                    MsgWarning("Aviso", "Selecciona un usuario primero.");
                    return;
                }

                if (checkBoxEnriptarDesencriptar.Checked)
                {
                    var claveDesencriptada = _ctrlPermisos.ObtenerClaveDesencriptada(_usuarioSeleccionado.Id);
                    textBoxClaveUsuario.Text = claveDesencriptada;
                }
                else
                {
                    textBoxClaveUsuario.Text = _usuarioSeleccionado.ClaveEncriptada ? "••••••••" : _usuarioSeleccionado.Clave;
                }
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al mostrar contraseña: {ex.Message}");
                checkBoxEnriptarDesencriptar.Checked = false;
            }
        }

        // ==================== USUARIOS ====================
        private void ModificarUsuario()
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un usuario para modificar.");
                    return;
                }

                _usuarioSeleccionado.Nombre = textBoxNombreUsuario.Text;
                _usuarioSeleccionado.Telefono = textBox1.Text;
                _usuarioSeleccionado.Activo = !checkBoxDeshabilitar.Checked;

                // Si la contraseña cambió
                if (!checkBoxEnriptarDesencriptar.Checked && textBoxClaveUsuario.Text != "••••••••")
                {
                    _usuarioSeleccionado.Clave = textBoxClaveUsuario.Text;
                    _usuarioSeleccionado.ClaveEncriptada = false;
                    _usuarioSeleccionado.EncriptarClave();
                }

                _ctrlPermisos.ActualizarUsuario(_usuarioSeleccionado);
                MsgInfo("Éxito", "Usuario modificado correctamente.");
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al modificar usuario: {ex.Message}");
            }
        }

        private void EliminarUsuario()
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un usuario para eliminar.");
                    return;
                }

                if (MessageBox.Show(
                    $"¿Desactivas el usuario '{_usuarioSeleccionado.Nombre}'?\nEsta es una baja lógica.",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _ctrlPermisos.DesactivarUsuario(_usuarioSeleccionado.Id);
                    MsgInfo("Éxito", "Usuario desactivado correctamente.");
                    CargarDatos();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al eliminar usuario: {ex.Message}");
            }
        }

        // ==================== ROLES ====================
        private void AgregarRol()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxNombreRol.Text))
                {
                    MsgError("Validación", "El nombre del rol no puede estar vacío.");
                    return;
                }

                _ctrlPermisos.CrearRol(textBoxNombreRol.Text);
                MsgInfo("Éxito", "Rol creado correctamente.");
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al crear rol: {ex.Message}");
            }
        }

        private void ModificarRol()
        {
            try
            {
                if (_rolSeleccionado == null || string.IsNullOrWhiteSpace(textBoxNombreRol.Text))
                {
                    MsgWarning("Aviso", "Selecciona un rol y completa los datos.");
                    return;
                }

                _ctrlPermisos.ActualizarRol(_rolSeleccionado.Id, textBoxNombreRol.Text);
                MsgInfo("Éxito", "Rol modificado correctamente.");
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al modificar rol: {ex.Message}");
            }
        }

        private void EliminarRol()
        {
            try
            {
                if (_rolSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un rol para eliminar.");
                    return;
                }

                if (MessageBox.Show(
                    $"¿Eliminas el rol '{_rolSeleccionado.Nombre}'?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _ctrlPermisos.EliminarRol(_rolSeleccionado.Id);
                    MsgInfo("Éxito", "Rol eliminado correctamente.");
                    CargarDatos();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al eliminar rol: {ex.Message}");
            }
        }

        // ==================== PERMISOS ====================
        private void AgregarPermiso()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxNombrePermiso.Text))
                {
                    MsgError("Validación", "El nombre del permiso no puede estar vacío.");
                    return;
                }

                _ctrlPermisos.CrearPermiso(textBoxNombrePermiso.Text);
                MsgInfo("Éxito", "Permiso creado correctamente.");
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al crear permiso: {ex.Message}");
            }
        }

        private void ModificarPermiso()
        {
            try
            {
                if (_permisoSeleccionado == null || string.IsNullOrWhiteSpace(textBoxNombrePermiso.Text))
                {
                    MsgWarning("Aviso", "Selecciona un permiso y completa los datos.");
                    return;
                }

                _permisoSeleccionado.Nombre = textBoxNombrePermiso.Text;
                MsgInfo("Éxito", "Permiso modificado correctamente.");
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al modificar permiso: {ex.Message}");
            }
        }

        private void EliminarPermiso()
        {
            try
            {
                if (_permisoSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un permiso para eliminar.");
                    return;
                }

                if (MessageBox.Show(
                    $"¿Eliminas el permiso '{_permisoSeleccionado.Nombre}'?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _ctrlPermisos.EliminarPermiso(_permisoSeleccionado.Id);
                    MsgInfo("Éxito", "Permiso eliminado correctamente.");
                    CargarDatos();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al eliminar permiso: {ex.Message}");
            }
        }

        // ==================== RELACIONES ====================

        private void AgregarRolAUsuario()
        {
            try
            {
                if (_usuarioSeleccionado == null || _rolSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un usuario y un rol.");
                    return;
                }

                _ctrlPermisos.AsignarRolAUsuario(_usuarioSeleccionado.Id, _rolSeleccionado);
                MsgInfo("Éxito", $"Rol asignado correctamente.");
                CargarDatos();
                CargarRolesPermisosDelUsuario();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al asignar rol: {ex.Message}");
            }
        }

        private void QuitarRolAUsuario()
        {
            try
            {
                if (_usuarioSeleccionado == null || _rolSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un usuario y un rol.");
                    return;
                }

                _ctrlPermisos.EliminarRolDeUsuario(_usuarioSeleccionado.Id, _rolSeleccionado);
                MsgInfo("Éxito", "Rol quitado correctamente.");
                CargarDatos();
                CargarRolesPermisosDelUsuario();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al quitar rol: {ex.Message}");
            }
        }

        private void AgregarPermisoAUsuario()
        {
            try
            {
                if (_usuarioSeleccionado == null || _permisoSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un usuario y un permiso.");
                    return;
                }

                _ctrlPermisos.AsignarPermisoAUsuario(_usuarioSeleccionado.Id, _permisoSeleccionado);
                MsgInfo("Éxito", "Permiso asignado correctamente.");
                CargarDatos();
                CargarRolesPermisosDelUsuario();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al asignar permiso: {ex.Message}");
            }
        }

        private void QuitarPermisoAUsuario()
        {
            try
            {
                if (_usuarioSeleccionado == null || _permisoSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un usuario y un permiso.");
                    return;
                }

                _ctrlPermisos.EliminarPermisoDeUsuario(_usuarioSeleccionado.Id, _permisoSeleccionado);
                MsgInfo("Éxito", "Permiso quitado correctamente.");
                CargarDatos();
                CargarRolesPermisosDelUsuario();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al quitar permiso: {ex.Message}");
            }
        }

        private void AsociarPermisoARol()
        {
            try
            {
                if (_rolSeleccionado == null || _permisoSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un rol y un permiso.");
                    return;
                }

                _ctrlPermisos.AgregarPermisoARol(_rolSeleccionado.Id, _permisoSeleccionado);
                MsgInfo("Éxito", "Permiso asociado correctamente.");
                CargarDatos();
                CargarPermisosPorRol();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al asociar permiso: {ex.Message}");
            }
        }

        private void QuitarPermisoARol()
        {
            try
            {
                if (_rolSeleccionado == null || _permisoSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un rol y un permiso.");
                    return;
                }

                _ctrlPermisos.EliminarPermisoDeRol(_rolSeleccionado.Id, _permisoSeleccionado);
                MsgInfo("Éxito", "Permiso quitado correctamente.");
                CargarDatos();
                CargarPermisosPorRol();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al quitar permiso: {ex.Message}");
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
    }
}
