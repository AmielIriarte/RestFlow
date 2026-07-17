using System;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;
using Services;

namespace UI
{
    public partial class UserControlPermisos : RestFlowUserControl
    {
        private const string ClaveOculta = "********";

        private readonly CtrlPermisos _ctrlPermisos;
        private readonly UsuarioBE _usuarioAdmin;

        private UsuarioBE _usuarioSeleccionado;
        private PermisoNodoDTO _rolSeleccionado;
        private PermisoNodoDTO _permisoSeleccionado;
        private PermisoNodoDTO _componenteSeleccionadoParaRol;
        private PermisoNodoDTO _rolDisponibleParaComposicion;
        private bool _actualizandoCampoClave;
        private bool _mostrandoClaveGuardada;

        public UserControlPermisos()
        {
            InitializeComponent();
            ConfigurarCampoClave();
            ConfigurarVistaSoloGestionPermisos();
            AjustarLayoutResponsive();
        }

        public UserControlPermisos(UsuarioBE usuarioAdmin)
        {
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
            _ctrlPermisos = new CtrlPermisos(usuarioAdmin);

            InitializeComponent();
            ConfigurarCampoClave();
            ConfigurarVistaSoloGestionPermisos();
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

            const int margen = 20;
            const int separacion = 12;

            groupBox1.Location = new System.Drawing.Point(margen, 11);
            groupBox2.Location = new System.Drawing.Point(groupBox1.Right + separacion, 13);
            groupBox3.Location = new System.Drawing.Point(groupBox2.Right + separacion, 13);

            var filaAccionesY = groupBox2.Bottom + 12;
            groupBox9.Location = new System.Drawing.Point(groupBox2.Left, filaAccionesY);
            groupBox10.Location = new System.Drawing.Point(groupBox9.Right + separacion, filaAccionesY);
            groupBox11.Location = new System.Drawing.Point(groupBox10.Right + separacion, filaAccionesY - 1);
            groupBox13.Location = new System.Drawing.Point(groupBox11.Right + separacion, filaAccionesY - 1);

            var grupos = new[] { groupBox4, groupBox6, groupBox5, groupBox7, groupBox8 };
            var arboles = new[]
            {
                treeViewUsuarios,
                treeViewPermisos,
                treeViewRoles,
                treeViewPermisosPorRol,
                treeViewRolesPermisosUsuario
            };
            var superior = Math.Max(groupBox1.Bottom, groupBox13.Bottom) + 16;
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
            if (!_usuarioAdmin.TienePermiso(PermisosSistema.GestionarPermisos))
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

            var permisosAgrupados = permisos
                .Select(permiso => new
                {
                    Permiso = permiso,
                    Agrupacion = PermisosSistema.ObtenerAgrupacionPermiso(permiso.Nombre)
                })
                .GroupBy(item => new { item.Agrupacion.Seccion, item.Agrupacion.OrdenSeccion })
                .OrderBy(grupo => grupo.Key.OrdenSeccion);

            foreach (var seccion in permisosAgrupados)
            {
                var nodoSeccion = treeViewPermisos.Nodes.Add(seccion.Key.Seccion);
                var vistas = seccion
                    .GroupBy(item => new { item.Agrupacion.Vista, item.Agrupacion.OrdenVista })
                    .OrderBy(grupo => grupo.Key.OrdenVista);

                foreach (var vista in vistas)
                {
                    var nodoVista = nodoSeccion.Nodes.Add(vista.Key.Vista);
                    foreach (var item in vista.OrderBy(p => p.Agrupacion.OrdenPermiso).ThenBy(p => p.Permiso.Nombre))
                    {
                        var nodoPermiso = nodoVista.Nodes.Add($"{item.Permiso.Nombre} (ID:{item.Permiso.Id})");
                        nodoPermiso.Tag = item.Permiso;
                    }
                }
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
            checkBoxDeshabilitar.Checked = !_usuarioSeleccionado.Activo;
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
                    MsgWarning("Aviso", "Selecciona un rol y completa los datos.");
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
                    MsgWarning("Aviso", "Selecciona un rol para eliminar.");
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
                    MsgWarning("Aviso", "Selecciona un usuario y un rol.");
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
                    MsgWarning("Aviso", "Selecciona un usuario y un rol.");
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

        private void btnAgregarPermiso_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxNombrePermiso.Text))
                {
                    MsgError("Validacion", "El nombre del permiso no puede estar vacio.");
                    return;
                }

