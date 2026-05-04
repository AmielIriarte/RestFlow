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
                // Obtengo los datos actualizados de usuarios, roles y permisos desde el controlador
                _listaUsuarios = _ctrlPermisos.ObtenerTodosUsuarios();
                _listaRoles = _ctrlPermisos.ObtenerTodosRoles();
                _listaPermisos = _ctrlPermisos.ObtenerTodosPermisos();
                // Inicializo los treeviews de detalles vacíos
                treeViewPermisosPorRol.Nodes.Clear();
                treeViewRolesPermisosUsuario.Nodes.Clear();
                // Cargo los treeviews principales
                CargarTreeViewUsuarios();
                CargarTreeViewPermisos();
                CargarTreeViewRoles();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al cargar datos: {ex.Message}");
            }
        }

        private void AsociarEventos() // TODO : Asociarlo directamente en el designer
        {
            btnAgregarRol.Click += BtnAgregarRol_Click;
            btnModificarRol.Click += BtnModificarRol_Click;
            btnEliminarRol.Click += BtnEliminarRol_Click;
            btnAgregarPermiso.Click += BtnAgregarPermiso_Click;
            btnEliminarPermiso.Click += BtnEliminarPermiso_Click;
            treeViewUsuarios.AfterSelect += TreeViewUsuarios_AfterSelect;
            treeViewRoles.AfterSelect += TreeViewRoles_AfterSelect;

            // Event handlers para asociar/desasociar permisos a roles
            btnAsociarPermisoARol.Click += btnAsociarPermisoARol_Click;
            btnQuitarPermisoARol.Click += btnQuitarPermisoARol_Click;

            // Event handlers para asociar/desasociar roles a usuarios
            btnAsociarRolAUsuario.Click += btnAsociarRolAUsuario_Click;
            btnDesasociarRolAUsuario.Click += btnDesasociarRolAUsuario_Click;

            // Event handlers para asociar/desasociar permisos directos a usuarios
            btnAgregarPermisoAUsuario.Click += btnAgregarPermisoAUsuario_Click;
            btnQuitarPermisoAUsuario.Click += btnQuitarPermisoAUsuario_Click;

            // Rellenar combobox de roles
            LlenarComboBoxRoles();

            // Eventos para seleccionar en treeviews y actualizar campos
            treeViewRoles.AfterSelect += (sender, e) =>
            {
                if (e.Node?.Tag is Rol rol)
                    ActualizarCamposAlSeleccionarNodo(e.Node, textBoxIdRol, textBoxNombreRol);
            };

            treeViewPermisos.AfterSelect += (sender, e) =>
            {
                if (e.Node?.Tag is PermisoSimple permiso)
                    ActualizarCamposAlSeleccionarNodo(e.Node, textBoxIdPermiso, textBoxNombrePermiso);
            };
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

        private void TreeViewUsuarios_AfterSelect(object sender, TreeViewEventArgs e)
        {
            // Se ejecuta cuando el usuario hace click en un usuario del treeViewUsuarios
            MostrarRolesPermisosDelUsuario(e.Node!);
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
            MostrarPermisosDelRol(e.Node!);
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

        // ==================== ASOCIAR PERMISO A ROL ====================
        private void btnAsociarPermisoARol_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener rol seleccionado en treeViewRoles
                if (treeViewRoles.SelectedNode?.Tag is not Rol rol)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un rol del árbol.");
                    return;
                }

                // Obtener permiso seleccionado en treeViewPermisos
                if (treeViewPermisos.SelectedNode?.Tag is not PermisoSimple permiso)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un permiso del árbol.");
                    return;
                }

                // Verificar si el rol ya contiene el permiso
                if (_ctrlPermisos.RolContienePermiso(rol.Id, permiso.Id))
                {
                    Utils.MsgError("Validación", "El rol ya contiene este permiso.");
                    return;
                }

                _ctrlPermisos.AgregarPermisoARol(rol.Id, permiso);
                Utils.MsgInfo("Éxito", "Permiso asociado al rol correctamente.");
                CargarDatos();

                // Re-seleccionar el rol en treeViewRoles
                var nodoRol = EncontrarNodoEnTreeView(treeViewRoles, rol.Id);
                if (nodoRol != null)
                {
                    treeViewRoles.SelectedNode = nodoRol;
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al asociar permiso al rol: {ex.Message}");
            }
        }

        // ==================== QUITAR PERMISO DE ROL ====================
        private void btnQuitarPermisoARol_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener rol seleccionado en treeViewRoles
                if (treeViewRoles.SelectedNode?.Tag is not Rol rol)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un rol del árbol.");
                    return;
                }

                // Obtener permiso seleccionado en treeViewPermisosPorRol
                if (treeViewPermisosPorRol.SelectedNode?.Tag is not PermisoSimple permiso)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un permiso del árbol de permisos por rol.");
                    return;
                }

                var confirmResult = MessageBox.Show("¿Está seguro de que desea quitar este permiso del rol?", "Confirmar", MessageBoxButtons.YesNo);
                if (confirmResult != DialogResult.Yes) return;

                _ctrlPermisos.EliminarPermisoDeRol(rol.Id, permiso);
                Utils.MsgInfo("Éxito", "Permiso removido del rol correctamente.");
                CargarDatos();

                // Re-seleccionar el rol en treeViewRoles
                var nodoRol = EncontrarNodoEnTreeView(treeViewRoles, rol.Id);
                if (nodoRol != null)
                {
                    treeViewRoles.SelectedNode = nodoRol;
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al quitar permiso del rol: {ex.Message}");
            }
        }

        // ==================== ASOCIAR ROL A USUARIO ====================
        private void btnAsociarRolAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener usuario seleccionado en treeViewUsuarios
                if (treeViewUsuarios.SelectedNode?.Tag is not UsuarioBE usuario)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un usuario del árbol.");
                    return;
                }

                // Obtener rol del combobox
                if (comboBoxRoles.SelectedItem is not Rol rol)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un rol del combo.");
                    return;
                }

                // Verificar si el usuario ya tiene el rol
                if (_ctrlPermisos.UsuarioTieneRol(usuario.Id, rol.Id))
                {
                    Utils.MsgError("Validación", "El usuario ya tiene este rol asignado.");
                    return;
                }

                _ctrlPermisos.AsignarRolAUsuario(usuario.Id, rol);
                Utils.MsgInfo("Éxito", "Rol asignado al usuario correctamente.");
                CargarDatos();

                // Re-seleccionar el usuario en treeViewUsuarios
                var nodoUsuario = EncontrarNodoEnTreeView(treeViewUsuarios, usuario.Id);
                if (nodoUsuario != null)
                {
                    treeViewUsuarios.SelectedNode = nodoUsuario;
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al asignar rol al usuario: {ex.Message}");
            }
        }

        // ==================== DESASOCIAR ROL DE USUARIO ====================
        private void btnDesasociarRolAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener usuario seleccionado en treeViewUsuarios
                if (treeViewUsuarios.SelectedNode?.Tag is not UsuarioBE usuario)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un usuario del árbol.");
                    return;
                }

                // Obtener rol seleccionado en treeViewRolesPermisosUsuario
                if (treeViewRolesPermisosUsuario.SelectedNode?.Tag is not Rol rol)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un rol del árbol de roles del usuario.");
                    return;
                }

                var confirmResult = MessageBox.Show("¿Está seguro de que desea quitar este rol del usuario?", "Confirmar", MessageBoxButtons.YesNo);
                if (confirmResult != DialogResult.Yes) return;

                _ctrlPermisos.EliminarRolDeUsuario(usuario.Id, rol);
                Utils.MsgInfo("Éxito", "Rol removido del usuario correctamente.");
                CargarDatos();

                // Re-seleccionar el usuario en treeViewUsuarios
                var nodoUsuario = EncontrarNodoEnTreeView(treeViewUsuarios, usuario.Id);
                if (nodoUsuario != null)
                {
                    treeViewUsuarios.SelectedNode = nodoUsuario;
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al quitar rol del usuario: {ex.Message}");
            }
        }

        // ==================== ASOCIAR PERMISO DIRECTO A USUARIO ====================
        private void btnAgregarPermisoAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener usuario seleccionado en treeViewUsuarios
                if (treeViewUsuarios.SelectedNode?.Tag is not UsuarioBE usuario)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un usuario del árbol.");
                    return;
                }

                // Obtener permiso seleccionado en treeViewPermisos
                if (treeViewPermisos.SelectedNode?.Tag is not PermisoSimple permiso)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un permiso del árbol.");
                    return;
                }

                // Verificar si el usuario ya tiene el permiso
                if (_ctrlPermisos.UsuarioTienePermisoDirecto(usuario.Id, permiso.Id))
                {
                    Utils.MsgError("Validación", "El usuario ya tiene este permiso asignado directamente.");
                    return;
                }

                _ctrlPermisos.AsignarPermisoAUsuario(usuario.Id, permiso);
                Utils.MsgInfo("Éxito", "Permiso asignado al usuario correctamente.");
                CargarDatos();

                // Re-seleccionar el usuario en treeViewUsuarios
                var nodoUsuario = EncontrarNodoEnTreeView(treeViewUsuarios, usuario.Id);
                if (nodoUsuario != null)
                {
                    treeViewUsuarios.SelectedNode = nodoUsuario;
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al asignar permiso al usuario: {ex.Message}");
            }
        }

        // ==================== QUITAR PERMISO DIRECTO DE USUARIO ====================
        private void btnQuitarPermisoAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener usuario seleccionado en treeViewUsuarios
                if (treeViewUsuarios.SelectedNode?.Tag is not UsuarioBE usuario)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un usuario del árbol.");
                    return;
                }

                // Obtener permiso seleccionado en treeViewRolesPermisosUsuario
                if (treeViewRolesPermisosUsuario.SelectedNode?.Tag is not PermisoSimple permiso)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un permiso del árbol de permisos del usuario.");
                    return;
                }

                var confirmResult = MessageBox.Show("¿Está seguro de que desea quitar este permiso del usuario?", "Confirmar", MessageBoxButtons.YesNo);
                if (confirmResult != DialogResult.Yes) return;

                _ctrlPermisos.EliminarPermisoDeUsuario(usuario.Id, permiso);
                Utils.MsgInfo("Éxito", "Permiso removido del usuario correctamente.");
                CargarDatos();

                // Re-seleccionar el usuario en treeViewUsuarios
                var nodoUsuario = EncontrarNodoEnTreeView(treeViewUsuarios, usuario.Id);
                if (nodoUsuario != null)
                {
                    treeViewUsuarios.SelectedNode = nodoUsuario;
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al quitar permiso del usuario: {ex.Message}");
            }
        }

        // ==================== MÉTODO AUXILIAR: ENCONTRAR NODO ====================
        private TreeNode EncontrarNodoEnTreeView(TreeView treeView, int id)
        {
            foreach (TreeNode nodo in treeView.Nodes)
            {
                if (nodo.Tag is IIdentificable item && item.Id == id)
                    return nodo;

                // Buscar recursivamente en subnodos
                var nodoEncontrado = BuscarNodoRecursivo(nodo, id);
                if (nodoEncontrado != null)
                    return nodoEncontrado;
            }
            return null;
        }

        private TreeNode BuscarNodoRecursivo(TreeNode nodo, int id)
        {
            foreach (TreeNode subnodo in nodo.Nodes)
            {
                if (subnodo.Tag is IIdentificable item && item.Id == id)
                    return subnodo;

                var nodoEncontrado = BuscarNodoRecursivo(subnodo, id);
                if (nodoEncontrado != null)
                    return nodoEncontrado;
            }
            return null;
        }

        // ==================== RELLENAR COMBOBOX DE ROLES ====================
        private void LlenarComboBoxRoles()
        {
            comboBoxRoles.Items.Clear();
            comboBoxRoles.DisplayMember = "Nombre";
            comboBoxRoles.ValueMember = "Id";

            foreach (var rol in _listaRoles)
            {
                comboBoxRoles.Items.Add(rol);
            }
        }

        // ==================== ACTUALIZAR CAMPOS AL SELECCIONAR NODO ====================
        private void ActualizarCamposAlSeleccionarNodo(TreeNode nodo, TextBox textBoxId, TextBox textBoxNombre)
        {
            if (nodo?.Tag is PermisoSimple permisoSimple)
            {
                textBoxId.Text = permisoSimple.Id.ToString();
                textBoxNombre.Text = permisoSimple.Nombre;
            }
            else if (nodo?.Tag is Rol rol)
            {
                textBoxId.Text = rol.Id.ToString();
                textBoxNombre.Text = rol.Nombre;
            }
        }
    }
}
