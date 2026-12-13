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

            _controlador = new CtrlStock();
            CargarInsumos();
        }

        private readonly CtrlStock _controlador;
        private List<InsumoBE> _insumos = new List<InsumoBE>();
        private InsumoBE _insumoSeleccionado;

        private void CargarInsumos()
        {
            try
            {
                _insumos = _controlador.ObtenerTodos();
                DGVInsumos.DataSource = _insumos.Select(i => new
                {
                    i.Id,
                    i.Nombre,
                    i.StockActual,
                    i.StockMinimo,
                    i.UnidadMedida,
                    PrecioUnitario = i.PrecioUnitario.ToString("N2"),
                    i.Estado
                }).ToList();
                DGVInsumos.Columns["StockActual"].HeaderText = "Stock Actual";
                DGVInsumos.Columns["StockMinimo"].HeaderText = "Stock Mínimo";
                DGVInsumos.Columns["UnidadMedida"].HeaderText = "Unidad de Medida";
                DGVInsumos.Columns["PrecioUnitario"].HeaderText = "Precio Unitario";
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

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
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

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                _insumoSeleccionado.Nombre = txtNombre.Text;
                _insumoSeleccionado.UnidadMedida = txtUnidadMedida.Text;
                _insumoSeleccionado.PrecioUnitario = (float)numPrecio.Value;
                _insumoSeleccionado.StockActual = (int)numStockActual.Value;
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

        private void BtnEliminar_Click(object sender, EventArgs e)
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

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Selecciona un insumo de la lista y llena los campos del formulario con sus datos
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GridInsumos_SelectionChanged(object sender, EventArgs e)
        {
            if (DGVInsumos.CurrentRow == null) return;

            var id = (int)DGVInsumos.CurrentRow.Cells[0].Value;

            _insumoSeleccionado = _insumos.FirstOrDefault(i => i.Id == id);
            if (_insumoSeleccionado == null) return;

            txtNombre.Text = _insumoSeleccionado.Nombre;
            txtUnidadMedida.Text = _insumoSeleccionado.UnidadMedida;
            numPrecio.Value = (decimal)_insumoSeleccionado.PrecioUnitario;
            numStockActual.Value = _insumoSeleccionado.StockActual;
            numStockMinimo.Value = _insumoSeleccionado.StockMinimo;
        }
    }
}