                _ctrlPermisos.CrearPermiso(textBoxNombrePermiso.Text);
                MsgInfo("Exito", "Permiso creado correctamente.");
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
                MsgInfo("Exito", "Permiso modificado correctamente.");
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
                    $"Eliminas el permiso '{_permisoSeleccionado.Nombre}'?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _ctrlPermisos.EliminarPermiso(_permisoSeleccionado.Id);
                    MsgInfo("Exito", "Permiso eliminado correctamente.");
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
                if (_usuarioSeleccionado == null || _permisoSeleccionado == null || !_permisoSeleccionado.EsPermiso)
                {
                    MsgWarning("Aviso", "Selecciona un usuario y un permiso simple.");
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
                    MsgWarning("Aviso", "Selecciona un usuario y un permiso simple.");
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
                    MsgWarning("Aviso", "Selecciona un rol.");
                    return;
                }

                var rolIdSeleccionado = _rolSeleccionado.Id;

                if (_rolDisponibleParaComposicion != null)
                {
                    _ctrlPermisos.AgregarRolARol(_rolSeleccionado.Id, _rolDisponibleParaComposicion.Id);
                    MsgInfo("Exito", "Rol asociado correctamente.");
                }
                else if (_permisoSeleccionado != null && _permisoSeleccionado.EsPermiso)
                {
                    _ctrlPermisos.AgregarPermisoARol(_rolSeleccionado.Id, _permisoSeleccionado.Id);
                    MsgInfo("Exito", "Permiso asociado correctamente.");
                }
                else
                {
                    MsgWarning("Aviso", "Selecciona un permiso simple o un rol anidado.");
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
                if (_rolSeleccionado == null || _componenteSeleccionadoParaRol == null)
                {
                    MsgWarning("Aviso", "Selecciona un componente dentro de 'Permisos por Rol'.");
                    return;
                }

                var rolIdSeleccionado = _rolSeleccionado.Id;
                var rolContenedorId = ObtenerRolContenedorDelComponenteSeleccionado();

                if (_componenteSeleccionadoParaRol.EsRol)
                {
                    _ctrlPermisos.EliminarRolDeRol(rolContenedorId, _componenteSeleccionadoParaRol.Id);
                    MsgInfo("Exito", "Rol quitado correctamente.");
                }
                else
                {
                    _ctrlPermisos.EliminarPermisoDeRol(rolContenedorId, _componenteSeleccionadoParaRol.Id);
                    MsgInfo("Exito", "Permiso quitado correctamente.");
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
            groupBox1.Text = "Usuario seleccionado";
            groupBox6.Text = "Permisos simples por vista";
            groupBox11.Text = "Composicion de rol";
            textBoxNombreUsuario.ReadOnly = true;
            textBoxTelefono.ReadOnly = true;
            textBoxClaveUsuario.ReadOnly = true;
            checkBoxDeshabilitar.Enabled = false;
            checkBoxEnriptarDesencriptar.Enabled = false;
            btnAgregarUsuario.Visible = false;
            btnModificarUsuario.Visible = false;
            btnEliminarUsuario.Visible = false;
            btnGestionarUsuarios.Visible = _usuarioAdmin != null && CtrlUsuarios.PuedeGestionarUsuarios(_usuarioAdmin);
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
            _componenteSeleccionadoParaRol = null;
            _rolDisponibleParaComposicion = null;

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

        private void treeViewPermisos_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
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
            if (e.Node.Tag is not PermisoNodoDTO componente)
                return;

            treeViewPermisosPorRol.SelectedNode = e.Node;
            _componenteSeleccionadoParaRol = componente;
        }

        private void comboBoxRolComponente_SelectedIndexChanged(object sender, EventArgs e)
        {
            _rolDisponibleParaComposicion = comboBoxRolComponente.SelectedItem is PermisoNodoDTO rol && rol.Id > 0
                ? rol
                : null;
        }

        private void CargarRolesDisponiblesParaComposicion()
        {
            if (comboBoxRolComponente == null)
                return;

            var rolesDisponibles = _ctrlPermisos == null
                ? Enumerable.Empty<PermisoNodoDTO>()
                : _ctrlPermisos.ObtenerRoles()
                    .Where(r => _rolSeleccionado == null || r.Id != _rolSeleccionado.Id)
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
            _rolDisponibleParaComposicion = null;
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

        private void btnGestionarUsuarios_Click(object sender, EventArgs e)
        {
            using (var formUsuarios = new FormUsuarios(_usuarioAdmin))
            {
                formUsuarios.ShowDialog(FindForm());
            }

            CargarDatos();
        }
    }
}
