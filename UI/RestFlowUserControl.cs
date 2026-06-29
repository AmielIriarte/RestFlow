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
            AplicarLayoutResponsivo();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);

            if (IsHandleCreated && !EnModoDisenio)
                AplicarLayoutResponsivo();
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

        private void AplicarLayoutResponsivo()
        {
            if (EnModoDisenio)
                return;

            SuspendLayout();
            AjustarControlesAlAncho(Controls);
            ResumeLayout(false);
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

            var margenDerecho = control.Parent.ClientSize.Width - control.Right;
            var margenInferior = control.Parent.ClientSize.Height - control.Bottom;
            var puedeExpandir = margenDerecho > 24 && !TieneControlALaDerecha(control);
            var puedeExpandirVertical = margenInferior > 32 && !TieneControlDebajo(control);

            if (control is DataGridView)
            {
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

                if (puedeExpandir)
                    control.Width = Math.Max(control.Width, control.Parent.ClientSize.Width - control.Left - 24);

                if (puedeExpandirVertical && control.Height >= 140)
                    control.Height = Math.Max(control.Height, control.Parent.ClientSize.Height - control.Top - 28);

                return;
            }

            if (control is GroupBox || control is Panel)
            {
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                if (control.Height >= 220)
                    control.Anchor |= AnchorStyles.Bottom;

                if (puedeExpandir)
                    control.Width = Math.Max(control.Width, control.Parent.ClientSize.Width - control.Left - 24);
            }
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
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.ScrollBars = ScrollBars.Both;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = true;

            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            //dgv.BackgroundColor = RestFlowTheme.SurfaceColor;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = RestFlowTheme.GridHeaderBackColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = RestFlowTheme.GridHeaderBackColor;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = RestFlowTheme.GridHeaderFont;
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.ColumnHeadersHeight = 40;
            dgv.DefaultCellStyle.ForeColor = RestFlowTheme.TextColor;
            dgv.DefaultCellStyle.SelectionBackColor = RestFlowTheme.GridSelectionBackColor;
            dgv.DefaultCellStyle.SelectionForeColor = RestFlowTheme.TextColor;
            dgv.GridColor = Color.FromArgb(230, 230, 230);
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

        private void Dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (sender is DataGridView dgv)
                ConfigurarGrilla(dgv);
        }
    }
}
