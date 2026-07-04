using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class FormBackupArchivos
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvArchivos;
        private MaterialSkin.Controls.MaterialLabel labelTotalArchivos;
        private MaterialSkin.Controls.MaterialLabel labelTamanioTotal;
        private MaterialSkin.Controls.MaterialLabel labelBackupNombre;
        private MaterialSkin.Controls.MaterialLabel labelFechaBackup;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private MaterialSkin.Controls.MaterialButton btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvArchivos = new System.Windows.Forms.DataGridView();
            this.labelTotalArchivos = new MaterialSkin.Controls.MaterialLabel();
            this.labelTamanioTotal = new MaterialSkin.Controls.MaterialLabel();
            this.labelBackupNombre = new MaterialSkin.Controls.MaterialLabel();
            this.labelFechaBackup = new MaterialSkin.Controls.MaterialLabel();
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.btnCerrar = new MaterialSkin.Controls.MaterialButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchivos)).BeginInit();
            this.groupBoxInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvArchivos
            // 
            this.dgvArchivos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArchivos.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvArchivos.Location = new System.Drawing.Point(14, 190);
            this.dgvArchivos.Name = "dgvArchivos";
            this.dgvArchivos.RowHeadersWidth = 51;
            this.dgvArchivos.Size = new System.Drawing.Size(754, 320);
            this.dgvArchivos.TabIndex = 0;
            // 
            // labelTotalArchivos
            // 
            this.labelTotalArchivos.AutoSize = true;
            this.labelTotalArchivos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelTotalArchivos.Depth = 0;
            this.labelTotalArchivos.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelTotalArchivos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelTotalArchivos.Location = new System.Drawing.Point(400, 22);
            this.labelTotalArchivos.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelTotalArchivos.Name = "labelTotalArchivos";
            this.labelTotalArchivos.Size = new System.Drawing.Size(131, 19);
            this.labelTotalArchivos.TabIndex = 2;
            this.labelTotalArchivos.Text = "Total de archivos: ";
            // 
            // labelTamanioTotal
            // 
            this.labelTamanioTotal.AutoSize = true;
            this.labelTamanioTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelTamanioTotal.Depth = 0;
            this.labelTamanioTotal.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelTamanioTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelTamanioTotal.Location = new System.Drawing.Point(400, 42);
            this.labelTamanioTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelTamanioTotal.Name = "labelTamanioTotal";
            this.labelTamanioTotal.Size = new System.Drawing.Size(105, 19);
            this.labelTamanioTotal.TabIndex = 3;
            this.labelTamanioTotal.Text = "Tamaño total: ";
            // 
            // labelBackupNombre
            // 
            this.labelBackupNombre.AutoSize = true;
            this.labelBackupNombre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelBackupNombre.Depth = 0;
            this.labelBackupNombre.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelBackupNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelBackupNombre.Location = new System.Drawing.Point(11, 22);
            this.labelBackupNombre.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelBackupNombre.Name = "labelBackupNombre";
            this.labelBackupNombre.Size = new System.Drawing.Size(62, 19);
            this.labelBackupNombre.TabIndex = 0;
            this.labelBackupNombre.Text = "Backup: ";
            // 
            // labelFechaBackup
            // 
            this.labelFechaBackup.AutoSize = true;
            this.labelFechaBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelFechaBackup.Depth = 0;
            this.labelFechaBackup.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelFechaBackup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelFechaBackup.Location = new System.Drawing.Point(11, 42);
            this.labelFechaBackup.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelFechaBackup.Name = "labelFechaBackup";
            this.labelFechaBackup.Size = new System.Drawing.Size(52, 19);
            this.labelFechaBackup.TabIndex = 1;
            this.labelFechaBackup.Text = "Fecha: ";
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBoxInfo.Controls.Add(this.labelBackupNombre);
            this.groupBoxInfo.Controls.Add(this.labelFechaBackup);
            this.groupBoxInfo.Controls.Add(this.labelTotalArchivos);
            this.groupBoxInfo.Controls.Add(this.labelTamanioTotal);
            this.groupBoxInfo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBoxInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBoxInfo.Location = new System.Drawing.Point(14, 75);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new System.Drawing.Size(754, 106);
            this.groupBoxInfo.TabIndex = 1;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "Información del Backup";
            // 
            // btnCerrar
            // 
            this.btnCerrar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnCerrar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCerrar.Depth = 0;
            this.btnCerrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCerrar.HighEmphasis = true;
            this.btnCerrar.Icon = null;
            this.btnCerrar.Location = new System.Drawing.Point(682, 520);
            this.btnCerrar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCerrar.Size = new System.Drawing.Size(77, 36);
            this.btnCerrar.TabIndex = 2;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCerrar.UseAccentColor = false;
            this.btnCerrar.UseVisualStyleBackColor = false;
            // 
            // FormBackupArchivos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 564);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.dgvArchivos);
            this.Controls.Add(this.groupBoxInfo);
            this.Name = "FormBackupArchivos";
            this.Padding = new System.Windows.Forms.Padding(3, 51, 3, 2);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Archivos del Backup";
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchivos)).EndInit();
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
