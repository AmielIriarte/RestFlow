using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlStock : RestFlowUserControl
    {
        public UserControlStock()
        {
            InitializeComponent();
        }

        private readonly CtrlStock _controlador;

        private List<InsumoBE> _insumos = new List<InsumoBE>();
        private InsumoBE _insumoSeleccionado;

        public UserControlStock(UsuarioBE usuario)
        {
            _controlador = new CtrlStock(usuario);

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
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Stock Minimo", DataPropertyName = "StockMinimo", Width = 100 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidad", DataPropertyName = "UnidadMedida", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio", DataPropertyName = "PrecioUnitario", Width = 80 });
            gridStock.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Estado", Width = 100 });
        }

        private void CargarInsumos()
        {
            try
            {
                _insumos = _controlador.ObtenerTodos();
                gridStock.DataSource = _insumos.Select(i => new
                {
                    i.Id,
                    i.Nombre,
                    i.StockActual,
                    i.StockMinimo,
                    UnidadMedida = i.UnidadMedida,
                    PrecioUnitario = i.PrecioUnitario.ToString("N2"),
                    Estado = i.StockActual <= i.StockMinimo ? "BAJO" : "OK"
                }).ToList();
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar", ex.Message);
            }
        }

        private void VerificaAlertas()
        {
            var alertas = _insumos.Where(i => i.StockActual <= i.StockMinimo).ToList();
            if (alertas.Any())
            {
                var mensaje = $"{alertas.Count} insumo(s) con stock bajo:\n\n" +
                              string.Join("\n", alertas.Select(a => $"- {a.Nombre}: {a.StockActual} {a.UnidadMedida}"));
                MsgWarning("Stock Bajo", mensaje);
                return;
            }

            MsgInfo("Stock OK", "No hay insumos por debajo del stock mínimo.");
        }

        private void SeleccionarInsumo()
        {
            if (gridStock.CurrentRow == null) return;
            var id = (int)gridStock.CurrentRow.Cells[0].Value;
            _insumoSeleccionado = _insumos.FirstOrDefault(i => i.Id == id);
            if (_insumoSeleccionado == null) return;

            lblInsumoInfo.Text = $"{_insumoSeleccionado.Nombre} - Stock: {_insumoSeleccionado.StockActual} {_insumoSeleccionado.UnidadMedida}";
            numCantidad.Value = 1;
        }

        private void IngresarStock()
        {
            if (_insumoSeleccionado == null)
            {
                MsgError("Seleccion", "Seleccione un insumo.");
                return;
            }

            if (!int.TryParse(numCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MsgError("Validacion", "Cantidad invalida.");
                return;
            }

            try
            {
                _controlador.AgregarStock(_insumoSeleccionado.Id, cantidad);
                MsgInfo("Exito", $"Se ingresaron {cantidad} {_insumoSeleccionado.UnidadMedida}(s) de {_insumoSeleccionado.Nombre}.");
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
                MsgError("Seleccion", "Seleccione un insumo.");
                return;
            }

            if (!int.TryParse(numCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MsgError("Validacion", "Cantidad invalida.");
                return;
            }

            if (_insumoSeleccionado.StockActual < cantidad)
            {
                MsgError("Stock Insuficiente", $"Stock disponible: {_insumoSeleccionado.StockActual} {_insumoSeleccionado.UnidadMedida}");
                return;
            }

            try
            {
                _controlador.ReducirStock(_insumoSeleccionado.Id, cantidad);
                MsgInfo("Exito", $"Se descontaron {cantidad} {_insumoSeleccionado.UnidadMedida}(s) de {_insumoSeleccionado.Nombre}.");
                CargarInsumos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            IngresarStock();
        }

        private void BtnDescontar_Click(object sender, EventArgs e)
        {
            DescontarStock();
        }

        private void BtnChequearStock_Click(object sender, EventArgs e)
        {
            VerificaAlertas();
        }

        private void GridStock_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarInsumo();
        }
    }
}


