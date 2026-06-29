using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public class FormUtils : MaterialForm
    {
        private readonly MaterialSkinManager skinManager;

        public FormUtils()
        {
            skinManager = MaterialSkinManager.Instance;
            skinManager.AddFormToManage(this);
            skinManager.Theme = RestFlowTheme.Theme;
            skinManager.ColorScheme = RestFlowTheme.ColorScheme;
            ShowIcon = false;
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            if (!TopLevel)
            {
                ControlBox = false;
                MinimizeBox = false;
                MaximizeBox = false;
                ShowIcon = false;
                ShowInTaskbar = false;
                Sizable = false;
                FormBorderStyle = FormBorderStyle.None;
                Padding = Padding.Empty;
                Dock = DockStyle.Fill;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            BackColor = RestFlowTheme.FormBackColor;
            AplicarEstilos(this.Controls);
        }

        public static void AplicarEstilos(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                AplicarEstilo(control);

                if (control.HasChildren)
                    AplicarEstilos(control.Controls);
            }
        }

        private static void AplicarEstilo(Control control)
        {
            AplicarFuente(control);

            switch (control)
            {
                case DataGridView dgv:
                    ConfigurarGrilla(dgv);
                    break;
                case MaterialButton button:
                    ConfigurarBoton(button);
                    break;
                case MaterialComboBox combo:
                    ConfigurarCombo(combo);
                    break;
                case MaterialLabel label:
                    ConfigurarLabel(label);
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
                return RestFlowTheme.WelcomeNameFont;

            if (TieneTag(control, "WelcomeText"))
                return RestFlowTheme.WelcomeTextFont;

            return EsTituloPrincipal(control)
                ? RestFlowTheme.TitleFont
                : RestFlowTheme.ControlFont;
        }

        private static bool TieneTag(Control control, string valor)
        {
            return string.Equals(control.Tag as string, valor, StringComparison.OrdinalIgnoreCase);
        }

        private static void ConfigurarBoton(MaterialButton button)
        {
            button.Font = RestFlowTheme.ControlFont;
            button.Density = RestFlowTheme.ButtonDensity;
        }

        private static void ConfigurarCombo(MaterialComboBox combo)
        {
            combo.Font = RestFlowTheme.ControlFont;
            combo.UseTallSize = false;
        }

        private static void ConfigurarLabel(MaterialLabel label)
        {
            label.Font = ObtenerFuente(label);

            if (TieneTag(label, "WelcomeName"))
                label.ForeColor = RestFlowTheme.AccentTextColor;
            else if (TieneTag(label, "WelcomeText"))
                label.ForeColor = RestFlowTheme.MutedTextColor;
        }

        private static void ConfigurarTreeView(TreeView treeView)
        {
            treeView.Font = RestFlowTheme.ControlFont;
            treeView.ForeColor = RestFlowTheme.TextColor;
        }

        private static void ConfigurarNumeric(NumericUpDown numeric)
        {
            numeric.Font = RestFlowTheme.ControlFont;
            numeric.BorderStyle = BorderStyle.FixedSingle;
            numeric.BackColor = RestFlowTheme.InputBackColor;
            numeric.ForeColor = RestFlowTheme.TextColor;
        }

        private static void ConfigurarDateTime(DateTimePicker datePicker)
        {
            datePicker.Font = RestFlowTheme.ControlFont;
            datePicker.CalendarForeColor = RestFlowTheme.TextColor;
            datePicker.CalendarTitleBackColor = RestFlowTheme.GridHeaderBackColor;
            datePicker.CalendarTitleForeColor = Color.White;
        }

        internal static void ConfigurarGrilla(DataGridView dgv)
        {
            dgv.DataBindingComplete -= Dgv_DataBindingComplete; // Evito duplicados en memoria
            dgv.DataBindingComplete += Dgv_DataBindingComplete;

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
            dgv.ColumnHeadersDefaultCellStyle.BackColor = RestFlowTheme.GridHeaderBackColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = RestFlowTheme.GridHeaderBackColor;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = RestFlowTheme.GridHeaderFont;
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgv.ColumnHeadersHeight = 40;
            dgv.Font = RestFlowTheme.ControlFont;
            dgv.DefaultCellStyle.Font = RestFlowTheme.ControlFont;
            dgv.RowsDefaultCellStyle.Font = RestFlowTheme.ControlFont;
            dgv.AlternatingRowsDefaultCellStyle.Font = RestFlowTheme.ControlFont;
            dgv.DefaultCellStyle.ForeColor = RestFlowTheme.TextColor;
            dgv.DefaultCellStyle.SelectionBackColor = RestFlowTheme.GridSelectionBackColor;
            dgv.DefaultCellStyle.SelectionForeColor = RestFlowTheme.TextColor;
            dgv.GridColor = Color.LightGray;
            dgv.EditMode = DataGridViewEditMode.EditProgrammatically;

            foreach (DataGridViewColumn columna in dgv.Columns)
            {
                columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                columna.MinimumWidth = 60;
                columna.Resizable = DataGridViewTriState.True;
                columna.HeaderCell.Style.BackColor = RestFlowTheme.GridHeaderBackColor;
                columna.HeaderCell.Style.ForeColor = Color.White;
                columna.HeaderCell.Style.SelectionBackColor = RestFlowTheme.GridHeaderBackColor;
                columna.HeaderCell.Style.SelectionForeColor = Color.White;
                columna.HeaderCell.Style.Font = RestFlowTheme.GridHeaderFont;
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

        public void MsgError(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void MsgInfo(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void MsgWarning(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
