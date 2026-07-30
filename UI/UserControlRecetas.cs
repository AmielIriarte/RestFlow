using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlRecetas : RestFlowUserControl
    {
        private readonly CtrlRecetas _controlador;
        private List<RecetaBE> _recetas = new List<RecetaBE>();
        private List<InsumoBE> _insumos = new List<InsumoBE>();
        private List<ItemMenuBE> _itemsMenu = new List<ItemMenuBE>();
        private readonly List<DetalleRecetaBE> _detalleActual = new List<DetalleRecetaBE>();
        private RecetaBE _recetaSeleccionada;

        public UserControlRecetas()
        {
            InitializeComponent();

            _controlador = new CtrlRecetas();
            CargarComboBoxs();
            CargarRecetas();
            RecargarDetalle();
        }

        private void CargarComboBoxs()
        {
            _itemsMenu = _controlador.ObtenerItemsMenu();
            if (!_itemsMenu.Any())
            {
                _itemsMenu.Add(new ItemMenuBE { Id = 0, Nombre = "Sin items cargados", Categoria = "N/A" });
            }

            comboItemMenu.DataSource = null;
            comboItemMenu.DataSource = _itemsMenu;
            comboItemMenu.DisplayMember = "Nombre";
            comboItemMenu.ValueMember = "Id";

            _insumos = _controlador.ObtenerInsumos();
            comboInsumo.DataSource = null;
            comboInsumo.DataSource = _insumos;
            comboInsumo.DisplayMember = "Nombre";
            comboInsumo.ValueMember = "Id";
        }

        private void CargarRecetas()
        {
            try
            {
                _recetas = _controlador.ObtenerRecetas();
                DGVRecetas.DataSource = _recetas.Select(
                    r => new {
                        r.Id,
                        r.NombreItem,
                        CantidadInsumos = r.Detalles?.Count ?? 0,
                        Resumen = _controlador.ConstruirResumen(r)
                    }).ToList();

                DGVRecetas.Columns["NombreItem"].HeaderText = "Item";
                DGVRecetas.Columns["CantidadInsumos"].HeaderText = "Insumos";
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar recetas", ex.Message);
            }
        }

        private RecetaBE ConstruirRecetaDesdeCampos()
        {
            if (comboItemMenu.SelectedItem is not ItemMenuBE item || item.Id <= 0)
            {
                throw new InvalidOperationException("Seleccione un item del menu.");
            }

            if (_detalleActual.Count == 0)
            {
                throw new InvalidOperationException("Agregue al menos un insumo.");
            }

            return new RecetaBE
            {
                ItemMenu = item,
                NombreItem = item.Nombre,
                Detalles = _detalleActual.Select(
                    (d, index) => new DetalleRecetaBE {
                        Id = index + 1,
                        Insumo = d.Insumo,
                        Cantidad = d.Cantidad
                    }).ToList()
            };
        }

        /// <summary>
        /// Busca el insumo actual en la lista de insumos cargados, primero por Id y sino por 
        /// nombre (ignorando mayúsculas/minúsculas).
        /// </summary>
        /// <param name="insumo"></param>
        /// <returns></returns>
        private InsumoBE BuscarInsumoActual(InsumoBE insumo)
        {
            if (insumo == null) return null;

            return _insumos.FirstOrDefault(i => i.Id == insumo.Id)
                ?? _insumos.FirstOrDefault(i => string.Equals(i.Nombre, insumo.Nombre, StringComparison.OrdinalIgnoreCase));
        }

        private void RecargarDetalle()
        {
            DGVDetalle.DataSource = _detalleActual.Select(
                d => new {
                    d.Id,
                    Insumo = d.Insumo?.Nombre ?? "N/A",
                    d.Cantidad,
                    Unidad = d.Insumo?.UnidadMedida ?? string.Empty
                }).ToList();
        }

        private void ReordenarDetalle()
        {
            for (var i = 0; i < _detalleActual.Count; i++)
                _detalleActual[i].Id = i + 1;
        }

        private void LimpiarCampos()
        {
            if (comboItemMenu.Items.Count > 0)
            {
                comboItemMenu.SelectedIndex = 0;
            }
            numCantidad.Value = 1;
            _detalleActual.Clear();
            _recetaSeleccionada = null;
            RecargarDetalle();
        }

        private void SeleccionarItemReceta(RecetaBE receta)
        {
            ItemMenuBE item;
            // Si la receta tiene un ItemMenu con Id válido, lo busco por Id, sino, por nombre (ignora mayus/min).
            if (receta.ItemMenu?.Id > 0)
            {
                item = _itemsMenu.FirstOrDefault(i => i.Id == receta.ItemMenu.Id);
            } else
            {
                item = _itemsMenu.FirstOrDefault(i => string.Equals(i.Nombre, receta.NombreItem, StringComparison.OrdinalIgnoreCase));
            }

            if (item != null)
            {
                comboItemMenu.SelectedItem = item;
            }
        }

        private void BtnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (comboInsumo.SelectedItem is not InsumoBE insumo)
            {
                MsgError("Validación", "Seleccione un insumo.");
                return;
            }

            int cantidad = (int)numCantidad.Value;
            DetalleRecetaBE existente = _detalleActual.FirstOrDefault(d => d.Insumo?.Id == insumo.Id);

            if (existente != null)
            {
                existente.Cantidad += cantidad;
            }
            else
            {
                _detalleActual.Add(new DetalleRecetaBE { Id = _detalleActual.Count + 1, Insumo = insumo, Cantidad = cantidad });
            }

            ReordenarDetalle();
            RecargarDetalle();
        }

        private void BtnQuitarDetalle_Click(object sender, EventArgs e)
        {
            if (DGVDetalle.CurrentRow == null || DGVDetalle.CurrentRow.IsNewRow)
            {
                return;
            }

            var id = Convert.ToInt32(DGVDetalle.CurrentRow.Cells["Id"].Value);
            _detalleActual.RemoveAll(d => d.Id == id);
            ReordenarDetalle();
            RecargarDetalle();
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                var receta = ConstruirRecetaDesdeCampos();
                _controlador.CrearReceta(receta);
                MsgInfo("Éxito", "Receta registrada.");
                LimpiarCampos();
                CargarRecetas();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (_recetaSeleccionada == null)
            {
                MsgError("Selección", "Seleccione una receta.");
                return;
            }

            try
            {
                var receta = ConstruirRecetaDesdeCampos();
                receta.Id = _recetaSeleccionada.Id;
                _controlador.ActualizarReceta(receta);
                MsgInfo("Éxito", "Receta modificada.");
                LimpiarCampos();
                CargarRecetas();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (_recetaSeleccionada == null)
            {
                MsgError("Selección", "Seleccione una receta.");
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Eliminar la receta '{_recetaSeleccionada.NombreItem}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes)
                return;

            try
            {
                _controlador.EliminarReceta(_recetaSeleccionada.Id);
                MsgInfo("Éxito", "Receta eliminada.");
                LimpiarCampos();
                CargarRecetas();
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

        /// <summary>
        /// Evento que se dispara al seleccionar una receta en el DGV.
        /// Carga los detalles de la receta seleccionada en la lista de detalles actual y actualiza la vista del detalle
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GridRecetas_SelectionChanged(object sender, EventArgs e)
        {
            if (DGVRecetas.CurrentRow == null || DGVRecetas.CurrentRow.IsNewRow)
            {
                return;
            }

            var id = Convert.ToInt32(DGVRecetas.CurrentRow.Cells["Id"].Value);
            // Busco la receta seleccionada por Id en la lista de recetas cargadas
            _recetaSeleccionada = _recetas.FirstOrDefault(r => r.Id == id);
            if (_recetaSeleccionada == null)
                return;
            
            // Selecciono el item del menu correspondiente a la receta seleccionada
            SeleccionarItemReceta(_recetaSeleccionada);

            // Cargo los detalles de la receta seleccionada en la lista de detalles actual
            _detalleActual.Clear();
            List<DetalleRecetaBE> detallesReceta = _recetaSeleccionada.Detalles ?? new List<DetalleRecetaBE>();
            _detalleActual.AddRange(detallesReceta.Select(
                (d, index) => new DetalleRecetaBE
                {
                    Id = index + 1,
                    Insumo = BuscarInsumoActual(d.Insumo),
                    Cantidad = d.Cantidad
                }).Where(d => d.Insumo != null));

            RecargarDetalle();
        }
    }
}
