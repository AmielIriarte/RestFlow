using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace UI
{
    /// <summary>
    /// Clase base comun para los UserControl de la aplicacion.
    /// Aplica estilos, ayuda con permisos y conserva utilidades compartidas de grillas.
    /// </summary>
    public class RestFlowUserControl : UserControl
    {
        private static readonly ConditionalWeakTable<DataGridView, EstadoOrdenGrilla> OrdenesGrilla =
            new ConditionalWeakTable<DataGridView, EstadoOrdenGrilla>();

        protected virtual bool AjustarLabelsEnRuntime => true;
        protected virtual bool PreservarLayoutDelDesigner => false;
        protected virtual bool HabilitarScrollAutomatico => false;

        protected bool EnModoDisenio
        {
            get
            {
                return DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            BackColor = RestFlowTheme.FormBackColor;
            AutoScroll = HabilitarScrollAutomatico;
            AplicarEstilos(Controls);

            if (AjustarLabelsEnRuntime)
                AjustarLabelsParaLectura(Controls);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);

            if (IsHandleCreated && !EnModoDisenio && AjustarLabelsEnRuntime)
                AjustarLabelsParaLectura(Controls);
        }

        protected void CerrarVista()
        {
            if (Parent == null)
            {
                Visible = false;
                return;
            }

            Parent.Controls.Remove(this);
            Dispose();
        }

        public static void ConfigurarFormulario(MaterialForm form)
        {
            var skinManager = MaterialSkinManager.Instance;
            skinManager.AddFormToManage(form);
            skinManager.Theme = RestFlowTheme.Tema;
            skinManager.ColorScheme = RestFlowTheme.ColorScheme;
            form.ShowIcon = false;
        }

        public static void AplicarEstilosFormulario(MaterialForm form)
        {
            form.BackColor = RestFlowTheme.FormBackColor;
            AplicarEstilos(form.Controls);
            AjustarLabelsParaLectura(form.Controls);
        }

        public static void MsgError(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void MsgInfo(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void MsgAlerta(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected void AplicarPermisoAccion(bool permitido, params Control[] controles)
        {
            foreach (var control in controles.Where(c => c != null))
                control.Enabled = permitido;
        }

        protected void AplicarPermisoEdicion(bool permitido, params Control[] controles)
        {
            foreach (var control in controles.Where(c => c != null))
            {
                switch (control)
                {
                    case TextBoxBase textBox:
                        textBox.ReadOnly = !permitido;
                        break;
                    case ComboBox comboBox:
                        comboBox.Enabled = permitido;
                        break;
                    case NumericUpDown numeric:
                        numeric.Enabled = permitido;
                        break;
                    case DateTimePicker datePicker:
                        datePicker.Enabled = permitido;
                        break;
                    default:
                        control.Enabled = permitido;
                        break;
                }
            }
        }

        private static void AplicarEstilos(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                control.Font = ObtenerFuente(control);

                switch (control)
                {
                    case DataGridView dgv:
                        ConfigurarGrilla(dgv);
                        break;
                    case MaterialButton button:
                        ConfigurarBoton(button);
                        break;
                    case MaterialComboBox combo:
                        combo.UseTallSize = false;
                        break;
                    case ComboBox combo:
                        //ConfigurarComboNativo(combo);
                        break;
                    case MaterialLabel label:
                        ConfigurarLabel(label);
                        break;
                    case TextBoxBase textBox:
                        ConfigurarTextBox(textBox);
                        break;
                    case MaterialCheckbox check:
                        check.Ripple = true;
                        break;
                    case TreeView treeView:
                        ConfigurarTreeView(treeView);
                        break;
                    case NumericUpDown numeric:
                        ConfigurarNumeric(numeric);
                        break;
                    case DateTimePicker datePicker:
                        ConfigurarDateTime(datePicker);
                        break;
                }

                if (control.HasChildren)
                    AplicarEstilos(control.Controls);
            }
        }

        private static bool EsTituloPrincipal(Control control)
        {
            var nombre = control.Name ?? string.Empty;
            return nombre.IndexOf("Titulo", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static Font ObtenerFuente(Control control)
        {
            if (TieneTag(control, "WelcomeName"))
                return RestFlowTheme.NameFontBienvenida;

            if (TieneTag(control, "WelcomeText"))
                return RestFlowTheme.TextFontBienvenida;

            return EsTituloPrincipal(control)
                ? RestFlowTheme.FontTitulo
                : RestFlowTheme.FontControl;
        }

        private static bool TieneTag(Control control, string valor)
        {
            return string.Equals(control.Tag as string, valor, StringComparison.OrdinalIgnoreCase);
        }

        private static void ConfigurarBoton(MaterialButton button)
        {
            button.Font = RestFlowTheme.FontControl;
            button.Density = RestFlowTheme.ButtonDensity;
        }

        private static void ConfigurarTextBox(TextBoxBase textBox)
        {
            textBox.Font = RestFlowTheme.FontControl;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = RestFlowTheme.BackColorInput;
            textBox.ForeColor = RestFlowTheme.ColorTexto;
        }

        private static void ConfigurarLabel(MaterialLabel label)
        {
            label.Font = ObtenerFuente(label);

            if (TieneTag(label, "WelcomeName"))
                label.ForeColor = RestFlowTheme.TextColorRemarcado;
            else if (TieneTag(label, "WelcomeText"))
                label.ForeColor = RestFlowTheme.MutedTextColor;
        }

        private static void ConfigurarTreeView(TreeView treeView)
        {
            treeView.Font = RestFlowTheme.FontControl;
            treeView.ForeColor = RestFlowTheme.ColorTexto;
        }

        private static void ConfigurarNumeric(NumericUpDown numeric)
        {
            numeric.Font = RestFlowTheme.FontControl;
            numeric.BorderStyle = BorderStyle.FixedSingle;
            numeric.BackColor = RestFlowTheme.BackColorInput;
            numeric.ForeColor = RestFlowTheme.ColorTexto;
        }

        private static void ConfigurarDateTime(DateTimePicker datePicker)
        {
            datePicker.Font = RestFlowTheme.FontControl;
            datePicker.BackColor = RestFlowTheme.BackColorInput;
            datePicker.ForeColor = RestFlowTheme.ColorTexto;
            datePicker.CalendarForeColor = RestFlowTheme.ColorTexto;
            datePicker.CalendarTitleBackColor = RestFlowTheme.BackColorDGVHeader;
            datePicker.CalendarTitleForeColor = Color.White;
        }

        internal static void ConfigurarGrilla(DataGridView dgv)
        {
            // Configuro eventos para mantener el orden de las columnas al cambiar el DataSource
            dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            dgv.DataBindingComplete += Dgv_DataBindingComplete;
            dgv.ColumnHeaderMouseClick -= Dgv_ColumnHeaderMouseClick;
            dgv.ColumnHeaderMouseClick += Dgv_ColumnHeaderMouseClick;

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // Solo una selección
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            // Permitir scroll horizontal y vertical
            dgv.ScrollBars = ScrollBars.Both;
            // No mostrar encabezado de fila
            dgv.RowHeadersVisible = false;
            // No permitir redimensionar filas, pero sí columnas
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = true;

            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.LightGray;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = RestFlowTheme.BackColorDGVHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = RestFlowTheme.BackColorDGVHeader;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = RestFlowTheme.FontDGVHeader;
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgv.ColumnHeadersHeight = 30;
            dgv.Font = RestFlowTheme.FontControl;
            dgv.DefaultCellStyle.Font = RestFlowTheme.FontControl;
            dgv.RowsDefaultCellStyle.Font = RestFlowTheme.FontControl;
            dgv.AlternatingRowsDefaultCellStyle.Font = RestFlowTheme.FontControl;
            dgv.DefaultCellStyle.ForeColor = RestFlowTheme.ColorTexto;
            dgv.DefaultCellStyle.SelectionBackColor = RestFlowTheme.GridSelectionBackColor;
            dgv.DefaultCellStyle.SelectionForeColor = RestFlowTheme.ColorTexto;
            dgv.GridColor = Color.LightGray;
            dgv.EditMode = string.Equals(dgv.Tag?.ToString(), "Editable", StringComparison.OrdinalIgnoreCase)
                ? DataGridViewEditMode.EditOnEnter
                : DataGridViewEditMode.EditProgrammatically;

            // Configuro las columnas para que tengan un ancho mínimo
            foreach (DataGridViewColumn columna in dgv.Columns)
            {
                columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                columna.MinimumWidth = 60;
                columna.Resizable = DataGridViewTriState.True;
                columna.SortMode = columna is DataGridViewButtonColumn || columna is DataGridViewImageColumn
                    ? DataGridViewColumnSortMode.NotSortable
                    : DataGridViewColumnSortMode.Programmatic;
                columna.HeaderCell.Style.BackColor = RestFlowTheme.BackColorDGVHeader;
                columna.HeaderCell.Style.ForeColor = Color.White;
                columna.HeaderCell.Style.SelectionBackColor = RestFlowTheme.BackColorDGVHeader;
                columna.HeaderCell.Style.SelectionForeColor = Color.White;
                columna.HeaderCell.Style.Font = RestFlowTheme.FontDGVHeader;
                columna.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            }

            AjustarColumnasAlContenido(dgv);
        }

        private static void AjustarColumnasAlContenido(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0)
                return;

            dgv.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            foreach (DataGridViewColumn columna in dgv.Columns)
            {
                columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                columna.Width = Math.Max(columna.MinimumWidth, columna.Width);
                columna.Resizable = DataGridViewTriState.True;
            }
        }

        private static void Dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (sender is DataGridView dgv)
                ConfigurarGrilla(dgv);
        }

        /// <summary>
        /// Maneja el evento de click en el encabezado de columna para ordenar la grilla, alternando entre ascendente y descendente.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private static void Dgv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (sender is not DataGridView dgv || e.ColumnIndex < 0 || e.ColumnIndex >= dgv.Columns.Count)
                return;

            // Si la columna no es ordenable, no hago nada
            var columna = dgv.Columns[e.ColumnIndex];
            if (columna.SortMode == DataGridViewColumnSortMode.NotSortable)
                return;

            // Obtengo el estado de orden actual de la grilla y determino la dirección de ordenamiento
            var estado = OrdenesGrilla.GetOrCreateValue(dgv);
            var claveColumna = ObtenerClaveColumna(columna);
            var direccion = estado.ClaveColumna == claveColumna
                && estado.Direccion == ListSortDirection.Ascending
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;

            OrdenarGrilla(dgv, columna, direccion);
            estado.ClaveColumna = claveColumna;
            estado.Direccion = direccion;
        }

        internal static void ReaplicarOrden(DataGridView dgv)
        {
            if (!OrdenesGrilla.TryGetValue(dgv, out var estado)
                || string.IsNullOrWhiteSpace(estado.ClaveColumna))
                return;

            var columna = dgv.Columns.Cast<DataGridViewColumn>()
                .FirstOrDefault(c => ObtenerClaveColumna(c) == estado.ClaveColumna);
            if (columna != null)
                OrdenarGrilla(dgv, columna, estado.Direccion);
        }

        /// <summary>
        /// Ordeno la grilla por la columna especificada y en la dirección definida, manteniendo el ancho de las columnas
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="columna"></param>
        /// <param name="direccion"></param>
        private static void OrdenarGrilla(DataGridView dgv, DataGridViewColumn columna, ListSortDirection direccion)
        {
            var anchos = dgv.Columns.Cast<DataGridViewColumn>()
                .Select(c => c.Width)
                .ToArray();

            if (dgv.DataSource == null)
            {
                dgv.Sort(columna, direccion);
            }
            else
            {
                var bindingSource = dgv.DataSource as BindingSource;
                IEnumerable origen = bindingSource != null
                    ? bindingSource.List
                    : dgv.DataSource as IEnumerable;
                if (origen == null)
                    return;

                var elementos = origen.Cast<object>().ToList();
                if (elementos.Count > 0)
                {
                    var propiedad = TypeDescriptor.GetProperties(elementos[0])
                        .Find(columna.DataPropertyName, true);
                    if (propiedad == null)
                        return;

                    elementos.Sort((izquierda, derecha) =>
                    {
                        var valorIzquierdo = propiedad.GetValue(izquierda);
                        var valorDerecho = propiedad.GetValue(derecha);
                        return direccion == ListSortDirection.Ascending
                            ? CompararValores(valorIzquierdo, valorDerecho)
                            : CompararValores(valorDerecho, valorIzquierdo);
                    });

                    var listaOrdenada = CrearListaTipada(elementos[0].GetType(), elementos);
                    if (bindingSource != null)
                        bindingSource.DataSource = listaOrdenada;
                    else
                        dgv.DataSource = listaOrdenada;
                }
            }

            for (var indice = 0; indice < dgv.Columns.Count && indice < anchos.Length; indice++)
                dgv.Columns[indice].Width = anchos[indice];

            foreach (DataGridViewColumn otraColumna in dgv.Columns)
                otraColumna.HeaderCell.SortGlyphDirection = SortOrder.None;

            var claveColumna = ObtenerClaveColumna(columna);
            var columnaActual = dgv.Columns.Cast<DataGridViewColumn>().FirstOrDefault(
                c => ObtenerClaveColumna(c) == claveColumna);

            if (columnaActual != null)
            {
                if (direccion == ListSortDirection.Ascending)
                {
                    columnaActual.HeaderCell.SortGlyphDirection = SortOrder.Ascending;
                }
                else
                {
                    columnaActual.HeaderCell.SortGlyphDirection = SortOrder.Descending;
                }
            }
        }

        private static string ObtenerClaveColumna(DataGridViewColumn columna)
        {
            return $"{columna.Index}|{columna.Name}|{columna.DataPropertyName}";
        }

        private static IList CrearListaTipada(Type tipoElemento, IEnumerable<object> elementos)
        {
            var lista = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(tipoElemento));
            foreach (var elemento in elementos)
                lista.Add(elemento);
            return lista;
        }

        private static int CompararValores(object izquierda, object derecha)
        {
            if (ReferenceEquals(izquierda, derecha))
                return 0;
            if (izquierda == null)
                return -1;
            if (derecha == null)
                return 1;
            if (izquierda is string textoIzquierda && derecha is string textoDerecha)
                return string.Compare(textoIzquierda, textoDerecha, StringComparison.CurrentCultureIgnoreCase);
            if (izquierda is IComparable comparable)
            {
                try
                {
                    return comparable.CompareTo(derecha);
                }
                catch (ArgumentException)
                {
                    // Se comparan como texto cuando las implementaciones no son compatibles.
                }
            }

            return string.Compare(
                izquierda.ToString(),
                derecha.ToString(),
                StringComparison.CurrentCultureIgnoreCase);
        }

        public static void AjustarLabelsParaLectura(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                if (control is MaterialLabel label)
                    AjustarLabelParaLectura(label);

                if (control.HasChildren)
                    AjustarLabelsParaLectura(control.Controls);
            }
        }

        private static void AjustarLabelParaLectura(MaterialLabel label)
        {
            if (label.Parent == null)
                return;

            if (TieneTag(label, "PreserveLayout"))
                return;

            var anchoDisponible = Math.Max(80, label.Parent.ClientSize.Width - label.Left - 12);
            label.MaximumSize = new Size(anchoDisponible, 0);
            ReducirLabelSiHayControlALaDerecha(label);
            label.BringToFront();
        }

        private static void ReducirLabelSiHayControlALaDerecha(MaterialLabel label)
        {
            if (label.Parent == null || !label.AutoSize)
                return;

            var controlDerecha = label.Parent.Controls
                .Cast<Control>()
                .Where(c => c != label && c.Visible && EsControlVisualPrincipal(c))
                .Where(c => c.Left > label.Left && c.Top < label.Bottom && c.Bottom > label.Top)
                .OrderBy(c => c.Left)
                .FirstOrDefault();

            if (controlDerecha == null)
                return;

            var anchoSeguro = controlDerecha.Left - label.Left - 8;
            if (anchoSeguro >= 60 && label.Right > controlDerecha.Left - 6)
                label.MaximumSize = new Size(anchoSeguro, 0);
        }

        private static bool EsControlVisualPrincipal(Control control)
        {
            return control is TextBoxBase
                || control is ComboBox
                || control is MaterialComboBox
                || control is NumericUpDown
                || control is DateTimePicker
                || control is Button
                || control is MaterialButton
                || control is DataGridView
                || control is TabControl
                || control is TreeView
                || control is CheckedListBox
                || control is ListBox;
        }

        private sealed class EstadoOrdenGrilla
        {
            public string ClaveColumna { get; set; }
            public ListSortDirection Direccion { get; set; } = ListSortDirection.Ascending;
        }
    }
}
