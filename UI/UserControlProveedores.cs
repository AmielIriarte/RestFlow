using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;
using Services;

namespace UI
{
    public partial class UserControlProveedores : RestFlowUserControl
    {
        public UserControlProveedores()
        {
            InitializeComponent();
        }

        private readonly CtrlProveedores _controlador;

        private List<ProveedorBE> _proveedores = new List<ProveedorBE>();
        private ProveedorBE _proveedorSeleccionado;

        public UserControlProveedores(UsuarioBE usuario)
        {
            _controlador = new CtrlProveedores(usuario);

            InitializeComponent();
            ConfigurarGrid();
            CargarProveedores();
            AplicarPermisosVista();
        }

        private void ConfigurarGrid()
        {
            gridProveedores.AutoGenerateColumns = false;
            gridProveedores.Columns.Clear();
            gridProveedores.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridProveedores.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNombre", HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 180 });
            gridProveedores.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTelefono", HeaderText = "Teléfono", DataPropertyName = "Telefono", Width = 130 });
            gridProveedores.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEmail", HeaderText = "Email", DataPropertyName = "Email", Width = 220 });
            gridProveedores.Columns.Add(new DataGridViewTextBoxColumn { Name = "colOrdenes", HeaderText = "Órdenes", DataPropertyName = "Ordenes", Width = 90 });
        }

        private void CargarProveedores()
        {
            try
            {
                _proveedores = _controlador.ObtenerTodos();
                gridProveedores.DataSource = _proveedores.Select(p => new
                {
                    p.Id,
                    p.Nombre,
                    p.Telefono,
                    p.Email,
                    Ordenes = p.OrdenesCompra?.Count ?? 0
                }).ToList();

                if (gridProveedores.Rows.Count == 0)
                    LimpiarCampos();
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar", ex.Message);
            }
        }

        private void SeleccionarProveedor()
        {
            if (gridProveedores.CurrentRow == null || gridProveedores.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(gridProveedores.CurrentRow.Cells["colId"].Value);
            _proveedorSeleccionado = _proveedores.FirstOrDefault(p => p.Id == id);
            if (_proveedorSeleccionado == null)
                return;

            txtNombre.Text = _proveedorSeleccionado.Nombre;
            txtTelefono.Text = _proveedorSeleccionado.Telefono;
            txtEmail.Text = _proveedorSeleccionado.Email;
        }

        private void RegistrarProveedor()
        {
            try
            {
                var proveedor = new ProveedorBE
                {
                    Id = _proveedores.Any() ? _proveedores.Max(p => p.Id) + 1 : 1,
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                _controlador.Crear(proveedor);
                MsgInfo("Éxito", "Proveedor registrado correctamente.");
                LimpiarCampos();
                CargarProveedores();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void ModificarProveedor()
        {
            if (_proveedorSeleccionado == null)
            {
                MsgError("Selección", "Seleccione un proveedor.");
                return;
            }

            try
            {
                _proveedorSeleccionado.Nombre = txtNombre.Text.Trim();
                _proveedorSeleccionado.Telefono = txtTelefono.Text.Trim();
                _proveedorSeleccionado.Email = txtEmail.Text.Trim();

                _controlador.Actualizar(_proveedorSeleccionado);
                MsgInfo("Éxito", "Proveedor modificado correctamente.");
                LimpiarCampos();
                CargarProveedores();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void EliminarProveedor()
        {
            if (_proveedorSeleccionado == null)
            {
                MsgError("Selección", "Seleccione un proveedor.");
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Eliminar proveedor '{_proveedorSeleccionado.Nombre}'?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes)
                return;

            try
            {
                _controlador.Eliminar(_proveedorSeleccionado.Id);
                MsgInfo("Éxito", "Proveedor eliminado correctamente.");
                LimpiarCampos();
                CargarProveedores();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            _proveedorSeleccionado = null;
            txtNombre.Focus();
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            RegistrarProveedor();
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            ModificarProveedor();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            EliminarProveedor();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void GridProveedores_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarProveedor();
        }
        private void AplicarPermisosVista()
        {
            if (_controlador == null)
                return;

            var puedeRegistrar = _controlador.TieneAlguno(PermisosSistema.GestionarProveedores, PermisosSistema.RegistrarProveedor);
            var puedeModificar = _controlador.TieneAlguno(PermisosSistema.GestionarProveedores, PermisosSistema.ModificarProveedor);
            var puedeEliminar = _controlador.TieneAlguno(PermisosSistema.GestionarProveedores, PermisosSistema.EliminarProveedor);
            var puedeEditar = puedeRegistrar || puedeModificar;

            AplicarPermisoEdicion(puedeEditar, txtNombre, txtTelefono, txtEmail);
            AplicarPermisoAccion(puedeRegistrar, btnRegistrar);
            AplicarPermisoAccion(puedeModificar, btnModificar);
            AplicarPermisoAccion(puedeEliminar, btnEliminar);
        }
    }
}
