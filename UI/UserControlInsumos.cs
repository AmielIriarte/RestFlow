using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlInsumos : RestFlowUserControl
    {
        public UserControlInsumos()
        {
            InitializeComponent();
        }

        private readonly CtrlStock _controlador;

        private List<InsumoBE> _insumos = new List<InsumoBE>();
        private InsumoBE _insumoSeleccionado;

        public UserControlInsumos(UsuarioBE usuario)
        {
            _controlador = new CtrlStock(usuario);

            InitializeComponent();
            ConfigurarGrid();
            CargarInsumos();
        }

        private void ConfigurarGrid()
        {
            gridInsumos.AutoGenerateColumns = false;
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 150 });
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidad de Medida", DataPropertyName = "UnidadMedida", Width = 100 });
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio Unitario", DataPropertyName = "PrecioUnitario", Width = 100 });
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock Actual", DataPropertyName = "StockActual", Width = 100 });
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock Mínimo", DataPropertyName = "StockMinimo", Width = 100 });
        }

        private void CargarInsumos()
        {
            try
            {
                _insumos = _controlador.ObtenerTodos();
                gridInsumos.DataSource = _insumos;
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar", ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtUnidadMedida.Clear();
            numPrecio.Value = 0;
            numStockActual.Value = 0;
            numStockMinimo.Value = 0;
            _insumoSeleccionado = null;
        }

        private void SeleccionarInsumo()
        {
            if (gridInsumos.CurrentRow == null) return;
            var id = (int)gridInsumos.CurrentRow.Cells[0].Value;
            _insumoSeleccionado = _insumos.FirstOrDefault(i => i.Id == id);
            if (_insumoSeleccionado == null) return;

            txtNombre.Text = _insumoSeleccionado.Nombre;
            txtUnidadMedida.Text = _insumoSeleccionado.UnidadMedida;
            numPrecio.Value = (decimal)_insumoSeleccionado.PrecioUnitario;
            numStockActual.Value = _insumoSeleccionado.StockActual;
            numStockMinimo.Value = _insumoSeleccionado.StockMinimo;
        }

        private void RegistrarInsumo()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MsgError("Validación", "Nombre del insumo requerido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUnidadMedida.Text))
            {
                MsgError("Validación", "Unidad de medida requerida.");
                return;
            }

            if (numPrecio.Value <= 0)
            {
                MsgError("Validación", "Precio debe ser mayor a 0.");
                return;
            }

            try
            {
                var insumo = new InsumoBE
                {
                    Nombre = txtNombre.Text,
                    UnidadMedida = txtUnidadMedida.Text,
                    PrecioUnitario = (float)numPrecio.Value,
                    StockActual = (int)numStockActual.Value,
                    StockMinimo = (int)numStockMinimo.Value,
                    Estado = "Activo"
                };

                _controlador.CrearInsumo(insumo);
                MsgInfo("Éxito", "Insumo registrado exitosamente.");
                LimpiarCampos();
                CargarInsumos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void ModificarInsumo()
        {
            if (_insumoSeleccionado == null)
            {
                MsgError("Selección", "Seleccione un insumo para modificar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MsgError("Validación", "Nombre del insumo requerido.");
                return;
            }

            try
            {
                _insumoSeleccionado.Nombre = txtNombre.Text;
                _insumoSeleccionado.UnidadMedida = txtUnidadMedida.Text;
                _insumoSeleccionado.PrecioUnitario = (float)numPrecio.Value;
                _insumoSeleccionado.StockMinimo = (int)numStockMinimo.Value;

                _controlador.ActualizarInsumo(_insumoSeleccionado);
                MsgInfo("Éxito", "Insumo modificado exitosamente.");
                LimpiarCampos();
                CargarInsumos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void EliminarInsumo()
        {
            if (_insumoSeleccionado == null)
            {
                MsgError("Selección", "Seleccione un insumo para eliminar.");
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Está seguro de que desea eliminar '{_insumoSeleccionado.Nombre}'?",
                "Confirmación de Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    _controlador.EliminarInsumo(_insumoSeleccionado.Id);
                    MsgInfo("Éxito", "Insumo eliminado exitosamente.");
                    LimpiarCampos();
                    CargarInsumos();
                }
                catch (Exception ex)
                {
                    MsgError("Error", ex.Message);
                }
            }
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            RegistrarInsumo();
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            ModificarInsumo();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            EliminarInsumo();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void GridInsumos_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarInsumo();
        }
    }
}


