using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using BLL;

namespace UI
{
    public partial class FormInsumos : FormUtils
    {
        private readonly UsuarioBE _usuario;
        private readonly InsumoBLL _insumoBLL;

        private List<InsumoBE> _insumos = new List<InsumoBE>();
        private InsumoBE _insumoSeleccionado;

        public FormInsumos(UsuarioBE usuario)
        {
            _usuario = usuario;
            _insumoBLL = new InsumoBLL();

            InitializeComponent();
            ConfigurarGrid();
            CargarInsumos();
        }

        private void ConfigurarGrid()
        {
            gridInsumos.AutoGenerateColumns = false;
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 150 });
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidad", DataPropertyName = "Unidad", Width = 80 });
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio", DataPropertyName = "PrecioUnitario", Width = 100 });
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock Actual", DataPropertyName = "StockActual", Width = 100 });
            gridInsumos.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock Mínimo", DataPropertyName = "StockMinimo", Width = 100 });
        }

        private void CargarInsumos()
        {
            _insumos = _insumoBLL.ObtenerTodos();
            gridInsumos.DataSource = _insumos;
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtUnidad.Clear();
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
            txtUnidad.Text = _insumoSeleccionado.Unidad;
            numPrecio.Value = (decimal)_insumoSeleccionado.PrecioUnitario;
            numStockActual.Value = _insumoSeleccionado.StockActual;
            numStockMinimo.Value = _insumoSeleccionado.StockMinimo;
        }

        private void RegistrarInsumo()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MsgError("Validación", "Nombre requerido.");
                return;
            }

            try
            {
                var insumo = new InsumoBE
                {
                    Id = _insumos.Any() ? _insumos.Max(i => i.Id) + 1 : 1,
                    Nombre = txtNombre.Text,
                    Unidad = txtUnidad.Text,
                    PrecioUnitario = (float)numPrecio.Value,
                    StockActual = (int)numStockActual.Value,
                    StockMinimo = (int)numStockMinimo.Value
                };

                _insumoBLL.Crear(insumo);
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

            try
            {
                _insumoSeleccionado.Nombre = txtNombre.Text;
                _insumoSeleccionado.Unidad = txtUnidad.Text;
                _insumoSeleccionado.PrecioUnitario = (float)numPrecio.Value;
                _insumoSeleccionado.StockActual = (int)numStockActual.Value;
                _insumoSeleccionado.StockMinimo = (int)numStockMinimo.Value;

                _insumoBLL.Actualizar(_insumoSeleccionado);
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
                $"¿Está seguro de que desea eliminar a {_insumoSeleccionado.Nombre}?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    _insumoBLL.Eliminar(_insumoSeleccionado.Id);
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

        private void BtnRegistrar_Click(object sender, EventArgs e) => RegistrarInsumo();
        private void BtnModificar_Click(object sender, EventArgs e) => ModificarInsumo();
        private void BtnEliminar_Click(object sender, EventArgs e) => EliminarInsumo();
        private void BtnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();
        private void GridInsumos_SelectionChanged(object sender, EventArgs e) => SeleccionarInsumo();
    }
}

