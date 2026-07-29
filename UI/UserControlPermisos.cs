using System;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlPermisos : RestFlowUserControl
    {
        // Texto mostrado en la clave oculta
        private const string ClaveOculta = "********";

        private readonly CtrlPermisos _ctrlPermisos;

        private UsuarioBE _usuarioSeleccionado;
        private PermisoNodoDTO _rolSeleccionado;
        private PermisoNodoDTO _permisoSeleccionado;
        private PermisoNodoDTO _rolComboboxSeleccionado;
        private bool _actualizandoCampoClave;
        private bool _mostrandoClaveGuardada;

        public UserControlPermisos()
        {
            InitializeComponent();

            _ctrlPermisos = new CtrlPermisos();
            ConfigurarCampoClave();
            ConfigurarVistaSoloGestionPermisos();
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
            var usuarios = _ctrlPermisos.ObtenerTodosUsuarios();

            foreach (var usuario in usuarios.OrderBy(u => u.Nombre))
            {
                var estado = usuario.Activo ? string.Empty : " - Inactivo";
                var nodo = treeViewUsuarios.Nodes.Add($"{usuario.Nombre} (ID:{usuario.Id}){estado}");
                nodo.Tag = usuario;
            }
        }

        private void CargarTreeViewRoles()
        {
            treeViewRoles.Nodes.Clear();
            var roles = _ctrlPermisos.ObtenerRoles();

            foreach (var rol in roles.OrderBy(r => r.Nombre))
            {
                var nodo = treeViewRoles.Nodes.Add($"{rol.Nombre} (ID:{rol.Id})");
                nodo.Tag = rol;
            }
        }

        private void CargarTreeViewPermisos()
        {
            treeViewPermisos.Nodes.Clear();
            var permisos = _ctrlPermisos.ObtenerPermisos();

            foreach (var permiso in permisos)
            {
                var nodoPermiso = treeViewPermisos.Nodes.Add($"{permiso.Nombre} (ID:{permiso.Id})");
                nodoPermiso.Tag = permiso;
            }

            treeViewPermisos.ExpandAll();
        }

        private void CargarPermisosPorRol()
        {
            treeViewPermisosPorRol.Nodes.Clear();
            if (_rolSeleccionado == null)
                return;

            foreach (var permiso in _ctrlPermisos.ObtenerPermisosPorRol(_rolSeleccionado.Id))
                AgregarNodoPermiso(treeViewPermisosPorRol.Nodes, permiso);

            treeViewPermisosPorRol.ExpandAll();
        }

        private void CargarRolesPermisosDelUsuario()
        {
            treeViewRolesPermisosUsuario.Nodes.Clear();
            if (_usuarioSeleccionado == null)
                return;

            foreach (var permiso in _ctrlPermisos.ObtenerRolesPermisosDelUsuario(_usuarioSeleccionado.Id))
                AgregarNodoPermiso(treeViewRolesPermisosUsuario.Nodes, permiso);
        }

        private void AgregarNodoPermiso(TreeNodeCollection nodos, PermisoNodoDTO permiso)
        {
            var prefijo = permiso.EsRol ? "Rol: " : string.Empty;
            var nodo = nodos.Add($"{prefijo}{permiso.Nombre} (ID:{permiso.Id})");
            nodo.Tag = permiso;

            foreach (var hijo in permiso.Hijos)
                AgregarNodoPermiso(nodo.Nodes, hijo);
        }

        private void MostrarDetallesUsuario()
        {
            if (_usuarioSeleccionado == null)
                return;

            textBoxIdUsuario.Text = _usuarioSeleccionado.Id.ToString();
            textBoxNombreUsuario.Text = _usuarioSeleccionado.Nombre;
            textBoxTelefono.Text = _usuarioSeleccionado.Telefono;
            checkBoxEnriptarDesencriptar.Enabled = true;
            MostrarMarcadorClave();
            CargarRolesPermisosDelUsuario();
        }

        private void MostrarDetallesRol()
        {
            if (_rolSeleccionado == null)
                return;

            textBoxIdRol.Text = _rolSeleccionado.Id.ToString();
            textBoxNombreRol.Text = _rolSeleccionado.Nombre;
            CargarPermisosPorRol();
            CargarRolesDisponiblesParaComposicion();
        }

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
                LimpiarCampos();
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
                if (_rolSeleccionado == null || string.IsNullOrWhiteSpace(textBoxNombreRol.Text))
                {
                    MsgAlerta("Aviso", "Selecciona un rol y completa los datos.");
                    return;
                }

                _ctrlPermisos.ActualizarRol(_rolSeleccionado.Id, textBoxNombreRol.Text);
                MsgInfo("Exito", "Rol modificado correctamente.");
                CargarDatos();
                LimpiarCampos();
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
                if (_rolSeleccionado == null)
                {
                    MsgAlerta("Aviso", "Selecciona un rol para eliminar.");
                    return;
                }

                if (MessageBox.Show(
                    $"Eliminas el rol '{_rolSeleccionado.Nombre}'?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _ctrlPermisos.EliminarRol(_rolSeleccionado.Id);
                    MsgInfo("Exito", "Rol eliminado correctamente.");
                    CargarDatos();
                    LimpiarCampos();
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
                if (_usuarioSeleccionado == null || _rolSeleccionado == null)
                {
                    MsgAlerta("Aviso", "Selecciona un usuario y un rol.");
                    return;
                }

                _ctrlPermisos.AsignarRolAUsuario(_usuarioSeleccionado.Id, _rolSeleccionado.Id);
                MsgInfo("Exito", "Rol asignado correctamente.");
                CargarDatos();
                CargarRolesPermisosDelUsuario();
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
                if (_usuarioSeleccionado == null || _rolSeleccionado == null)
                {
                    MsgAlerta("Aviso", "Selecciona un usuario y un rol.");
                    return;
                }

                _ctrlPermisos.EliminarRolDeUsuario(_usuarioSeleccionado.Id, _rolSeleccionado.Id);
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
                if (_usuarioSeleccionado == null || _permisoSeleccionado == null || !_permisoSeleccionado.EsPermiso)
                {
                    MsgAlerta("Aviso", "Selecciona un usuario y un permiso simple.");
                    return;
                }

                _ctrlPermisos.AsignarPermisoAUsuario(_usuarioSeleccionado.Id, _permisoSeleccionado.Id);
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
                if (_usuarioSeleccionado == null || _permisoSeleccionado == null || !_permisoSeleccionado.EsPermiso)
                {
                    MsgAlerta("Aviso", "Selecciona un usuario y un permiso simple.");
                    return;
                }

                _ctrlPermisos.EliminarPermisoDeUsuario(_usuarioSeleccionado.Id, _permisoSeleccionado.Id);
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
                if (_rolSeleccionado == null)
                {
                    MsgAlerta("Aviso", "Selecciona un rol o permiso simple.");
                    return;
                }

                var rolIdSeleccionado = _rolSeleccionado.Id;

                // Si se seleccionó un rol disponible para composición, se asocia ese rol al rol seleccionado.
                if (_rolComboboxSeleccionado != null)
                {
                    _ctrlPermisos.AgregarRolARol(rolIdSeleccionado, _rolComboboxSeleccionado.Id);
                    MsgInfo("Exito", "Rol asociado correctamente.");
                } // Si se seleccionó un permiso simple, se asocia ese permiso al rol seleccionado.
                else if (_permisoSeleccionado != null && _permisoSeleccionado.EsPermiso)
                {
                    _ctrlPermisos.AgregarPermisoARol(rolIdSeleccionado, _permisoSeleccionado.Id);
                    MsgInfo("Exito", "Permiso asociado correctamente.");
                }
                else
                {
                    MsgAlerta("Aviso", "Selecciona un permiso simple o un rol anidado.");
                    return;
                }

                CargarDatos();
                RecargarRolSeleccionado(rolIdSeleccionado);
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
                if (_rolSeleccionado == null)
                {
                    MsgAlerta("Aviso", "Selecciona un rol o permiso simple.");
                    return;
                }

                var rolIdSeleccionado = _rolSeleccionado.Id;
                var rolContenedorId = ObtenerRolContenedorDelComponenteSeleccionado();

                // Si se seleccionó un rol disponible para composición, se desasocia ese rol del rol seleccionado.
                if (_rolComboboxSeleccionado != null)
                {
                    _ctrlPermisos.EliminarRolDeRol(rolContenedorId, _rolComboboxSeleccionado.Id);
                    MsgInfo("Exito", "Rol quitado correctamente.");
                } // Si se seleccionó un permiso simple, se asocia ese permiso al rol seleccionado.
                else if (_permisoSeleccionado != null && _permisoSeleccionado.EsPermiso)
                {
                    _ctrlPermisos.EliminarPermisoDeRol(rolContenedorId, _permisoSeleccionado.Id);
                    MsgInfo("Exito", "Permiso quitado correctamente.");
                }
                else
                {
                    MsgAlerta("Aviso", "Selecciona un permiso simple o un rol anidado.");
                    return;
                }

                CargarDatos();
                RecargarRolSeleccionado(rolIdSeleccionado);
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al quitar componente: {ex.Message}");
            }
        }

        private void ConfigurarCampoClave()
        {
            textBoxClaveUsuario.UseSystemPasswordChar = true;
            textBoxClaveUsuario.ReadOnly = true;
            textBoxClaveUsuario.TextChanged += textBoxClaveUsuario_TextChanged;
            textBoxClaveUsuario.Enter += textBoxClaveUsuario_Enter;
        }

        private void ConfigurarVistaSoloGestionPermisos()
        {
            CargarRolesDisponiblesParaComposicion();
        }

        private void MostrarMarcadorClave()
        {
            _actualizandoCampoClave = true;
            try
            {
                checkBoxEnriptarDesencriptar.Checked = false;
                textBoxClaveUsuario.UseSystemPasswordChar = true;
                textBoxClaveUsuario.Text = ClaveOculta;
                _mostrandoClaveGuardada = false;
            }
            finally
            {
                _actualizandoCampoClave = false;
            }
        }

        private void LimpiarCampos()
        {
            _usuarioSeleccionado = null;
            _rolSeleccionado = null;
            _rolComboboxSeleccionado = null;

            textBoxIdUsuario.Clear();
            textBoxNombreUsuario.Clear();
            _actualizandoCampoClave = true;
            try
            {
                textBoxClaveUsuario.Clear();
                textBoxClaveUsuario.UseSystemPasswordChar = true;
                checkBoxEnriptarDesencriptar.Checked = false;
                _mostrandoClaveGuardada = false;
            }
            finally
            {
                _actualizandoCampoClave = false;
            }

            textBoxTelefono.Clear();
            checkBoxEnriptarDesencriptar.Enabled = false;

            textBoxIdRol.Clear();
            textBoxNombreRol.Clear();

            LimpiarSeleccionPermisoSimple();

            treeViewPermisosPorRol.Nodes.Clear();
            treeViewRolesPermisosUsuario.Nodes.Clear();
            ConfigurarVistaSoloGestionPermisos();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void checkBoxEnriptarDesencriptar_CheckedChanged(object sender, EventArgs e)
        {
            if (_actualizandoCampoClave)
                return;

            try
            {
                if (checkBoxEnriptarDesencriptar.Checked
                    && _usuarioSeleccionado != null
                    && (string.IsNullOrEmpty(textBoxClaveUsuario.Text)
                        || string.Equals(textBoxClaveUsuario.Text, ClaveOculta, StringComparison.Ordinal)))
                {
                    var claveDesencriptada = _ctrlPermisos.ObtenerClaveDesencriptada(_usuarioSeleccionado.Id);
                    _actualizandoCampoClave = true;
                    try
                    {
                        textBoxClaveUsuario.Text = claveDesencriptada;
                    }
                    finally
                    {
                        _actualizandoCampoClave = false;
                    }

                    _mostrandoClaveGuardada = true;
                }

                textBoxClaveUsuario.UseSystemPasswordChar = !checkBoxEnriptarDesencriptar.Checked;

                if (!checkBoxEnriptarDesencriptar.Checked && _mostrandoClaveGuardada)
                    MostrarMarcadorClave();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al mostrar contrasena: {ex.Message}");
                MostrarMarcadorClave();
            }
        }

        private void textBoxClaveUsuario_TextChanged(object sender, EventArgs e)
        {
            if (!_actualizandoCampoClave)
                _mostrandoClaveGuardada = false;
        }

        private void textBoxClaveUsuario_Enter(object sender, EventArgs e)
        {
            if (textBoxClaveUsuario.ReadOnly)
                return;

            if (_usuarioSeleccionado == null
                || !string.Equals(textBoxClaveUsuario.Text, ClaveOculta, StringComparison.Ordinal))
                return;

            _actualizandoCampoClave = true;
            try
            {
                textBoxClaveUsuario.Clear();
            }
            finally
            {
                _actualizandoCampoClave = false;
            }

            _mostrandoClaveGuardada = false;
        }

        private void treeViewUsuarios_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is UsuarioBE usuario)
            {
                _usuarioSeleccionado = usuario;
                MostrarDetallesUsuario();
            }
        }

        private void TreeViewPermisosEventoClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is not PermisoNodoDTO componente || !componente.EsPermiso)
            {
                LimpiarSeleccionPermisoSimple();
                return;
            }

            _permisoSeleccionado = componente;
            textBoxIdPermiso.Text = componente.Id.ToString();
            textBoxNombrePermiso.Text = componente.Nombre;
        }

        private void treeViewPermisos_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeViewPermisosEventoClick(sender, e);
        }

        private void treeViewRoles_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is PermisoNodoDTO rol)
            {
                _rolSeleccionado = rol;
                MostrarDetallesRol();
            }
        }

        private void treeViewPermisosPorRol_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeViewPermisosEventoClick(sender, e);
        }

        private void comboBoxRolComponente_SelectedIndexChanged(object sender, EventArgs e)
        {
            _rolComboboxSeleccionado = comboBoxRolComponente.SelectedItem is PermisoNodoDTO rol 
                && rol.Id > 0 ? rol : null;
        }

        private void CargarRolesDisponiblesParaComposicion()
        {
            if (comboBoxRolComponente == null) return;

            var rolesDisponibles = _ctrlPermisos.ObtenerRoles().Where(
                r => _rolSeleccionado == null || r.Id != _rolSeleccionado.Id)
                .OrderBy(r => r.Nombre);

            var opciones = rolesDisponibles.ToList();
            opciones.Insert(0, new PermisoNodoDTO
            {
                Id = 0,
                Nombre = "(sin rol anidado)",
                Tipo = string.Empty
            });

            comboBoxRolComponente.DataSource = null;
            comboBoxRolComponente.DisplayMember = nameof(PermisoNodoDTO.Nombre);
            comboBoxRolComponente.ValueMember = nameof(PermisoNodoDTO.Id);
            comboBoxRolComponente.DataSource = opciones;
            comboBoxRolComponente.SelectedIndex = 0;
            _rolComboboxSeleccionado = null;
        }

        private void LimpiarSeleccionPermisoSimple()
        {
            _permisoSeleccionado = null;
            textBoxIdPermiso.Clear();
            textBoxNombrePermiso.Clear();
        }

        private int ObtenerRolContenedorDelComponenteSeleccionado()
        {
            var nodoSeleccionado = treeViewPermisosPorRol.SelectedNode;
            if (nodoSeleccionado?.Parent?.Tag is PermisoNodoDTO rolContenedor && rolContenedor.EsRol)
                return rolContenedor.Id;

            return _rolSeleccionado.Id;
        }

        private void RecargarRolSeleccionado(int rolId)
        {
            if (_ctrlPermisos == null)
                return;

            _rolSeleccionado = _ctrlPermisos.ObtenerRoles().FirstOrDefault(r => r.Id == rolId);
            if (_rolSeleccionado == null)
                return;

            MostrarDetallesRol();
        }

    }
}
