using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlProveedores : RestFlowUserControl
    {
        public UserControlProveedores()
        {
            InitializeComponent();

            _controlador = new CtrlProveedores();
            CargarProveedores();
        }

        private readonly CtrlProveedores _controlador;
        private List<ProveedorBE> _proveedores = new List<ProveedorBE>();
        private ProveedorBE _proveedorSeleccionado;

        private void CargarProveedores()
        {
            try
            {
                _proveedores = _controlador.ObtenerTodos();
                DGVProveedores.DataSource = _proveedores.Select(
                    p => new {
                        p.Id, p.Nombre, p.Telefono, p.Email, 
                        Ordenes = p.OrdenesCompra?.Count ?? 0
                    }).ToList();

                if (DGVProveedores.Rows.Count == 0)
                {
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar", ex.Message);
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
            try
            {
                var proveedor = new ProveedorBE
                {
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

        private void BtnModificar_Click(object sender, EventArgs e)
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

        private void BtnEliminar_Click(object sender, EventArgs e)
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
            {
                return;
            }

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

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void GridProveedores_SelectionChanged(object sender, EventArgs e)
        {
            if (DGVProveedores.CurrentRow == null || DGVProveedores.CurrentRow.IsNewRow)
            {
                return;
            }

            var id = Convert.ToInt32(DGVProveedores.CurrentRow.Cells["Id"].Value);
            _proveedorSeleccionado = _proveedores.FirstOrDefault(p => p.Id == id);
            if (_proveedorSeleccionado == null)
            {
                return;
            }

            txtNombre.Text = _proveedorSeleccionado.Nombre;
            txtTelefono.Text = _proveedorSeleccionado.Telefono;
            txtEmail.Text = _proveedorSeleccionado.Email;
        }
    }
}
