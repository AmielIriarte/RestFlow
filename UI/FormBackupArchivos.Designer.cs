using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class FormBackupArchivos
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvArchivos;
        private MaterialSkin.Controls.MaterialLabel labelTotalArchivos;
        private MaterialSkin.Controls.MaterialLabel labelTamanioTotal;
        private MaterialSkin.Controls.MaterialLabel labelBackupNombre;
        private MaterialSkin.Controls.MaterialLabel labelFechaBackup;
        private GroupBox groupBoxInfo;
        private MaterialSkin.Controls.MaterialButton btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvArchivos = new DataGridView();
            this.labelTotalArchivos = new MaterialSkin.Controls.MaterialLabel();
            this.labelTamanioTotal = new MaterialSkin.Controls.MaterialLabel();
            this.labelBackupNombre = new MaterialSkin.Controls.MaterialLabel();
            this.labelFechaBackup = new MaterialSkin.Controls.MaterialLabel();
            this.groupBoxInfo = new GroupBox();
            this.btnCerrar = new MaterialSkin.Controls.MaterialButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchivos)).BeginInit();
            this.groupBoxInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvArchivos
            // 
            this.dgvArchivos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArchivos.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.dgvArchivos.Location = new Point(14, 220);
            this.dgvArchivos.Name = "dgvArchivos";
            this.dgvArchivos.RowHeadersWidth = 51;
            this.dgvArchivos.Size = new Size(754, 290);
            this.dgvArchivos.TabIndex = 0;
            // 
            // labelTotalArchivos
            // 
            this.labelTotalArchivos.AutoSize = true;
            this.labelTotalArchivos.BackColor = Color.FromArgb(242, 242, 242);
            this.labelTotalArchivos.Depth = 0;
            this.labelTotalArchivos.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.labelTotalArchivos.ForeColor = Color.FromArgb(222, 0, 0, 0);
            this.labelTotalArchivos.Location = new Point(14, 78);
            this.labelTotalArchivos.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelTotalArchivos.Name = "labelTotalArchivos";
            this.labelTotalArchivos.Size = new Size(131, 19);
            this.labelTotalArchivos.TabIndex = 2;
            this.labelTotalArchivos.Text = "Total de archivos: ";
            // 
            // labelTamanioTotal
            // 
            this.labelTamanioTotal.AutoSize = true;
            this.labelTamanioTotal.BackColor = Color.FromArgb(242, 242, 242);
            this.labelTamanioTotal.Depth = 0;
            this.labelTamanioTotal.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.labelTamanioTotal.ForeColor = Color.FromArgb(222, 0, 0, 0);
            this.labelTamanioTotal.Location = new Point(14, 103);
            this.labelTamanioTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelTamanioTotal.Name = "labelTamanioTotal";
            this.labelTamanioTotal.Size = new Size(98, 19);
            this.labelTamanioTotal.TabIndex = 3;
            this.labelTamanioTotal.Text = "Tamaño total: ";
            // 
            // labelBackupNombre
            // 
            this.labelBackupNombre.AutoSize = true;
            this.labelBackupNombre.BackColor = Color.FromArgb(242, 242, 242);
            this.labelBackupNombre.Depth = 0;
            this.labelBackupNombre.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.labelBackupNombre.ForeColor = Color.FromArgb(222, 0, 0, 0);
            this.labelBackupNombre.Location = new Point(14, 24);
            this.labelBackupNombre.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelBackupNombre.Name = "labelBackupNombre";
            this.labelBackupNombre.Size = new Size(62, 19);
            this.labelBackupNombre.TabIndex = 0;
            this.labelBackupNombre.Text = "Backup: ";
            // 
            // labelFechaBackup
            // 
            this.labelFechaBackup.AutoSize = true;
            this.labelFechaBackup.BackColor = Color.FromArgb(242, 242, 242);
            this.labelFechaBackup.Depth = 0;
            this.labelFechaBackup.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.labelFechaBackup.ForeColor = Color.FromArgb(222, 0, 0, 0);
            this.labelFechaBackup.Location = new Point(14, 49);
            this.labelFechaBackup.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelFechaBackup.Name = "labelFechaBackup";
            this.labelFechaBackup.Size = new Size(52, 19);
            this.labelFechaBackup.TabIndex = 1;
            this.labelFechaBackup.Text = "Fecha: ";
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.BackColor = Color.FromArgb(245, 247, 250);
            this.groupBoxInfo.Controls.Add(this.labelBackupNombre);
            this.groupBoxInfo.Controls.Add(this.labelFechaBackup);
            this.groupBoxInfo.Controls.Add(this.labelTotalArchivos);
            this.groupBoxInfo.Controls.Add(this.labelTamanioTotal);
            this.groupBoxInfo.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.groupBoxInfo.ForeColor = Color.FromArgb(222, 0, 0, 0);
            this.groupBoxInfo.Location = new Point(14, 75);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new Size(754, 136);
            this.groupBoxInfo.TabIndex = 1;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "Información del Backup";
            // 
            // btnCerrar
            // 
            this.btnCerrar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnCerrar.BackColor = Color.FromArgb(242, 242, 242);
            this.btnCerrar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCerrar.Depth = 0;
            this.btnCerrar.ForeColor = Color.FromArgb(222, 0, 0, 0);
            this.btnCerrar.HighEmphasis = true;
            this.btnCerrar.Icon = null;
            this.btnCerrar.Location = new Point(668, 522);
            this.btnCerrar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.NoAccentTextColor = Color.Empty;
            this.btnCerrar.Size = new Size(77, 36);
            this.btnCerrar.TabIndex = 2;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCerrar.UseAccentColor = false;
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new EventHandler(this.btnCerrar_Click);
            // 
            // FormBackupArchivos
            // 
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(782, 564);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.dgvArchivos);
            this.Controls.Add(this.groupBoxInfo);
            this.Name = "FormBackupArchivos";
            this.Padding = new Padding(3, 51, 3, 2);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Archivos del Backup";
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchivos)).EndInit();
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
