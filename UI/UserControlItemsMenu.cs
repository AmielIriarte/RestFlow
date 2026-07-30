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

            _controlador = new CtrlItemsMenu();
            CargarItems();
        }

        private void CargarItems()
        {
            try
            {
                _items = _controlador.ObtenerTodos();

                DGVItems.DataSource = _items.Select(i => new
                {
                    i.Id,
                    i.Nombre,
                    i.Categoria,
                    Precio = i.Precio.ToString("N2"),
                    i.TiempoPreparacion,
                    Promocion = (i.Descuento != null) ? $"{i.Descuento.Valor:N0}%" : "Sin promocion",
                    i.Descripcion
                }).ToList();
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar menu", ex.Message);
            }
        }

        private ItemMenuBE CrearItemDesdeCampos()
        {
            return new ItemMenuBE
            {
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Categoria = txtTipo.Text.Trim(),
                Precio = (float)numPrecio.Value,
                TiempoPreparacion = (int)numTiempo.Value,
                Descuento = new DescuentoBE
                {
                    Id = _itemSeleccionado?.Descuento?.Id ?? 0,
                    //Condicion = chkDescuentoActivo.Checked,
                    Valor = (float)numDescuento.Value
                }
            };
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTipo.Clear();
            txtDescripcion.Clear();
            numPrecio.Value = 0;
            numTiempo.Value = 10;
            numDescuento.Value = 0;
            _itemSeleccionado = null;
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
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

        private void BtnModificar_Click(object sender, EventArgs e)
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

        private void BtnEliminar_Click(object sender, EventArgs e)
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

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void GridItems_SelectionChanged(object sender, EventArgs e)
        {
            if (DGVItems.CurrentRow == null || DGVItems.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(DGVItems.CurrentRow.Cells["Id"].Value);
            _itemSeleccionado = _items.FirstOrDefault(i => i.Id == id);
            if (_itemSeleccionado == null)
                return;

            txtNombre.Text = _itemSeleccionado.Nombre;
            txtTipo.Text = _itemSeleccionado.Categoria;
            txtDescripcion.Text = _itemSeleccionado.Descripcion;
            numPrecio.Value = (decimal)_itemSeleccionado.Precio;
            numTiempo.Value = _itemSeleccionado.TiempoPreparacion;
            numDescuento.Value = (decimal)(_itemSeleccionado.Descuento?.Valor ?? 0);
        }
    }
}
