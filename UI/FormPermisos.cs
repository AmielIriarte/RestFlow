using CTRL_UI;
using Entity;
using Services;

namespace UI
{
    public partial class FormPermisos : Form
    {
        CtrlPermisos ctrlPermisos = new CtrlPermisos();
        List<BEUsuario> listaUsuarios = [];
        List<Rol> listaRoles = [];
        List<PermisoSimple> listaPermisos = [];
        // Listas que se van a mostrar en los treeviews
        List<string> listaUsuariosStr = [];
        List<string> listaRolesStr = [];
        List<string> listaPermisosStr = [];
        public FormPermisos()
        {
            // Realizo el login principal
            Utils.Login();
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
            Application.Exit();
        }

        private void LimpiarCampos(Control controlPadre)
        {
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

        // TREEVIEW
        private void CargarTreeViewSimple(TreeView treeView, List<string> listaDatos)
        {
            // Limpio el TreeView
            treeView.Nodes.Clear();
            foreach (var dato in listaDatos)
            {
                // Voy cargando los datos de la lista
                treeView.Nodes.Add(new TreeNode(dato));
            }
        }

        private void CargarTreeViewUsuarios()
        {
            // Convierto la lista de Usuarios a una lista con los nombres de los usuarios unicamente
            listaUsuariosStr = listaUsuarios.Select(x => x.Nombre).ToList();
            // Cargo el TreeView de usuarios
            CargarTreeViewSimple(treeViewUsuarios, listaUsuariosStr);
        }
        private void CargarTreeViewRoles()
        {
            // Convierto la lista de Roles a una lista con los nombres de los roles unicamente
            listaRolesStr = listaRoles.Select(x => x.Nombre).ToList();
            // Cargo el TreeView de roles
            CargarTreeViewSimple(treeViewRoles, listaRolesStr);
        }
        private void CargarTreeViewPermisos()
        {
            // Convierto la lista de Permisos a una lista con los nombres de los permisos unicamente
            listaPermisosStr = listaPermisos.Select(x => x.Nombre).ToList();
            // Cargo el TreeView de permisos
            CargarTreeViewSimple(treeViewPermisos, listaPermisosStr);
        }

        private void CargarTreeViewPermisosPorRol()
        {
            treeViewPermisosPorRol.Nodes.Clear();

            foreach (PermisoComponent rol in listaRoles)
            {
                TreeNode nodoRol = new TreeNode(rol.Nombre);
                treeViewPermisosPorRol.Nodes.Add(nodoRol);
                // Obtengo todos los permisos del rol para agregarlos al nodo
                foreach (var permiso in rol.ObtenerPermisos())
                {
                    nodoRol.Nodes.Add(permiso.Nombre);
                }
            }
            // Muestro toda la estructura del TreeView
            treeViewPermisosPorRol.ExpandAll();
        }

        private void CargarTreeViewRolesPorUsuario()
        {
            treeViewRolesPermisosUsuario.Nodes.Clear();
            // Itero a cada usuario de la lista
            foreach (var usuario in listaUsuarios)
            {
                TreeNode nodoUsuario = new TreeNode(usuario.Nombre);
                treeViewRolesPermisosUsuario.Nodes.Add(nodoUsuario);
                // Itero a cada Rol del usuario
                foreach (PermisoComponent rol in usuario.Roles)
                {
                    TreeNode nodoRol = new TreeNode(rol.Nombre);
                    nodoUsuario.Nodes.Add(nodoRol);
                    // Obtengo todos los permisos del rol del usuario
                    foreach (var permiso in rol.ObtenerPermisos())
                    {
                        nodoRol.Nodes.Add(permiso.Nombre);
                    }
                }
            }
            // Muestro toda la estructura del TreeView
            treeViewRolesPermisosUsuario.ExpandAll();
        }


    }
}
