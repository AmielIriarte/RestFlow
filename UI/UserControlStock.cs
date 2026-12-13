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
                DGVStock.DataSource = _insumos.Select(i => new
                {
                    i.Id,
                    i.Nombre,
                    i.StockActual,
                    i.StockMinimo,
                    i.UnidadMedida,
                    PrecioUnitario = i.PrecioUnitario.ToString("N2"),
                    i.Estado
                }).ToList();
                DGVStock.Columns["StockActual"].HeaderText = "Stock Actual";
                DGVStock.Columns["StockMinimo"].HeaderText = "Stock Minimo";
                DGVStock.Columns["UnidadMedida"].HeaderText = "Unidad de Medida";
                DGVStock.Columns["PrecioUnitario"].HeaderText = "Precio Unitario";
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar", ex.Message);
            }
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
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

        private void BtnDescontar_Click(object sender, EventArgs e)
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
                _controlador.ReducirStock(_insumoSeleccionado.Id, cantidad);
                MsgInfo("Exito", $"Se descontaron {cantidad} {_insumoSeleccionado.UnidadMedida}(s) de {_insumoSeleccionado.Nombre}.");
                CargarInsumos();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnChequearStock_Click(object sender, EventArgs e)
        {
            var alertas = _insumos.Where(i => i.StockActual <= i.StockMinimo).ToList();
            if (alertas.Any())
            {
                var mensaje = $"{alertas.Count} insumo(s) con stock bajo o en límite:\n" + string.Join(
                    "\n", alertas.Select(a => $"- {a.Nombre}: {a.StockActual} de {a.StockMinimo} ({a.UnidadMedida}) min."));
                MsgAlerta("Stock Bajo", mensaje);
            } else
            {
                MsgInfo("Stock OK", "No hay insumos por debajo del stock mínimo.");
            }
        }

        private void DGVStock_SelectionChanged(object sender, EventArgs e)
        {   // Actualizo el insumo seleccionado y la información mostrada
            if (DGVStock.CurrentRow == null) return;
            var id = (int)DGVStock.CurrentRow.Cells[0].Value;
            _insumoSeleccionado = _insumos.FirstOrDefault(i => i.Id == id);
            if (_insumoSeleccionado == null) return;

            lblInsumoInfo.Text = $"{_insumoSeleccionado.Nombre} - Stock: {_insumoSeleccionado.StockActual} {_insumoSeleccionado.UnidadMedida}";
            numCantidad.Value = 1;
        }
    }
}


