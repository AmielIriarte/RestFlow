using BE;
using CTRL_UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class UserControlPermisos : RestFlowUserControl
    {
        private readonly CtrlPermisos _ctrlPermisos;

        private UsuarioBE _usuarioSelec;
        private PermisoComposite _rolSelec;
        private PermisoComposite _permisoSelec;
        private PermisoComposite _rolComboboxSelec;
        private string _claveEncriptadaSelec = string.Empty;
        private string _claveDesencriptadaSelec = string.Empty;

        public UserControlPermisos()
        {
            InitializeComponent();

            _ctrlPermisos = new CtrlPermisos();
            CargarRolesDisponiblesParaComposicion();
            CargarDatos();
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

        private void CargarTreeViewUsuarios()
        {
            treeViewUsuarios.Nodes.Clear();
            List<UsuarioBE> usuarios = _ctrlPermisos.ObtenerTodosUsuarios();

            foreach (UsuarioBE usuario in usuarios.OrderBy(u => u.Nombre))
            {
                string estado = usuario.Activo ? string.Empty : " - Inactivo";
                TreeNode nodo = treeViewUsuarios.Nodes.Add($"{usuario.Nombre} (ID:{usuario.Id}){estado}");
                nodo.Tag = usuario;
            }
        }

        private void CargarTreeViewRoles()
        {
            treeViewRoles.Nodes.Clear();
            List<PermisoComposite> roles = _ctrlPermisos.ObtenerRoles();

            foreach (PermisoComposite rol in roles.OrderBy(r => r.Nombre))
            {
                TreeNode nodo = treeViewRoles.Nodes.Add($"{rol.Nombre} (ID:{rol.Id})");
                nodo.Tag = rol;
            }
        }

        private void CargarTreeViewPermisos()
        {
            treeViewPermisos.Nodes.Clear();

            foreach (PermisoComposite permiso in _ctrlPermisos.ObtenerPermisos())
            {
                TreeNode nodoPermiso = treeViewPermisos.Nodes.Add($"{permiso.Nombre} (ID:{permiso.Id})");
                nodoPermiso.Tag = permiso;
            }

            treeViewPermisos.ExpandAll();
        }

        private void CargarPermisosPorRol()
        {
            treeViewPermisosPorRol.Nodes.Clear();
            if (_rolSelec != null)
            {
                foreach (PermisoComposite permiso in _ctrlPermisos.ObtenerPermisosPorRol(_rolSelec.Id))
                {
                    AgregarNodoPermiso(treeViewPermisosPorRol.Nodes, permiso);
                }

                treeViewPermisosPorRol.ExpandAll();
            }
        }

        private void CargarRolesPermisosDelUsuario()
        {
            treeViewRolesPermisosUsuario.Nodes.Clear();
            if (_usuarioSelec != null)
            {
                foreach (PermisoComposite permiso in _ctrlPermisos.ObtenerRolesPermisosDelUsuario(_usuarioSelec))
                {
                    AgregarNodoPermiso(treeViewRolesPermisosUsuario.Nodes, permiso);
                }
            }
        }

        private void AgregarNodoPermiso(TreeNodeCollection nodos, PermisoComposite permiso)
        {
            string prefijo = typeof(RolBE).IsAssignableFrom(permiso.GetType()) ? "Rol: " : string.Empty;
            TreeNode nodo = nodos.Add($"{prefijo}{permiso.Nombre} (ID:{permiso.Id})");
            nodo.Tag = permiso;

            foreach (PermisoComposite hijo in permiso.ObtenerComponentes())
            {
                AgregarNodoPermiso(nodo.Nodes, hijo);
            }
        }

        private void MostrarDetallesUsuario()
        {
            if (_usuarioSelec != null)
            {
                textBoxNombreUsuario.Text = _usuarioSelec.Nombre;
                textBoxTelefono.Text = _usuarioSelec.Telefono;

                _claveEncriptadaSelec = _usuarioSelec.Clave ?? string.Empty;
                _claveDesencriptadaSelec = string.Empty;

                checkBoxEnriptarDesencriptar.Enabled = true;
                ActualizarVisibilidadClave();
                CargarRolesPermisosDelUsuario();
            }
        }

        // BOTONES
        private void btnAgregarRol_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxNombreRol.Text))
                {
                    MsgError("Validacion", "El nombre del rol no puede estar vacio.");
                    return;
                }

                _ctrlPermisos.CrearRol(textBoxNombreRol.Text);
                MsgInfo("Exito", "Rol creado correctamente.");
                CargarDatos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al crear rol: {ex.Message}");
            }
        }

        private void btnModificarRol_Click(object sender, EventArgs e)
        {
            try
            {
                if (_rolSelec == null || string.IsNullOrWhiteSpace(textBoxNombreRol.Text))
                {
                    MsgAlerta("Aviso", "Selecciona un rol y completa los datos.");
                    return;
                }

                _ctrlPermisos.ActualizarRol(_rolSelec, textBoxNombreRol.Text);
                MsgInfo("Exito", "Rol modificado correctamente.");
                CargarDatos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al modificar rol: {ex.Message}");
            }
        }

        private void btnEliminarRol_Click(object sender, EventArgs e)
        {
            try
            {
                if (_rolSelec == null)
                {
                    MsgAlerta("Aviso", "Selecciona un rol para eliminar.");
                    return;
                }

                if (MessageBox.Show($"Eliminas el rol '{_rolSelec.Nombre}'?", "Confirmar", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _ctrlPermisos.EliminarRol(_rolSelec);
                    MsgInfo("Exito", "Rol eliminado correctamente.");
                    CargarDatos();
                }
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al eliminar rol: {ex.Message}");
            }
        }

        private void btnAgregarRolAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSelec == null || _rolSelec == null)
                {
                    MsgAlerta("Aviso", "Selecciona un usuario y un rol.");
                    return;
                }

                _ctrlPermisos.AsignarRolAUsuario(_usuarioSelec, _rolSelec);
                MsgInfo("Exito", "Rol asignado correctamente.");
                CargarDatos();
                //CargarRolesPermisosDelUsuario();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al asignar rol: {ex.Message}");
            }
        }

        private void btnQuitarRolAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSelec == null || _rolSelec == null)
                {
                    MsgAlerta("Aviso", "Selecciona un usuario y un rol.");
                    return;
                }

                _ctrlPermisos.EliminarRolDeUsuario(_usuarioSelec, _rolSelec);
                MsgInfo("Exito", "Rol quitado correctamente.");
                CargarDatos();
                CargarRolesPermisosDelUsuario();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al quitar rol: {ex.Message}");
            }
        }

        private void btnAgregarPermisoAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSelec == null || _permisoSelec == null)
                {
                    MsgAlerta("Aviso", "Selecciona un usuario y un permiso simple.");
                    return;
                }

                _ctrlPermisos.AsignarPermisoAUsuario(_usuarioSelec, _permisoSelec);
                MsgInfo("Exito", "Permiso asignado correctamente.");
                CargarDatos();
                CargarRolesPermisosDelUsuario();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al asignar permiso: {ex.Message}");
            }
        }

        private void btnQuitarPermisoAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSelec == null || _permisoSelec == null)
                {
                    MsgAlerta("Aviso", "Selecciona un usuario y un permiso simple.");
                    return;
                }

                _ctrlPermisos.EliminarPermisoDeUsuario(_usuarioSelec, _permisoSelec);
                MsgInfo("Exito", "Permiso quitado correctamente.");
                CargarDatos();
                CargarRolesPermisosDelUsuario();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al quitar permiso: {ex.Message}");
            }
        }

        private void btnAsociarPermisoARol_Click(object sender, EventArgs e)
        {
            try
            {
                if (_rolSelec == null)
                {
                    MsgAlerta("Aviso", "Selecciona un rol o permiso simple.");
                    return;
                }

                // Si se seleccionó un rol disponible para composición, se asocia ese rol al rol seleccionado.
                if (_rolComboboxSelec != null)
                {
                    _ctrlPermisos.AgregarRolARol(_rolSelec, _rolComboboxSelec);
                    MsgInfo("Exito", "Rol asociado correctamente.");
                } // Si se seleccionó un permiso simple, se asocia ese permiso al rol seleccionado.
                else if (_permisoSelec != null)
                {
                    _ctrlPermisos.AgregarPermisoARol(_rolSelec, _permisoSelec);
                    MsgInfo("Exito", "Permiso asociado correctamente.");
                }
                else
                {
                    MsgAlerta("Aviso", "Selecciona un permiso simple o un rol anidado.");
                    return;
                }

                CargarDatos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al asociar componente: {ex.Message}");
            }
        }

        private void btnQuitarPermisoARol_Click(object sender, EventArgs e)
        {
            try
            {
                if (_rolSelec == null)
                {
                    MsgAlerta("Aviso", "Selecciona un rol o permiso simple.");
                    return;
                }

                // Si se seleccionó un rol disponible para composición, se desasocia ese rol del rol seleccionado.
                if (_rolComboboxSelec != null)
                {
                    _ctrlPermisos.EliminarRolDeRol(_rolSelec, _rolComboboxSelec);
                    MsgInfo("Exito", "Rol quitado correctamente.");
                } // Si se seleccionó un permiso simple, se asocia ese permiso al rol seleccionado.
                else if (_permisoSelec != null)
                {
                    _ctrlPermisos.EliminarPermisoDeRol(_rolSelec, _permisoSelec);
                    MsgInfo("Exito", "Permiso quitado correctamente.");
                }
                else
                {
                    MsgAlerta("Aviso", "Selecciona un permiso simple o un rol anidado.");
                    return;
                }

                CargarDatos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al quitar componente: {ex.Message}");
            }
        }

        private void ActualizarVisibilidadClave()
        {
            if (_usuarioSelec == null)
            {
                textBoxClaveUsuario.Clear();
                return;
            }

            if (checkBoxEnriptarDesencriptar.Checked)
            {
                if (string.IsNullOrEmpty(_claveDesencriptadaSelec))
                {
                    _claveDesencriptadaSelec = _ctrlPermisos.ObtenerClaveDesencriptada(_usuarioSelec) ?? string.Empty;
                }

                textBoxClaveUsuario.Text = _claveDesencriptadaSelec;
            }
            else
            {
                textBoxClaveUsuario.Text = _claveEncriptadaSelec;
            }
        }

        private void LimpiarCampos()
        {
            _usuarioSelec = null;
            _rolSelec = null;
            _rolComboboxSelec = null;
            _claveEncriptadaSelec = string.Empty;
            _claveDesencriptadaSelec = string.Empty;

            textBoxNombreUsuario.Clear();
            textBoxClaveUsuario.Clear();
            textBoxTelefono.Clear();
            textBoxNombreRol.Clear();
            textBoxNombrePermiso.Clear();

            checkBoxEnriptarDesencriptar.Checked = false;
            checkBoxEnriptarDesencriptar.Enabled = false;
            ActualizarVisibilidadClave();

            LimpiarSeleccionPermisoSimple();

            treeViewPermisosPorRol.Nodes.Clear();
            treeViewRolesPermisosUsuario.Nodes.Clear();
            CargarRolesDisponiblesParaComposicion();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void checkBoxEnriptarDesencriptar_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
               ActualizarVisibilidadClave();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al mostrar contraseña: {ex.Message}");
                checkBoxEnriptarDesencriptar.Checked = false;
                ActualizarVisibilidadClave();
            }
        }

        // TREEVIEWS
        
        private void treeViewUsuarios_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            _usuarioSelec = e.Node.Tag as UsuarioBE;
            MostrarDetallesUsuario();
        }

        private void TreeViewPermisosEventoClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            PermisoComposite componente = e.Node.Tag as PermisoSimpleBE;

            if (componente == null)
            {
                LimpiarSeleccionPermisoSimple();
            } else
            {
                _permisoSelec = componente;
                textBoxNombrePermiso.Text = componente.Nombre;
            }
        }

        private void treeViewPermisos_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeViewPermisosEventoClick(sender, e);
        }

        private void treeViewRoles_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            _rolSelec = e.Node.Tag as RolBE;

            textBoxNombreRol.Text = _rolSelec.Nombre;
            CargarPermisosPorRol();
            CargarRolesDisponiblesParaComposicion();
        }

        private void treeViewPermisosPorRol_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeViewPermisosEventoClick(sender, e);
        }

        private void comboBoxRolComponente_SelectedIndexChanged(object sender, EventArgs e)
        {
            _rolComboboxSelec =  comboBoxRolComponente.SelectedItem as RolBE;
        }

        private void CargarRolesDisponiblesParaComposicion()
        {
            if (comboBoxRolComponente != null)
            {
                try
                {
                    // Cargo el combobox
                    comboBoxRolComponente.DataSource = null;
                    comboBoxRolComponente.DisplayMember = nameof(PermisoComposite.Nombre);
                    comboBoxRolComponente.ValueMember = nameof(PermisoComposite.Id);
                    comboBoxRolComponente.DataSource = _ctrlPermisos.ObtenerRolesParaComposicion(_rolSelec);
                    comboBoxRolComponente.SelectedIndex = 0;
                    _rolComboboxSelec = null;
                }
                catch (Exception ex)
                {
                    MsgError("Error", $"Error al cargar roles para composición: {ex.Message}");
                }
            }
        }

        private void LimpiarSeleccionPermisoSimple()
        {
            _permisoSelec = null;
            textBoxNombrePermiso.Clear();
        }
    }
}
