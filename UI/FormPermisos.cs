using CTRL_UI;
using CTRL_UI;
using BE;
using Services;

namespace UI
{
    public partial class FormPermisos : Form
    {
        private readonly CtrlPermisos _ctrlPermisos = new CtrlPermisos();
        private readonly UsuarioBE _usuarioAdmin;
        private List<UsuarioBE> _listaUsuarios = [];
        private List<Rol> _listaRoles = [];
        private List<PermisoSimple> _listaPermisos = [];

        public FormPermisos(UsuarioBE usuarioAdmin)
        {
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
            InitializeComponent();

            ValidarAccesoAdmin();
            CargarDatos();
            AsociarEventos();
        }

        private void ValidarAccesoAdmin()
        {
            if (!_usuarioAdmin.TienePermiso("GestionarPermisos"))
            {
                Utils.MsgError("Acceso Denegado", "Solo administradores pueden acceder a esta ventana.");
                this.Close();
            }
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
                CargarTreeViewPermisosPorRol();
                CargarTreeViewRolesPorUsuario();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al cargar datos: {ex.Message}");
            }
        }

        private void AsociarEventos()
        {
            btnAgregarRol.Click += BtnAgregarRol_Click;
            btnModificarRol.Click += BtnModificarRol_Click;
            btnEliminarRol.Click += BtnEliminarRol_Click;
            btnAgregarPermiso.Click += BtnAgregarPermiso_Click;
            btnEliminarPermiso.Click += BtnEliminarPermiso_Click;
        }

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
                LimpiarCampos(groupBox2);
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
                if (!int.TryParse(textBoxIdRol.Text, out int idRol) || idRol <= 0)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un rol válido.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxNombreRol.Text))
                {
                    Utils.MsgError("Validación", "El nombre del rol no puede estar vacío.");
                    return;
                }

                _ctrlPermisos.ActualizarRol(idRol, textBoxNombreRol.Text);
                Utils.MsgInfo("Éxito", "Rol actualizado correctamente.");
                LimpiarCampos(groupBox2);
                CargarDatos();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al actualizar rol: {ex.Message}");
            }
        }

        private void BtnEliminarRol_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textBoxIdRol.Text, out int idRol) || idRol <= 0)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un rol válido.");
                    return;
                }

                var confirmResult = MessageBox.Show("¿Está seguro de que desea eliminar este rol?", "Confirmar", MessageBoxButtons.YesNo);
                if (confirmResult != DialogResult.Yes) return;

                _ctrlPermisos.EliminarRol(idRol);
                Utils.MsgInfo("Éxito", "Rol eliminado correctamente.");
                LimpiarCampos(groupBox2);
                CargarDatos();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al eliminar rol: {ex.Message}");
            }
        }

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
                LimpiarCampos(groupBox3);
                CargarDatos();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al crear permiso: {ex.Message}");
            }
        }

        private void BtnEliminarPermiso_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textBoxIdPermiso.Text, out int idPermiso) || idPermiso <= 0)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un permiso válido.");
                    return;
                }

                var confirmResult = MessageBox.Show("¿Está seguro de que desea eliminar este permiso?", "Confirmar", MessageBoxButtons.YesNo);
                if (confirmResult != DialogResult.Yes) return;

                _ctrlPermisos.EliminarPermiso(idPermiso);
                Utils.MsgInfo("Éxito", "Permiso eliminado correctamente.");
                LimpiarCampos(groupBox3);
                CargarDatos();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al eliminar permiso: {ex.Message}");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LimpiarCampos(Control controlPadre)
        {
            foreach (Control control in controlPadre.Controls)
            {
                if (control is TextBox textBox) textBox.Clear();
                if (control is CheckBox checkBox) checkBox.Checked = false;
                if (control.HasChildren) LimpiarCampos(control);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos(this);
        }

        private void LlenarNodoRecursivo(TreeNodeCollection nodos, PermisoComponent c)
        {
            TreeNode nuevoNodo = new TreeNode(c.Nombre) { Tag = c };
            nuevoNodo.ForeColor = (c is Rol) ? Color.Blue : Color.Black;
            nodos.Add(nuevoNodo);

            foreach (var hijo in c.ObtenerPermisos())
            {
                LlenarNodoRecursivo(nuevoNodo.Nodes, hijo);
            }
        }

        private void CargarTreeViewUsuarios()
        {
            treeViewUsuarios.Nodes.Clear();
            foreach (var usuario in _listaUsuarios)
            {
                TreeNode nodoUsuario = new TreeNode($"{usuario.Nombre} (ID: {usuario.Id})") { Tag = usuario };
                treeViewUsuarios.Nodes.Add(nodoUsuario);

                foreach (var permiso in usuario.Permisos)
                {
                    LlenarNodoRecursivo(nodoUsuario.Nodes, permiso);
                }
            }
            treeViewUsuarios.ExpandAll();
        }

        private void CargarTreeViewRoles()
        {
            treeViewRoles.Nodes.Clear();
            foreach (var rol in _listaRoles)
            {
                LlenarNodoRecursivo(treeViewRoles.Nodes, rol);
            }
            treeViewRoles.ExpandAll();
        }

        private void CargarTreeViewPermisos()
        {
            treeViewPermisos.Nodes.Clear();
            foreach (var permiso in _listaPermisos)
            {
                TreeNode nodo = new TreeNode($"{permiso.Nombre} (ID: {permiso.Id})") { Tag = permiso };
                treeViewPermisos.Nodes.Add(nodo);
            }
        }

        private void CargarTreeViewPermisosPorRol()
        {
            treeViewPermisosPorRol.Nodes.Clear();
            foreach (var rol in _listaRoles)
            {
                LlenarNodoRecursivo(treeViewPermisosPorRol.Nodes, rol);
            }
            treeViewPermisosPorRol.ExpandAll();
        }

        private void CargarTreeViewRolesPorUsuario()
        {
            treeViewRolesPermisosUsuario.Nodes.Clear();
            foreach (var usuario in _listaUsuarios)
            {
                TreeNode nodoUsuario = new TreeNode($"{usuario.Nombre} (ID: {usuario.Id})") { Tag = usuario };
                treeViewRolesPermisosUsuario.Nodes.Add(nodoUsuario);

                foreach (var permiso in usuario.Permisos)
                {
                    LlenarNodoRecursivo(nodoUsuario.Nodes, permiso);
                }
            }
            treeViewRolesPermisosUsuario.ExpandAll();
        }
    }
}
