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
    /// Clase base para todos los UserControl de la aplicación
    /// </summary>
    public class RestFlowUserControl : UserControl
    {
        private const int MargenVisual = 20;
        private const int SeparacionBotones = 10;
        private static readonly ConditionalWeakTable<DataGridView, EstadoOrdenGrilla> OrdenesGrilla =
            new ConditionalWeakTable<DataGridView, EstadoOrdenGrilla>();

        protected virtual bool AplicarLayoutResponsivoEnRuntime => true;
        protected virtual bool AjustarLabelsEnRuntime => true;
        protected virtual bool PreservarLayoutDelDesigner => false;
        protected virtual bool HabilitarScrollAutomatico => false;
        protected virtual bool PermitirScrollHorizontal => true;
        protected virtual bool PermitirScrollVertical => true;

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
            ConfigurarScroll();
            AplicarEstilos(Controls, PreservarLayoutDelDesigner);

            if (AplicarLayoutResponsivoEnRuntime)
                AplicarLayoutResponsivo();

            if (AjustarLabelsEnRuntime)
                AjustarLabelsParaLectura(Controls);

            ActualizarAreaScrollable();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);

            if (IsHandleCreated && !EnModoDisenio)
            {
                if (AplicarLayoutResponsivoEnRuntime)
                    AplicarLayoutResponsivo();

                if (AjustarLabelsEnRuntime)
                    AjustarLabelsParaLectura(Controls);

                ActualizarAreaScrollable();
            }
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

        public static void MsgWarning(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Aplico permisos 
        /// </summary>
        /// <param name="permitido"></param>
        /// <param name="controles"></param>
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

        private void AplicarLayoutResponsivo()
        {
            if (EnModoDisenio)
                return;

            SuspendLayout();
            AjustarControlesAlAncho(Controls);
            AcomodarBotonesEnContenedor(this);
            AcomodarBotones(Controls);
            ResumeLayout(false);
        }

        private void ConfigurarScroll()
        {
            AutoScroll = HabilitarScrollAutomatico;

            if (!AutoScroll)
            {
                AutoScrollMinSize = Size.Empty;
                return;
            }

            HorizontalScroll.Enabled = PermitirScrollHorizontal;
            VerticalScroll.Enabled = PermitirScrollVertical;
        }

        private void ActualizarAreaScrollable()
        {
            if (EnModoDisenio || !HabilitarScrollAutomatico)
                return;

            var tamanoContenido = ObtenerTamanoContenido();
            var anchoMinimo = PermitirScrollHorizontal
                ? Math.Max(0, tamanoContenido.Width + MargenVisual)
                : 0;
            var altoMinimo = PermitirScrollVertical
                ? Math.Max(0, tamanoContenido.Height + MargenVisual)
                : 0;

            AutoScrollMinSize = new Size(anchoMinimo, altoMinimo);
        }

        private Size ObtenerTamanoContenido()
        {
            var maxRight = 0;
            var maxBottom = 0;
            AcumularLimitesControles(this, this, ref maxRight, ref maxBottom);
            return new Size(maxRight, maxBottom);
        }

        private static void AcumularLimitesControles(Control contenedor, Control referencia, ref int maxRight, ref int maxBottom)
        {
            foreach (Control control in contenedor.Controls)
            {
                if (!control.Visible)
                    continue;

                var rectangulo = referencia.RectangleToClient(control.Parent.RectangleToScreen(control.Bounds));
                maxRight = Math.Max(maxRight, rectangulo.Right);
                maxBottom = Math.Max(maxBottom, rectangulo.Bottom);

                if (control.HasChildren)
                    AcumularLimitesControles(control, referencia, ref maxRight, ref maxBottom);
            }
        }

        private void AjustarControlesAlAncho(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                AjustarControlAlAncho(control);

                if (control.HasChildren)
                    AjustarControlesAlAncho(control.Controls);
            }
        }

        private void AjustarControlAlAncho(Control control)
        {
            if (control.Parent == null)
                return;

            if (TieneTag(control, "SkipResponsive"))
                return;

            var anchoObjetivo = ObtenerAnchoConMargenSimetrico(control);
            var margenDerecho = control.Parent.ClientSize.Width - control.Right;
            var margenInferior = control.Parent.ClientSize.Height - control.Bottom;
            var puedeExpandir = margenDerecho > 24 && !TieneControlALaDerecha(control);
            var debeAjustarAncho = anchoObjetivo > 0 && (control.Width > anchoObjetivo || puedeExpandir);
            var puedeExpandirVertical = margenInferior > 32 && !TieneControlDebajo(control);

            if (control is DataGridView)
            {
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

                if (debeAjustarAncho)
                    control.Width = Math.Max(120, anchoObjetivo);

                if (puedeExpandirVertical && control.Height >= 140)
                    control.Height = Math.Max(control.Height, control.Parent.ClientSize.Height - control.Top - MargenVisual);

                return;
            }

            if (control is GroupBox || control is Panel)
            {
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                if (control.Height >= 220 && !TieneTag(control, "FixedHeight"))
                    control.Anchor |= AnchorStyles.Bottom;

                if (debeAjustarAncho)
                    control.Width = Math.Max(160, anchoObjetivo);
            }
        }

        private static int ObtenerAnchoConMargenSimetrico(Control control)
        {
            if (control.Parent == null)
                return 0;

            var margenDerecho = Math.Max(MargenVisual, control.Left);
            return control.Parent.ClientSize.Width - control.Left - margenDerecho;
        }

        private static bool TieneControlALaDerecha(Control control)
        {
            foreach (Control otro in control.Parent.Controls)
            {
                if (otro == control || !otro.Visible)
                    continue;

                var comparteBandaVertical = otro.Top < control.Bottom && otro.Bottom > control.Top;
                var estaALaDerecha = otro.Left >= control.Right - 8;

                if (comparteBandaVertical && estaALaDerecha)
                    return true;
            }

            return false;
        }

        private static bool TieneControlDebajo(Control control)
        {
            foreach (Control otro in control.Parent.Controls)
            {
                if (otro == control || !otro.Visible)
                    continue;

                var comparteBandaHorizontal = otro.Left < control.Right && otro.Right > control.Left;
                var estaDebajo = otro.Top >= control.Bottom - 8;

                if (comparteBandaHorizontal && estaDebajo)
                    return true;
            }

            return false;
        }

        public static void AplicarEstilos(Control.ControlCollection controles)
        {
            AplicarEstilos(controles, false);
        }

        private static void AplicarEstilos(Control.ControlCollection controles, bool preservarLayoutDelDesigner)
        {
            foreach (Control control in controles)
            {
                AplicarEstilo(control, preservarLayoutDelDesigner);

                if (control.HasChildren)
                    AplicarEstilos(control.Controls, preservarLayoutDelDesigner);
            }
        }

        private static void AplicarEstilo(Control control, bool preservarLayoutDelDesigner)
        {
            AplicarFuente(control);

            switch (control)
            {
                case DataGridView dgv:
                    ConfigurarGrilla(dgv);
                    break;
                case MaterialButton button:
                    ConfigurarBoton(button, preservarLayoutDelDesigner);
                    break;
                case MaterialComboBox combo:
                    combo.Font = RestFlowTheme.FontControl;
                    combo.UseTallSize = false;
                    break;
                case ComboBox combo:
                    ConfigurarComboNativo(combo, preservarLayoutDelDesigner);
                    break;
                case MaterialLabel label:
                    ConfigurarLabel(label, preservarLayoutDelDesigner);
                    break;
                case TextBoxBase textBox:
                    ConfigurarTextBox(textBox, preservarLayoutDelDesigner);
                    break;
                case MaterialCheckbox check:
                    check.Ripple = true;
                    break;
                case TreeView treeView:
                    ConfigurarTreeView(treeView);
                    break;
                case NumericUpDown numeric:
                    ConfigurarNumeric(numeric, preservarLayoutDelDesigner);
                    break;
                case DateTimePicker datePicker:
                    ConfigurarDateTime(datePicker, preservarLayoutDelDesigner);
                    break;
            }
        }

        private static void AplicarFuente(Control control)
        {
            control.Font = ObtenerFuente(control);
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

        private static void ConfigurarBoton(MaterialButton button, bool preservarLayoutDelDesigner)
        {
            button.Font = RestFlowTheme.FontControl;
            button.Density = RestFlowTheme.ButtonDensity;

            if (!preservarLayoutDelDesigner)
                button.Margin = new Padding(SeparacionBotones / 2, 6, SeparacionBotones / 2, 6);
        }

        private static void ConfigurarComboNativo(ComboBox combo, bool preservarLayoutDelDesigner)
        {
            combo.Font = RestFlowTheme.FontControl;
            combo.BackColor = RestFlowTheme.BackColorInput;
            combo.ForeColor = RestFlowTheme.ColorTexto;
            combo.FlatStyle = FlatStyle.Flat;
            combo.IntegralHeight = false;

            if (!preservarLayoutDelDesigner)
            {
                combo.ItemHeight = Math.Max(1, RestFlowTheme.InputHeight - 6);
                AplicarAltoInput(combo);
            }
        }

        private static void ConfigurarTextBox(TextBoxBase textBox, bool preservarLayoutDelDesigner)
        {
            textBox.Font = RestFlowTheme.FontControl;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = RestFlowTheme.BackColorInput;
            textBox.ForeColor = RestFlowTheme.ColorTexto;

            if (!preservarLayoutDelDesigner)
                textBox.Margin = new Padding(3, 4, 3, 4);

            if (!preservarLayoutDelDesigner && !textBox.Multiline)
                AplicarAltoInput(textBox);
        }

        private static void ConfigurarLabel(MaterialLabel label, bool preservarLayoutDelDesigner)
        {
            label.Font = ObtenerFuente(label);

            if (!preservarLayoutDelDesigner && !TieneTag(label, "PreserveLayout"))
                label.AutoSize = true;

            if (TieneTag(label, "WelcomeName"))
                label.ForeColor = RestFlowTheme.TextColorRemarcado;
            else if (TieneTag(label, "WelcomeText"))
                label.ForeColor = RestFlowTheme.MutedTextColor;

            if (!preservarLayoutDelDesigner && !TieneTag(label, "PreserveLayout"))
                AjustarLabelParaLectura(label);
        }

        private static void ConfigurarTreeView(TreeView treeView)
        {
            treeView.Font = RestFlowTheme.FontControl;
            treeView.ForeColor = RestFlowTheme.ColorTexto;
        }

        private static void ConfigurarNumeric(NumericUpDown numeric, bool preservarLayoutDelDesigner)
        {
            numeric.Font = RestFlowTheme.FontControl;
            numeric.BorderStyle = BorderStyle.FixedSingle;
            numeric.BackColor = RestFlowTheme.BackColorInput;
            numeric.ForeColor = RestFlowTheme.ColorTexto;

            if (!preservarLayoutDelDesigner)
            {
                numeric.Margin = new Padding(3, 4, 3, 4);
                AplicarAltoInput(numeric);
            }
        }

        private static void ConfigurarDateTime(DateTimePicker datePicker, bool preservarLayoutDelDesigner)
        {
            datePicker.Font = RestFlowTheme.FontControl;
            datePicker.BackColor = RestFlowTheme.BackColorInput;
            datePicker.ForeColor = RestFlowTheme.ColorTexto;
            datePicker.CalendarForeColor = RestFlowTheme.ColorTexto;
            datePicker.CalendarTitleBackColor = RestFlowTheme.BackColorDGVHeader;
            datePicker.CalendarTitleForeColor = Color.White;

            if (!preservarLayoutDelDesigner)
            {
                datePicker.Margin = new Padding(3, 4, 3, 4);
                AplicarAltoInput(datePicker);
            }
        }

        private static void AplicarAltoInput(Control control)
        {
            //return;
            control.MinimumSize = new Size(control.MinimumSize.Width, RestFlowTheme.InputHeight);
            control.Height = RestFlowTheme.InputHeight;
        }

        internal static void ConfigurarGrilla(DataGridView dgv)
        {
            dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            dgv.DataBindingComplete += Dgv_DataBindingComplete;
            dgv.ColumnHeaderMouseClick -= Dgv_ColumnHeaderMouseClick;
            dgv.ColumnHeaderMouseClick += Dgv_ColumnHeaderMouseClick;

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.ScrollBars = ScrollBars.Both;
            dgv.RowHeadersVisible = false;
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

        private static void Dgv_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (sender is not DataGridView dgv || e.ColumnIndex < 0 || e.ColumnIndex >= dgv.Columns.Count)
                return;

            var columna = dgv.Columns[e.ColumnIndex];
            if (columna.SortMode == DataGridViewColumnSortMode.NotSortable)
                return;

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
            var columnaActual = dgv.Columns.Cast<DataGridViewColumn>()
                .FirstOrDefault(c => ObtenerClaveColumna(c) == claveColumna);
            if (columnaActual != null)
            {
                columnaActual.HeaderCell.SortGlyphDirection = direccion == ListSortDirection.Ascending
                    ? SortOrder.Ascending
                    : SortOrder.Descending;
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

        private sealed class EstadoOrdenGrilla
        {
            public string ClaveColumna { get; set; }
            public ListSortDirection Direccion { get; set; } = ListSortDirection.Ascending;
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

        private static void AcomodarBotones(Control.ControlCollection controles)
        {
            foreach (Control contenedor in controles)
            {
                AcomodarBotonesEnContenedor(contenedor);

                if (contenedor.HasChildren)
                    AcomodarBotones(contenedor.Controls);
            }
        }

        private static void AcomodarBotonesEnContenedor(Control contenedor)
        {
            var botones = contenedor.Controls
                .Cast<Control>()
                .Where(c => c.Visible && EsBoton(c) && c.Width > 0 && c.Height > 0)
                .OrderBy(c => c.Top)
                .ThenBy(c => c.Left)
                .ToList();

            while (botones.Count > 0)
            {
                var fila = botones
                    .Where(b => Math.Abs(b.Top - botones[0].Top) <= 10)
                    .OrderBy(b => b.Left)
                    .ToList();

                SepararFilaBotones(fila, contenedor.ClientSize.Width);

                foreach (var boton in fila)
                    botones.Remove(boton);
            }
        }

        private static void SepararFilaBotones(System.Collections.Generic.IReadOnlyList<Control> botones, int anchoContenedor)
        {
            if (botones.Count < 2)
                return;

            for (var i = 1; i < botones.Count; i++)
            {
                var anterior = botones[i - 1];
                var actual = botones[i];
                var izquierdaMinima = anterior.Right + SeparacionBotones;

                if (actual.Left < izquierdaMinima)
                    actual.Left = izquierdaMinima;
            }

            var margenDerecho = Math.Max(MargenVisual, botones[0].Left);
            var exceso = botones[botones.Count - 1].Right - (anchoContenedor - margenDerecho);
            if (exceso <= 0)
                return;

            var movimiento = Math.Min(exceso, Math.Max(0, botones[0].Left - MargenVisual));
            foreach (var boton in botones)
                boton.Left -= movimiento;
        }

        private static bool EsBoton(Control control)
        {
            return control is Button || control is MaterialButton;
        }
    }
}
