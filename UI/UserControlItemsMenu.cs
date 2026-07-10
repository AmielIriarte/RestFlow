using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlItemsMenu : RestFlowUserControl
    {
        private readonly CtrlItemsMenu _controlador;
        private List<ItemMenuBE> _items = new List<ItemMenuBE>();
        private ItemMenuBE _itemSeleccionado;

        public UserControlItemsMenu()
        {
            InitializeComponent();
        }

        public UserControlItemsMenu(UsuarioBE usuario)
        {
            _controlador = new CtrlItemsMenu(usuario);

            InitializeComponent();
            ConfigurarGrid();
            CargarItems();
        }

        private void ConfigurarGrid()
        {
            gridItems.AutoGenerateColumns = false;
            gridItems.Columns.Clear();
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Id", DataPropertyName = "Id", Width = 60 });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNombre", HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 220 });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTipo", HeaderText = "Tipo", DataPropertyName = "Tipo", Width = 130 });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrecio", HeaderText = "Precio", DataPropertyName = "Precio", Width = 100 });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTiempo", HeaderText = "Min.", DataPropertyName = "TiempoPreparacion", Width = 80 });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPromocion", HeaderText = "Promoción", DataPropertyName = "Promocion", Width = 120 });
            gridItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDescripcion", HeaderText = "Descripcion", DataPropertyName = "Descripcion", Width = 420 });
        }

        private void CargarItems()
        {
            try
            {
                _items = _controlador.ObtenerTodos();
                gridItems.DataSource = _items.Select(i => new
                {
                    i.Id,
                    i.Nombre,
                    i.Tipo,
                    Precio = i.Precio.ToString("N2"),
                    i.TiempoPreparacion,
                    Promocion = i.Descuento?.EstaVigente(DateTime.Now) == true ? $"{i.Descuento.Valor:N0}%" : "Sin promoción",
                    i.Descripcion
                }).ToList();
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar menu", ex.Message);
            }
        }

        private void RegistrarItem()
        {
            try
            {
                _controlador.CrearItem(CrearItemDesdeCampos());
                MsgInfo("Exito", "Item registrado.");
                LimpiarCampos();
                CargarItems();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void ModificarItem()
        {
            if (_itemSeleccionado == null)
            {
                MsgError("Seleccion", "Seleccione un item.");
                return;
            }

            try
            {
                var item = CrearItemDesdeCampos();
                item.Id = _itemSeleccionado.Id;
                _controlador.ActualizarItem(item);
                MsgInfo("Exito", "Item modificado.");
                LimpiarCampos();
                CargarItems();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void EliminarItem()
        {
            if (_itemSeleccionado == null)
            {
                MsgError("Seleccion", "Seleccione un item.");
                return;
            }

            var resultado = MessageBox.Show(
                $"Eliminar el item '{_itemSeleccionado.Nombre}'?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes)
                return;

            try
            {
                _controlador.EliminarItem(_itemSeleccionado.Id);
                MsgInfo("Exito", "Item eliminado.");
                LimpiarCampos();
                CargarItems();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private ItemMenuBE CrearItemDesdeCampos()
        {
            return new ItemMenuBE
            {
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Tipo = txtTipo.Text.Trim(),
                Precio = (float)numPrecio.Value,
                TiempoPreparacion = (int)numTiempo.Value,
                Descuento = new DescuentoBE
                {
                    Id = _itemSeleccionado?.Descuento?.Id ?? 0,
                    Condicion = chkDescuentoActivo.Checked,
                    Valor = (float)numDescuento.Value
                }
            };
        }

        private void SeleccionarItem()
        {
            if (gridItems.CurrentRow == null || gridItems.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(gridItems.CurrentRow.Cells["colId"].Value);
            _itemSeleccionado = _items.FirstOrDefault(i => i.Id == id);
            if (_itemSeleccionado == null)
                return;

            txtNombre.Text = _itemSeleccionado.Nombre;
            txtTipo.Text = _itemSeleccionado.Tipo;
            txtDescripcion.Text = _itemSeleccionado.Descripcion;
            numPrecio.Value = (decimal)_itemSeleccionado.Precio;
            numTiempo.Value = _itemSeleccionado.TiempoPreparacion;
            chkDescuentoActivo.Checked = _itemSeleccionado.Descuento?.Condicion == true;
            numDescuento.Value = (decimal)(_itemSeleccionado.Descuento?.Valor ?? 0);
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTipo.Clear();
            txtDescripcion.Clear();
            numPrecio.Value = 0;
            numTiempo.Value = 10;
            chkDescuentoActivo.Checked = false;
            numDescuento.Value = 0;
            _itemSeleccionado = null;
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            RegistrarItem();
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            ModificarItem();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            EliminarItem();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void GridItems_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarItem();
        }
    }
}
