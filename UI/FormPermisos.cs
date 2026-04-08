using CTRL_UI;
using BE;
using Services;

namespace UI
{
    public partial class FormPermisos : Form
    {
        CtrlPermisos ctrlPermisos = new CtrlPermisos();
        List<UsuarioBE> listaUsuarios = XmlManager<UsuarioBE>.LeerLista();
        List<Rol> listaRoles = XmlManager<Rol>.LeerLista();
        List<PermisoSimple> listaPermisos = XmlManager<PermisoSimple>.LeerLista();
        // Listas que se van a mostrar en los treeviews
        List<string> listaUsuariosStr = [];
        List<string> listaRolesStr = [];
        List<string> listaPermisosStr = [];
        public FormPermisos()
        {
            InitializeComponent();
            // Cargo las listas con los datos que estén en la DB
            // Mostrar los TreeViews
            CargarTreeViewUsuarios();
            CargarTreeViewRoles();
            CargarTreeViewPermisos();
            CargarTreeViewPermisosPorRol();
            CargarTreeViewRolesPorUsuario();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }

        private void LimpiarCampos(Control controlPadre)
        {   // Limpio los campos de los controles
            foreach (Control control in controlPadre.Controls)
            {
                if (control is TextBox textBox) textBox.Clear();
                if (control is CheckBox checkBox) checkBox.Checked = false;
                // Si el control contiene a otros controles, llamo a la función de forma recursiva
                if (control.HasChildren) LimpiarCampos(control);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Recorro a todos los controles y limpio los campos de los textboxs y des-chequeo los checkboxs
            LimpiarCampos(this);
        }

        // TreeViews
        private void LlenarNodoRecursivo(TreeNodeCollection nodos, PermisoComponent c)
        {
            // Creamos el nodo con el nombre del componente
            TreeNode nuevoNodo = new TreeNode(c.Nombre);
            nuevoNodo.Tag = c; // Guardamos el objeto real por si lo necesitas luego

            // Color azul para los roles y negro para los permisos
            nuevoNodo.ForeColor = (c is Rol) ? Color.Blue : Color.Black;

            nodos.Add(nuevoNodo);

            // Si es un Rol (Composite), llamamos recursivamente para sus hijos
            foreach (var hijo in c.ObtenerPermisos())
            {
                LlenarNodoRecursivo(nuevoNodo.Nodes, hijo);
            }
        }

        public void CargarUsuarios(TreeView tv, List<UsuarioBE> listaUsuarios)
        {
            tv.Nodes.Clear();
            foreach (var usuario in listaUsuarios)
            {
                TreeNode nodoUsuario = new TreeNode(usuario.Nombre);
                tv.Nodes.Add(nodoUsuario);

                // Cada usuario tiene una lista de PermisoComponent
                foreach (var permiso in usuario.Permisos)
                {
                    LlenarNodoRecursivo(nodoUsuario.Nodes, permiso);
                }
            }
        }

        public void CargarSoloPermisosSimples(TreeView tv, List<PermisoComponent> todos)
        {
            tv.Nodes.Clear();
            foreach (var p in todos.Where(x => x is PermisoSimple))
            {
                tv.Nodes.Add(new TreeNode(p.Nombre) { Tag = p });
            }
        }

        public void CargarSoloRoles(TreeView tv, List<PermisoComponent> todos)
        {
            tv.Nodes.Clear();
            foreach (var r in todos.Where(x => x is Rol))
            {
                LlenarNodoRecursivo(tv.Nodes, r);
            }
        }

        public void CargarDetalleDeUnRol(TreeView tv, Rol rolSeleccionado)
        {
            tv.Nodes.Clear();
            if (rolSeleccionado != null)
            {
                LlenarNodoRecursivo(tv.Nodes, rolSeleccionado);
            }
        }

        public void CargarPermisosDeUnUsuario(TreeView tv, UsuarioBE user)
        {
            tv.Nodes.Clear();
            foreach (var p in user.Permisos)
            {
                LlenarNodoRecursivo(tv.Nodes, p);
            }
        }

        // Funcionalidad
        private List<PermisoComponent> _maestra = new();
        private List<UsuarioBE> _usuarios = new();
        public void CargarTodo()
        {
            var tempMaestra = listaRoles.Cast<PermisoComponent>().ToList();
            var mapa = new Dictionary<int, PermisoComponent>();
            LlenarMapaRecursivo(tempMaestra, mapa);

            _maestra = tempMaestra;
            _usuarios = listaUsuarios.ToList();

            foreach (var user in _usuarios)
            {
                for (int i = 0; i < user.Permisos.Count; i++)
                {
                    if (mapa.TryGetValue(user.Permisos[i].Id, out var real))
                    {
                        user.Permisos[i] = real;
                    }
                }
            }
        }

        private void LlenarMapaRecursivo(List<PermisoComponent> lista, Dictionary<int, PermisoComponent> mapa)
        {
            foreach (var item in lista)
            {
                if (!mapa.ContainsKey(item.Id)) mapa.Add(item.Id, item);
                if (item is Rol rol) LlenarMapaRecursivo(rol.ObtenerPermisos(), mapa);
            }
        }

        private void CargarTreeViewUsuarios()
        {
            CargarUsuarios(treeViewUsuarios, listaUsuarios);
        }

        private void CargarTreeViewRoles()
        {
            CargarSoloRoles(treeViewRoles, listaRoles.Cast<PermisoComponent>().ToList());
        }

        private void CargarTreeViewPermisos()
        {
            CargarSoloPermisosSimples(treeViewPermisos, listaPermisos.Cast<PermisoComponent>().ToList());
        }

        private void CargarTreeViewPermisosPorRol()
        {
            treeViewPermisosPorRol.Nodes.Clear();

            foreach (var rol in listaRoles)
            {
                LlenarNodoRecursivo(treeViewPermisosPorRol.Nodes, rol);
            }

            treeViewPermisosPorRol.ExpandAll();
        }

        private void CargarTreeViewRolesPorUsuario()
        {
            treeViewRolesPermisosUsuario.Nodes.Clear();

            foreach (var usuario in listaUsuarios)
            {
                var nodoUsuario = new TreeNode(usuario.Nombre);
                treeViewRolesPermisosUsuario.Nodes.Add(nodoUsuario);

                foreach (var permiso in usuario.Permisos)
                {
                    LlenarNodoRecursivo(nodoUsuario.Nodes, permiso);
                }
            }

            treeViewRolesPermisosUsuario.ExpandAll();
        }

        //// TREEVIEW
        //private void CargarTreeViewSimple(TreeView treeView, List<string> listaDatos)
        //{
        //    // Limpio el TreeView
        //    treeView.Nodes.Clear();
        //    foreach (var dato in listaDatos)
        //    {
        //        // Voy cargando los datos de la lista
        //        treeView.Nodes.Add(new TreeNode(dato));
        //    }
        //}

        //private void CargarTreeViewUsuarios()
        //{
        //    // Convierto la lista de Usuarios a una lista con los nombres de los usuarios unicamente
        //    listaUsuariosStr = listaUsuarios.Select(x => x.Nombre).ToList();
        //    // Cargo el TreeView de usuarios
        //    CargarTreeViewSimple(treeViewUsuarios, listaUsuariosStr);
        //}
        //private void CargarTreeViewRoles()
        //{
        //    // Convierto la lista de Roles a una lista con los nombres de los roles unicamente
        //    listaRolesStr = listaRoles.Select(x => x.Nombre).ToList();
        //    // Cargo el TreeView de roles
        //    CargarTreeViewSimple(treeViewRoles, listaRolesStr);
        //}
        //private void CargarTreeViewPermisos()
        //{
        //    // Convierto la lista de Permisos a una lista con los nombres de los permisos unicamente
        //    listaPermisosStr = listaPermisos.Select(x => x.Nombre).ToList();
        //    // Cargo el TreeView de permisos
        //    CargarTreeViewSimple(treeViewPermisos, listaPermisosStr);
        //}

        //private void CargarTreeViewPermisosPorRol()
        //{
        //    treeViewPermisosPorRol.Nodes.Clear();

        //    foreach (PermisoComponent rol in listaRoles)
        //    {
        //        TreeNode nodoRol = new TreeNode(rol.Nombre);
        //        treeViewPermisosPorRol.Nodes.Add(nodoRol);
        //        // Obtengo todos los permisos del rol para agregarlos al nodo
        //        foreach (var permiso in rol.ObtenerPermisos())
        //        {
        //            nodoRol.Nodes.Add(permiso.Nombre);
        //        }
        //    }
        //    // Muestro toda la estructura del TreeView
        //    treeViewPermisosPorRol.ExpandAll();
        //}

        //private void CargarTreeViewRolesPorUsuario()
        //{
        //    treeViewRolesPermisosUsuario.Nodes.Clear();
        //    // Itero a cada usuario de la lista
        //    foreach (var usuario in listaUsuarios)
        //    {
        //        TreeNode nodoUsuario = new TreeNode(usuario.Nombre);
        //        treeViewRolesPermisosUsuario.Nodes.Add(nodoUsuario);
        //        // Itero a cada Rol del usuario
        //        foreach (PermisoComponent rol in usuario.Roles)
        //        {
        //            TreeNode nodoRol = new TreeNode(rol.Nombre);
        //            nodoUsuario.Nodes.Add(nodoRol);
        //            // Obtengo todos los permisos del rol del usuario
        //            foreach (var permiso in rol.ObtenerPermisos())
        //            {
        //                nodoRol.Nodes.Add(permiso.Nombre);
        //            }
        //        }
        //    }
        //    // Muestro toda la estructura del TreeView
        //    treeViewRolesPermisosUsuario.ExpandAll();
        //}


    }
}
