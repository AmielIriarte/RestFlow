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
            AjustarLayoutResponsive();
        }

        public UserControlRecetas(UsuarioBE usuario)
        {
            _controlador = new CtrlRecetas(usuario);

            InitializeComponent();
            ConfigurarGrids();
            AjustarLayoutResponsive();
            CargarCombos();
            CargarRecetas();
            RefrescarDetalle();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AjustarLayoutResponsive();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AjustarLayoutResponsive();
        }

        private void AjustarLayoutResponsive()
        {
            if (EnModoDisenio || gridDetalle == null || gridRecetas == null)
                return;

            lblNombreItem.SetBounds(20, 68, 350, lblNombreItem.Height);
            comboItemMenu.SetBounds(20, 92, 350, comboItemMenu.Height);
            lblInsumo.SetBounds(390, 68, 320, lblInsumo.Height);
            comboInsumo.SetBounds(390, 92, 320, comboInsumo.Height);
            lblCantidad.SetBounds(730, 68, 90, lblCantidad.Height);
            numCantidad.SetBounds(730, 92, 80, numCantidad.Height);
            btnAgregarDetalle.Location = new System.Drawing.Point(830, 86);
            btnQuitarDetalle.Location = new System.Drawing.Point(950, 86);

            lblDetalle.Location = new System.Drawing.Point(20, 136);
            gridDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gridDetalle.SetBounds(20, 160, Math.Max(500, Width - 40), 140);

            btnRegistrar.Location = new System.Drawing.Point(20, 314);
            btnModificar.Location = new System.Drawing.Point(130, 314);
            btnEliminar.Location = new System.Drawing.Point(240, 314);
            btnLimpiar.Location = new System.Drawing.Point(340, 314);
            lblRecetas.Location = new System.Drawing.Point(20, 366);
            gridRecetas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridRecetas.SetBounds(20, 390, Math.Max(500, Width - 40), Math.Max(220, Height - 410));
        }

        private void ConfigurarGrids()
        {
            gridRecetas.AutoGenerateColumns = false;
            gridRecetas.Columns.Clear();
            gridRecetas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Id", DataPropertyName = "Id", Width = 60 });
            gridRecetas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNombreItem", HeaderText = "Item", DataPropertyName = "NombreItem", Width = 260 });
            gridRecetas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colInsumos", HeaderText = "Insumos", DataPropertyName = "CantidadInsumos", Width = 90 });
            gridRecetas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colResumen", HeaderText = "Detalle", DataPropertyName = "Resumen", Width = 520 });

            gridDetalle.AutoGenerateColumns = false;
            gridDetalle.Columns.Clear();
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDetalleId", HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colInsumo", HeaderText = "Insumo", DataPropertyName = "Insumo", Width = 240 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCantidad", HeaderText = "Cantidad", DataPropertyName = "Cantidad", Width = 90 });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUnidad", HeaderText = "Unidad", DataPropertyName = "Unidad", Width = 90 });
        }

        private void CargarCombos()
        {
            _itemsMenu = _controlador.ObtenerItemsMenu();
            if (!_itemsMenu.Any())
                _itemsMenu.Add(new ItemMenuBE { Id = 0, Nombre = "Sin items cargados", Tipo = "N/A" });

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
                gridRecetas.DataSource = _recetas.Select(r => new
                {
                    r.Id,
                    r.NombreItem,
                    CantidadInsumos = r.Detalles?.Count ?? 0,
                    Resumen = ConstruirResumen(r)
                }).ToList();
            }
            catch (Exception ex)
            {
                MsgError("Error al cargar recetas", ex.Message);
            }
        }

        private void AgregarDetalle()
        {
            if (comboInsumo.SelectedItem is not InsumoBE insumo)
            {
                MsgError("Validación", "Seleccione un insumo.");
                return;
            }

            var cantidad = (int)numCantidad.Value;
            var existente = _detalleActual.FirstOrDefault(d => d.Insumo?.Id == insumo.Id);

            if (existente != null)
                existente.Cantidad += cantidad;
            else
                _detalleActual.Add(new DetalleRecetaBE { Id = _detalleActual.Count + 1, Insumo = insumo, Cantidad = cantidad });

            ReordenarDetalle();
            RefrescarDetalle();
        }

        private void QuitarDetalle()
        {
            if (gridDetalle.CurrentRow == null || gridDetalle.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(gridDetalle.CurrentRow.Cells["colDetalleId"].Value);
            _detalleActual.RemoveAll(d => d.Id == id);
            ReordenarDetalle();
            RefrescarDetalle();
        }

        private void RegistrarReceta()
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

        private void ModificarReceta()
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

        private void EliminarReceta()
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

        private RecetaBE ConstruirRecetaDesdeCampos()
        {
            if (comboItemMenu.SelectedItem is not ItemMenuBE item || item.Id <= 0)
                throw new InvalidOperationException("Seleccione un item del menu.");

            if (_detalleActual.Count == 0)
                throw new InvalidOperationException("Agregue al menos un insumo.");

            return new RecetaBE
            {
                ItemMenu = item,
                NombreItem = item.Nombre,
                Detalles = _detalleActual
                    .Select((d, index) => new DetalleRecetaBE
                    {
                        Id = index + 1,
                        Insumo = d.Insumo,
                        Cantidad = d.Cantidad
                    })
                    .ToList()
            };
        }

        private void SeleccionarReceta()
        {
            if (gridRecetas.CurrentRow == null || gridRecetas.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(gridRecetas.CurrentRow.Cells["colId"].Value);
            _recetaSeleccionada = _recetas.FirstOrDefault(r => r.Id == id);
            if (_recetaSeleccionada == null)
                return;

            SeleccionarItemReceta(_recetaSeleccionada);
            _detalleActual.Clear();
            _detalleActual.AddRange((_recetaSeleccionada.Detalles ?? new List<DetalleRecetaBE>())
                .Select((d, index) => new DetalleRecetaBE
                {
                    Id = index + 1,
                    Insumo = BuscarInsumoActual(d.Insumo),
                    Cantidad = d.Cantidad
                })
                .Where(d => d.Insumo != null));

            RefrescarDetalle();
        }

        private InsumoBE BuscarInsumoActual(InsumoBE insumo)
        {
            if (insumo == null)
                return null;

            return _insumos.FirstOrDefault(i => i.Id == insumo.Id)
                ?? _insumos.FirstOrDefault(i => string.Equals(i.Nombre, insumo.Nombre, StringComparison.OrdinalIgnoreCase));
        }

        private void RefrescarDetalle()
        {
            gridDetalle.DataSource = _detalleActual.Select(d => new
            {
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
                comboItemMenu.SelectedIndex = 0;
            numCantidad.Value = 1;
            _detalleActual.Clear();
            _recetaSeleccionada = null;
            RefrescarDetalle();
        }

        private static string ConstruirResumen(RecetaBE receta)
        {
            if (receta?.Detalles == null || receta.Detalles.Count == 0)
                return "Sin insumos";

            return string.Join(", ", receta.Detalles.Select(d =>
                $"{d.Cantidad} {d.Insumo?.UnidadMedida} {d.Insumo?.Nombre}".Trim()));
        }

        private void SeleccionarItemReceta(RecetaBE receta)
        {
            var item = receta.ItemMenu?.Id > 0
                ? _itemsMenu.FirstOrDefault(i => i.Id == receta.ItemMenu.Id)
                : _itemsMenu.FirstOrDefault(i => string.Equals(i.Nombre, receta.NombreItem, StringComparison.OrdinalIgnoreCase));

            if (item != null)
                comboItemMenu.SelectedItem = item;
        }

        private void BtnAgregarDetalle_Click(object sender, EventArgs e)
        {
            AgregarDetalle();
        }

        private void BtnQuitarDetalle_Click(object sender, EventArgs e)
        {
            QuitarDetalle();
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            RegistrarReceta();
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            ModificarReceta();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            EliminarReceta();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void GridRecetas_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarReceta();
        }
    }
}
