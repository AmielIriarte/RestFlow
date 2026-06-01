using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using BLL;

namespace UI
{
    public partial class FormStock : FormUtils
    {
        private readonly UsuarioBE _usuario;
        private readonly InsumoBLL _insumoBLL;

        private List<InsumoBE> _insumos = new List<InsumoBE>();
        private InsumoBE _insumoSeleccionado;

        public FormStock(UsuarioBE usuario)
        {
            _usuario = usuario;
            _insumoBLL = new InsumoBLL();

            InitializeComponent();
            ConfigurarGrid();
            CargarInsumos();
        }

        private void ConfigurarGrid()
        {
            gridStock.AutoGenerateColumns = false;
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 150 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock Actual", DataPropertyName = "StockActual", Width = 100 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock Mínimo", DataPropertyName = "StockMinimo", Width = 100 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidad", DataPropertyName = "Unidad", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio", DataPropertyName = "PrecioUnitario", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Estado", Width = 100 });
        }

        private void CargarInsumos()
        {
            _insumos = _insumoBLL.ObtenerTodos();
            gridStock.DataSource = _insumos.Select(i => new
            {
                i.Id,
                i.Nombre,
                i.StockActual,
                i.StockMinimo,
                i.Unidad,
                PrecioUnitario = i.PrecioUnitario.ToString("N2"),
                Estado = i.StockActual <= i.StockMinimo ? "? BAJO" : "OK"
            }).ToList();

            VerificaAlertas();
        }

        private void VerificaAlertas()
        {
            var alertas = _insumos.Where(i => i.StockActual <= i.StockMinimo).ToList();
            if (alertas.Any())
            {
                var mensaje = $"? {alertas.Count} insumo(s) con stock bajo:\n\n" +
                              string.Join("\n", alertas.Select(a => $"• {a.Nombre}: {a.StockActual} {a.Unidad}"));
                MsgWarning("Stock Bajo", mensaje);
            }
        }

        private void SeleccionarInsumo()
        {
            if (gridStock.CurrentRow == null) return;
            var id = (int)gridStock.CurrentRow.Cells[0].Value;
            _insumoSeleccionado = _insumos.FirstOrDefault(i => i.Id == id);
            if (_insumoSeleccionado == null) return;

            lblInsumoInfo.Text = $"{_insumoSeleccionado.Nombre} - Stock: {_insumoSeleccionado.StockActual} {_insumoSeleccionado.Unidad}";
            numCantidad.Value = 1;
        }

        private void IngresarStock()
        {
            if (_insumoSeleccionado == null)
            {
                MsgError("Selección", "Seleccione un insumo.");
                return;
            }

            if (!int.TryParse(numCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MsgError("Validación", "Cantidad inválida.");
                return;
            }

            try
            {
                _insumoSeleccionado.StockActual += cantidad;
                _insumoBLL.Actualizar(_insumoSeleccionado);
                MsgInfo("Éxito", $"Se ingresaron {cantidad} {_insumoSeleccionado.Unidad}(s) de {_insumoSeleccionado.Nombre}.");
                CargarInsumos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void DescontarStock()
        {
            if (_insumoSeleccionado == null)
            {
                MsgError("Selección", "Seleccione un insumo.");
                return;
            }

            if (!int.TryParse(numCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MsgError("Validación", "Cantidad inválida.");
                return;
            }

            if (_insumoSeleccionado.StockActual < cantidad)
            {
                MsgError("Stock Insuficiente", $"Stock disponible: {_insumoSeleccionado.StockActual} {_insumoSeleccionado.Unidad}");
                return;
            }

            try
            {
                _insumoSeleccionado.StockActual -= cantidad;
                _insumoBLL.Actualizar(_insumoSeleccionado);
                MsgInfo("Éxito", $"Se descontaron {cantidad} {_insumoSeleccionado.Unidad}(s) de {_insumoSeleccionado.Nombre}.");
                CargarInsumos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnIngresar_Click(object sender, EventArgs e) => IngresarStock();
        private void BtnDescontar_Click(object sender, EventArgs e) => DescontarStock();
        private void GridStock_SelectionChanged(object sender, EventArgs e) => SeleccionarInsumo();
    }
}

