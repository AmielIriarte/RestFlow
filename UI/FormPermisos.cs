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
                CargarTreeViewPermisos();
                CargarTreeViewRoles();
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
            treeViewUsuarios.AfterSelect += TreeViewUsuarios_AfterSelect;
            treeViewRoles.AfterSelect += TreeViewRoles_AfterSelect;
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

        private void LlenarNodoRecursivo(TreeNodeCollection nodos, Rol rol, HashSet<int> visitados = null)
        {
            visitados ??= new HashSet<int>();

            // Evitar ciclos infinitos
            if (visitados.Contains(rol.Id))
                return;

            visitados.Add(rol.Id);

            TreeNode nuevoNodo = new TreeNode($"{rol.Nombre} (ID: {rol.Id})") { Tag = rol };
            nuevoNodo.ForeColor = Color.Blue;
            nodos.Add(nuevoNodo);

            // Agregar solo los permisos simples del rol
            foreach (var permiso in rol.ObtenerPermisos().OfType<PermisoSimple>())
            {
                TreeNode nodoPermiso = new TreeNode($"{permiso.Nombre} (ID: {permiso.Id})") { Tag = permiso };
                nodoPermiso.ForeColor = Color.Black;
                nuevoNodo.Nodes.Add(nodoPermiso);
            }

            // Agregar roles anidados (sin permisos duplicados)
            foreach (var rolAnidado in rol.ObtenerPermisos().OfType<Rol>())
            {
                LlenarNodoRecursivo(nuevoNodo.Nodes, rolAnidado, visitados);
            }
        }

        private void CargarTreeViewUsuarios()
        {
            treeViewUsuarios.Nodes.Clear();

            // Solo nombres de usuarios sin duplicados
            var usuariosUnicos = _listaUsuarios.DistinctBy(u => u.Id).ToList();

            foreach (var usuario in usuariosUnicos)
            {
                TreeNode nodoUsuario = new TreeNode($"{usuario.Nombre} (ID: {usuario.Id})") { Tag = usuario };
                nodoUsuario.ForeColor = Color.Black;
                treeViewUsuarios.Nodes.Add(nodoUsuario);
            }
        }

        private void CargarTreeViewRoles()
        {
            treeViewRoles.Nodes.Clear();

            // Todos los roles disponibles sin duplicados
            var rolesUnicos = _listaRoles.DistinctBy(r => r.Id).ToList();

            foreach (var rol in rolesUnicos)
            {
                TreeNode nodoRol = new TreeNode($"{rol.Nombre} (ID: {rol.Id})") { Tag = rol };
                nodoRol.ForeColor = Color.Blue;
                treeViewRoles.Nodes.Add(nodoRol);
            }
        }

        private void CargarTreeViewPermisos()
        {
            treeViewPermisos.Nodes.Clear();

            // Todos los permisos simples sin duplicados
            var permisosUnicos = _listaPermisos.DistinctBy(p => p.Id).ToList();

            foreach (var permiso in permisosUnicos)
            {
                TreeNode nodo = new TreeNode($"{permiso.Nombre} (ID: {permiso.Id})") { Tag = permiso };
                nodo.ForeColor = Color.Black;
                treeViewPermisos.Nodes.Add(nodo);
            }
        }

        private void CargarTreeViewPermisosPorRol()
        {
            treeViewPermisosPorRol.Nodes.Clear();

            // Todos los permisos simples que tengan los roles del sistema
            var rolesUnicos = _listaRoles.DistinctBy(r => r.Id).ToList();
            var visitados = new HashSet<int>();

            foreach (var rol in rolesUnicos)
            {
                LlenarNodoRecursivo(treeViewPermisosPorRol.Nodes, rol, visitados);
            }

            treeViewPermisosPorRol.ExpandAll();
        }

        private void CargarTreeViewRolesPorUsuario()
        {
            // Este método se llamará cuando se seleccione un usuario
            // Por ahora, inicializamos vacío
            treeViewRolesPermisosUsuario.Nodes.Clear();
        }

        private void TreeViewUsuarios_AfterSelect(object sender, TreeViewEventArgs e)
        {
            // Se ejecuta cuando el usuario hace click en un usuario del treeViewUsuarios
            MostrarRolesPermisosDelUsuario(e.Node);
        }

        private void MostrarRolesPermisosDelUsuario(TreeNode nodoUsuario)
        {
            treeViewRolesPermisosUsuario.Nodes.Clear();

            if (nodoUsuario?.Tag is not UsuarioBE usuario)
                return;

            // Crear nodo del usuario
            TreeNode nodoUsuarioRaiz = new TreeNode($"{usuario.Nombre} (ID: {usuario.Id})") { Tag = usuario };
            nodoUsuarioRaiz.ForeColor = Color.Black;
            treeViewRolesPermisosUsuario.Nodes.Add(nodoUsuarioRaiz);

            // Agregar roles y permisos del usuario
            var visitados = new HashSet<int>();

            foreach (var permiso in usuario.Permisos)
            {
                if (permiso is Rol rol)
                {
                    // Mostrar rol y sus permisos
                    LlenarNodoRecursivoConPermisos(nodoUsuarioRaiz.Nodes, rol, visitados);
                }
                else if (permiso is PermisoSimple permisoSimple)
                {
                    // Mostrar permiso simple directo
                    TreeNode nodoPermiso = new TreeNode($"{permisoSimple.Nombre} (ID: {permisoSimple.Id})") { Tag = permisoSimple };
                    nodoPermiso.ForeColor = Color.Black;
                    nodoUsuarioRaiz.Nodes.Add(nodoPermiso);
                }
            }

            treeViewRolesPermisosUsuario.ExpandAll();
        }

        private void LlenarNodoRecursivoConPermisos(TreeNodeCollection nodos, Rol rol, HashSet<int> visitados)
        {
            // Evitar ciclos infinitos
            if (visitados.Contains(rol.Id))
                return;

            visitados.Add(rol.Id);

            TreeNode nuevoNodo = new TreeNode($"{rol.Nombre} (ID: {rol.Id})") { Tag = rol };
            nuevoNodo.ForeColor = Color.Blue;
            nodos.Add(nuevoNodo);

            // Agregar solo los permisos simples del rol
            foreach (var permiso in rol.ObtenerPermisos().OfType<PermisoSimple>())
            {
                TreeNode nodoPermiso = new TreeNode($"{permiso.Nombre} (ID: {permiso.Id})") { Tag = permiso };
                nodoPermiso.ForeColor = Color.Black;
                nuevoNodo.Nodes.Add(nodoPermiso);
            }

            // Agregar roles anidados (sin permisos duplicados)
            foreach (var rolAnidado in rol.ObtenerPermisos().OfType<Rol>())
            {
                LlenarNodoRecursivoConPermisos(nuevoNodo.Nodes, rolAnidado, visitados);
            }
        }

        private void TreeViewRoles_AfterSelect(object sender, TreeViewEventArgs e)
        {
            // Se ejecuta cuando el usuario hace click en un rol del treeViewRoles
            MostrarPermisosDelRol(e.Node);
        }

        private void MostrarPermisosDelRol(TreeNode nodoRol)
        {
            treeViewPermisosPorRol.Nodes.Clear();

            if (nodoRol?.Tag is not Rol rol)
                return;

            // Crear nodo del rol
            TreeNode nodoRolRaiz = new TreeNode($"{rol.Nombre} (ID: {rol.Id})") { Tag = rol };
            nodoRolRaiz.ForeColor = Color.Blue;
            treeViewPermisosPorRol.Nodes.Add(nodoRolRaiz);

            // Agregar permisos simples del rol
            var visitados = new HashSet<int>();

            foreach (var permiso in rol.ObtenerPermisos())
            {
                if (permiso is PermisoSimple permisoSimple)
                {
                    // Mostrar permiso simple
                    TreeNode nodoPermiso = new TreeNode($"{permisoSimple.Nombre} (ID: {permisoSimple.Id})") { Tag = permisoSimple };
                    nodoPermiso.ForeColor = Color.Black;
                    nodoRolRaiz.Nodes.Add(nodoPermiso);
                }
                else if (permiso is Rol rolAnidado)
                {
                    // Si hay roles anidados, mostrarlos con sus permisos
                    LlenarNodoRecursivoRol(nodoRolRaiz.Nodes, rolAnidado, visitados);
                }
            }

            treeViewPermisosPorRol.ExpandAll();
        }

        private void LlenarNodoRecursivoRol(TreeNodeCollection nodos, Rol rol, HashSet<int> visitados)
        {
            // Evitar ciclos infinitos
            if (visitados.Contains(rol.Id))
                return;

            visitados.Add(rol.Id);

            TreeNode nuevoNodo = new TreeNode($"{rol.Nombre} (ID: {rol.Id})") { Tag = rol };
            nuevoNodo.ForeColor = Color.Blue;
            nodos.Add(nuevoNodo);

            // Agregar solo los permisos simples del rol anidado
            foreach (var permiso in rol.ObtenerPermisos().OfType<PermisoSimple>())
            {
                TreeNode nodoPermiso = new TreeNode($"{permiso.Nombre} (ID: {permiso.Id})") { Tag = permiso };
                nodoPermiso.ForeColor = Color.Black;
                nuevoNodo.Nodes.Add(nodoPermiso);
            }

            // Agregar roles anidados recursivamente
            foreach (var rolAnidado in rol.ObtenerPermisos().OfType<Rol>())
            {
                LlenarNodoRecursivoRol(nuevoNodo.Nodes, rolAnidado, visitados);
            }
        }
    }
}
