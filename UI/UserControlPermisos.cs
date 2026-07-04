using System;
using System.Linq;
using System.Windows.Forms;
using CTRL_UI;
using BE;

namespace UI
{
    public partial class UserControlPermisos : RestFlowUserControl
    {
        private const string ClaveOculta = "********";

        public UserControlPermisos()
        {
            InitializeComponent();
            ConfigurarCampoClave();
            AjustarLayoutResponsive();
        }

        private readonly CtrlPermisos _ctrlPermisos;
        private readonly UsuarioBE _usuarioAdmin;

        private UsuarioBE _usuarioSeleccionado;
        private PermisoNodoDTO _rolSeleccionado;
        private PermisoNodoDTO _permisoSeleccionado;
        private bool _actualizandoCampoClave;
        private bool _mostrandoClaveGuardada;

        public UserControlPermisos(UsuarioBE usuarioAdmin)
        {
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
            _ctrlPermisos = new CtrlPermisos(usuarioAdmin);
            InitializeComponent();
            ConfigurarCampoClave();
            AjustarLayoutResponsive();

            if (!ValidarAccesoAdmin())
                return;

            CargarDatos();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AjustarLayoutResponsive();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AjustarLayoutResponsive();
        }

        private void AjustarLayoutResponsive()
        {
            if (EnModoDisenio || groupBox4 == null || groupBox8 == null)
                return;

            var grupos = new[] { groupBox4, groupBox6, groupBox5, groupBox7, groupBox8 };
            var arboles = new[]
            {
                treeViewUsuarios,
                treeViewPermisos,
                treeViewRoles,
                treeViewPermisosPorRol,
                treeViewRolesPermisosUsuario
            };
            const int margen = 20;
            const int separacion = 10;
            const int superior = 298;
            var ancho = Math.Max(180, (Width - (margen * 2) - (separacion * 4)) / 5);
            var alto = Math.Max(300, Height - superior - 20);

            for (var indice = 0; indice < grupos.Length; indice++)
            {
                var grupo = grupos[indice];
                grupo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
                grupo.SetBounds(margen + ((ancho + separacion) * indice), superior, ancho, alto);

                var arbol = arboles[indice];
                arbol.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                arbol.SetBounds(6, 21, Math.Max(100, grupo.ClientSize.Width - 12), Math.Max(100, grupo.ClientSize.Height - 27));
            }
        }

        private bool ValidarAccesoAdmin()
        {
            if (!_usuarioAdmin.TienePermiso("GestionarPermisos"))
            {
                MsgError("Acceso Denegado", "Solo administradores pueden acceder a esta ventana.");
                CerrarVista();
                return false;
            }

            return true;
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

            foreach (var permiso in _ctrlPermisos.ObtenerPermisosPorRol(_rolSeleccionado.Id))
                AgregarNodoPermiso(treeViewPermisosPorRol.Nodes, permiso);
        }

        private void CargarRolesPermisosDelUsuario()
        {
            treeViewRolesPermisosUsuario.Nodes.Clear();
            if (_usuarioSeleccionado == null) return;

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


        // ==================== MOSTRAR DETALLES ====================
        private void MostrarDetallesUsuario()
        {
            textBoxIdUsuario.Text = _usuarioSeleccionado.Id.ToString();
            textBoxNombreUsuario.Text = _usuarioSeleccionado.Nombre;
            textBoxTelefono.Text = _usuarioSeleccionado.Telefono;
            MostrarMarcadorClave();
            checkBoxDeshabilitar.Checked = !_usuarioSeleccionado.Activo;

            var esAdministradorBase = string.Equals(_usuarioSeleccionado.Nombre, "admin", StringComparison.OrdinalIgnoreCase);
            var esUsuarioActual = _usuarioSeleccionado.Id == _usuarioAdmin.Id;
            textBoxNombreUsuario.ReadOnly = esAdministradorBase;
            checkBoxDeshabilitar.Enabled = !esAdministradorBase && !esUsuarioActual;
            btnEliminarUsuario.Enabled = _usuarioSeleccionado.Activo && !esAdministradorBase && !esUsuarioActual;

            CargarRolesPermisosDelUsuario();
        }

        private void MostrarDetallesRol()
        {
            textBoxIdRol.Text = _rolSeleccionado.Id.ToString();
            textBoxNombreRol.Text = _rolSeleccionado.Nombre;
            CargarPermisosPorRol();
        }


        // ======================== Usuarios ========================
        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado != null)
                {
                    MsgWarning("Aviso", "Limpia los campos antes de agregar un usuario nuevo.");
                    return;
                }

