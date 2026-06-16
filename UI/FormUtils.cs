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
;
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

        private void AplicarEstilos(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                AplicarEstilo(control);

                if (control.HasChildren)
                    AplicarEstilos(control.Controls);
            }
        }

        private void AplicarEstilo(Control control)
        {
            switch (control)
            {
                case DataGridView dgv:
                    ConfigurarGrilla(dgv);
                    break;
                case MaterialCheckbox check:
                    check.Ripple = true;
                    break;
                case NumericUpDown numeric:
                    ConfigurarNumeric(numeric);
                    break;
                case DateTimePicker datePicker:
                    ConfigurarDateTime(datePicker);
                    break;

            }
        }

        private void ConfigurarNumeric(NumericUpDown numeric)
        {
            numeric.BorderStyle = BorderStyle.FixedSingle;
            numeric.BackColor = RestFlowTheme.InputBackColor;
            numeric.ForeColor = RestFlowTheme.TextColor;
        }

        private void ConfigurarDateTime(DateTimePicker datePicker)
        {
            datePicker.CalendarForeColor = RestFlowTheme.TextColor;
            datePicker.CalendarTitleBackColor = RestFlowTheme.GridHeaderBackColor;
            datePicker.CalendarTitleForeColor = Color.White;
        }


        protected void ConfigurarMenu(MenuStrip menuStrip)
        {
            menuStrip.Paint -= Menu_Paint; // Evito duplicados en memoria
            menuStrip.Paint += Menu_Paint;

            menuStrip.BackColor = RestFlowTheme.GridHeaderBackColor;
            menuStrip.ForeColor = Color.White;

            foreach (ToolStripMenuItem item in menuStrip.Items.OfType<ToolStripMenuItem>())
                item.ForeColor = Color.White;
        }

        private void ConfigurarGrilla(DataGridView dgv)
        {
            dgv.DataBindingComplete -= Dgv_DataBindingComplete; // Evito duplicados en memoria
            dgv.DataBindingComplete += Dgv_DataBindingComplete;

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = false;

            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = RestFlowTheme.SurfaceColor;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = RestFlowTheme.GridHeaderBackColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = RestFlowTheme.GridHeaderFont;
            dgv.ColumnHeadersHeight = 40;
            dgv.DefaultCellStyle.ForeColor = RestFlowTheme.TextColor;
            dgv.DefaultCellStyle.SelectionBackColor = RestFlowTheme.GridSelectionBackColor;
            dgv.DefaultCellStyle.SelectionForeColor = RestFlowTheme.TextColor;
            dgv.GridColor = Color.FromArgb(230, 230, 230);
            dgv.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void Menu_Paint(object sender, PaintEventArgs e)
        {
            if (sender is MenuStrip menuStrip)
                ConfigurarMenu(menuStrip);
        }

        private void Dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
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
