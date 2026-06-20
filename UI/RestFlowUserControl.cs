using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace UI
{
    public class RestFlowUserControl : UserControl
    {
        protected bool EnModoDisenio => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            BackColor = RestFlowTheme.FormBackColor;
            FormUtils.AplicarEstilos(Controls);
            OcultarBotonesSalir(Controls);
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

        protected void MsgError(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected void MsgInfo(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected void MsgWarning(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void OcultarBotonesSalir(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                if (string.Equals(control.Name, "btnSalir", StringComparison.OrdinalIgnoreCase))
                    control.Visible = false;

                if (control.HasChildren)
                    OcultarBotonesSalir(control.Controls);
            }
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
                    numeric.BorderStyle = BorderStyle.FixedSingle;
                    numeric.BackColor = RestFlowTheme.InputBackColor;
                    numeric.ForeColor = RestFlowTheme.TextColor;
                    break;
                case DateTimePicker datePicker:
                    datePicker.CalendarForeColor = RestFlowTheme.TextColor;
                    datePicker.CalendarTitleBackColor = RestFlowTheme.GridHeaderBackColor;
                    datePicker.CalendarTitleForeColor = Color.White;
                    break;
            }
        }

        private void ConfigurarGrilla(DataGridView dgv)
        {
            dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            dgv.DataBindingComplete += Dgv_DataBindingComplete;

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = false;

            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            //dgv.BackgroundColor = RestFlowTheme.SurfaceColor;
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

        private void Dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (sender is DataGridView dgv)
                ConfigurarGrilla(dgv);
        }
    }
}