                if (!ValidarCamposUsuario(true))
                    return;

                _ctrlPermisos.CrearUsuario(
                    textBoxNombreUsuario.Text,
                    textBoxTelefono.Text,
                    textBoxClaveUsuario.Text,
                    !checkBoxDeshabilitar.Checked);

                MsgInfo("Exito", "Usuario agregado correctamente.");
                CargarDatos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al agregar usuario: {ex.Message}");
            }
        }

        private void btnModificarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un usuario para modificar.");
                    return;
                }

                if (!ValidarCamposUsuario(false))
                    return;

                _ctrlPermisos.ActualizarUsuario(
                    _usuarioSeleccionado.Id,
                    textBoxNombreUsuario.Text,
                    textBoxTelefono.Text,
                    ObtenerNuevaClaveUsuario(),
                    !checkBoxDeshabilitar.Checked);

                MsgInfo("Exito", "Usuario modificado correctamente.");
                CargarDatos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al modificar usuario: {ex.Message}");
            }
        }

        private void btnEliminarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un usuario para eliminar.");
                    return;
                }

                if (MessageBox.Show(
                    $"Desactivar el usuario '{_usuarioSeleccionado.Nombre}'?\nEsta es una baja logica.",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _ctrlPermisos.DesactivarUsuario(_usuarioSeleccionado.Id);
                    MsgInfo("Exito", "Usuario desactivado correctamente.");
                    CargarDatos();
                }
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al eliminar usuario: {ex.Message}");
            }
        }

        private bool ValidarCamposUsuario(bool requiereClave)
        {
            if (string.IsNullOrWhiteSpace(textBoxNombreUsuario.Text))
            {
                MsgWarning("Validacion", "Ingresa el nombre del usuario.");
                textBoxNombreUsuario.Focus();
                return false;
            }

            if (requiereClave && string.IsNullOrWhiteSpace(textBoxClaveUsuario.Text))
            {
                MsgWarning("Validacion", "Ingresa una contrasena.");
                textBoxClaveUsuario.Focus();
                return false;
            }

            return true;
        }

        // ======================== Roles ========================
        private void btnAgregarRol_Click(object sender, EventArgs e)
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

        private void btnModificarRol_Click(object sender, EventArgs e)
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

        private void btnEliminarRol_Click(object sender, EventArgs e)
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
        private void btnAgregarRolAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null || _rolSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un usuario y un rol.");
                    return;
                }

                _ctrlPermisos.AsignarRolAUsuario(_usuarioSeleccionado.Id, _rolSeleccionado.Id);
                MsgInfo("Éxito", $"Rol asignado correctamente.");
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
                    MsgWarning("Aviso", "Selecciona un usuario y un rol.");
                    return;
                }

                _ctrlPermisos.EliminarRolDeUsuario(_usuarioSeleccionado.Id, _rolSeleccionado.Id);
                MsgInfo("Éxito", "Rol quitado correctamente.");
                CargarDatos();
                CargarRolesPermisosDelUsuario();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al quitar rol: {ex.Message}");
            }
        }

        // ======================== Permisos ========================

        private void btnAgregarPermiso_Click(object sender, EventArgs e)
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

        private void btnModificarPermiso_Click(object sender, EventArgs e)
        {
            try
            {
                if (_permisoSeleccionado == null || string.IsNullOrWhiteSpace(textBoxNombrePermiso.Text))
                {
                    MsgWarning("Aviso", "Selecciona un permiso y completa los datos.");
                    return;
                }

                _ctrlPermisos.ActualizarPermiso(_permisoSeleccionado.Id, textBoxNombrePermiso.Text);
                MsgInfo("Éxito", "Permiso modificado correctamente.");
                CargarDatos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al modificar permiso: {ex.Message}");
            }
        }

        private void btnEliminarPermiso_Click(object sender, EventArgs e)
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

        private void btnAgregarPermisoAUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioSeleccionado == null || _permisoSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un usuario y un permiso.");
                    return;
                }

                _ctrlPermisos.AsignarPermisoAUsuario(_usuarioSeleccionado.Id, _permisoSeleccionado.Id);
                MsgInfo("Éxito", "Permiso asignado correctamente.");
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
                if (_usuarioSeleccionado == null || _permisoSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un usuario y un permiso.");
                    return;
                }

                _ctrlPermisos.EliminarPermisoDeUsuario(_usuarioSeleccionado.Id, _permisoSeleccionado.Id);
                MsgInfo("Éxito", "Permiso quitado correctamente.");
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
                if (_rolSeleccionado == null || _permisoSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un rol y un permiso.");
                    return;
                }

                _ctrlPermisos.AgregarPermisoARol(_rolSeleccionado.Id, _permisoSeleccionado.Id);
                MsgInfo("Éxito", "Permiso asociado correctamente.");
                CargarDatos();
                CargarPermisosPorRol();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al asociar permiso: {ex.Message}");
            }
        }

        private void btnQuitarPermisoARol_Click(object sender, EventArgs e)
        {
            try
            {
                if (_rolSeleccionado == null || _permisoSeleccionado == null)
                {
                    MsgWarning("Aviso", "Selecciona un rol y un permiso.");
                    return;
                }

                _ctrlPermisos.EliminarPermisoDeRol(_rolSeleccionado.Id, _permisoSeleccionado.Id);
                MsgInfo("Éxito", "Permiso quitado correctamente.");
                CargarDatos();
                CargarPermisosPorRol();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al quitar permiso: {ex.Message}");
            }
        }


        // ======================== Opciones ========================
        private void ConfigurarCampoClave()
        {
            textBoxClaveUsuario.UseSystemPasswordChar = true;
            textBoxClaveUsuario.TextChanged += textBoxClaveUsuario_TextChanged;
            textBoxClaveUsuario.Enter += textBoxClaveUsuario_Enter;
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

        private string ObtenerNuevaClaveUsuario()
        {
            return string.Equals(textBoxClaveUsuario.Text, ClaveOculta, StringComparison.Ordinal)
                ? null
                : textBoxClaveUsuario.Text;
        }

        private void LimpiarCampos()
        {
            _usuarioSeleccionado = null;
            _rolSeleccionado = null;
            _permisoSeleccionado = null;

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
            checkBoxDeshabilitar.Checked = false;
            textBoxNombreUsuario.ReadOnly = false;
            checkBoxDeshabilitar.Enabled = true;
            btnEliminarUsuario.Enabled = true;

            textBoxIdRol.Clear();
            textBoxNombreRol.Clear();

            textBoxIdPermiso.Clear();
            textBoxNombrePermiso.Clear();

            treeViewPermisosPorRol.Nodes.Clear();
            treeViewRolesPermisosUsuario.Nodes.Clear();

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            CerrarVista();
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
                MsgError("Error", $"Error al mostrar contraseña: {ex.Message}");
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

        // ======================== TreeViews ========================
        private void treeViewUsuarios_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is UsuarioBE usuario)
            {
                _usuarioSeleccionado = usuario;
                MostrarDetallesUsuario();
            }
        }

        private void treeViewPermisos_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is PermisoNodoDTO permiso)
            {
                _permisoSeleccionado = permiso;
                textBoxIdPermiso.Text = permiso.Id.ToString();
                textBoxNombrePermiso.Text = permiso.Nombre;
            }
        }

        private void treeViewRoles_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is PermisoNodoDTO rol)
            {
                _rolSeleccionado = rol;
                MostrarDetallesRol();
            }
        }
    }
}

