using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class FormBackupArchivos
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvArchivos;
        private System.Windows.Forms.Label labelTotalArchivos;
        private System.Windows.Forms.Label labelTamanioTotal;
        private System.Windows.Forms.Label labelBackupNombre;
        private System.Windows.Forms.Label labelFechaBackup;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.Button btnCerrar;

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
            dgvArchivos = new DataGridView();
            labelTotalArchivos = new Label();
            labelTamanioTotal = new Label();
            labelBackupNombre = new Label();
            labelFechaBackup = new Label();
            groupBoxInfo = new GroupBox();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvArchivos).BeginInit();
            groupBoxInfo.SuspendLayout();
            SuspendLayout();
            // 
            // dgvArchivos
            // 
            dgvArchivos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArchivos.Location = new Point(14, 160);
            dgvArchivos.Margin = new Padding(3, 4, 3, 4);
            dgvArchivos.Name = "dgvArchivos";
            dgvArchivos.RowHeadersWidth = 51;
            dgvArchivos.Size = new Size(754, 400);
            dgvArchivos.TabIndex = 0;
            // 
            // labelTotalArchivos
            // 
            labelTotalArchivos.AutoSize = true;
            labelTotalArchivos.Location = new Point(400, 27);
            labelTotalArchivos.Name = "labelTotalArchivos";
            labelTotalArchivos.Size = new Size(128, 20);
            labelTotalArchivos.TabIndex = 2;
            labelTotalArchivos.Text = "Total de archivos: ";
            // 
            // labelTamanioTotal
            // 
            labelTamanioTotal.AutoSize = true;
            labelTamanioTotal.Location = new Point(400, 53);
            labelTamanioTotal.Name = "labelTamanioTotal";
            labelTamanioTotal.Size = new Size(103, 20);
            labelTamanioTotal.TabIndex = 3;
            labelTamanioTotal.Text = "Tamaño total: ";
            // 
            // labelBackupNombre
            // 
            labelBackupNombre.AutoSize = true;
            labelBackupNombre.Location = new Point(11, 27);
            labelBackupNombre.Name = "labelBackupNombre";
            labelBackupNombre.Size = new Size(64, 20);
            labelBackupNombre.TabIndex = 0;
            labelBackupNombre.Text = "Backup: ";
            // 
            // labelFechaBackup
            // 
            labelFechaBackup.AutoSize = true;
            labelFechaBackup.Location = new Point(11, 53);
            labelFechaBackup.Name = "labelFechaBackup";
            labelFechaBackup.Size = new Size(54, 20);
            labelFechaBackup.TabIndex = 1;
            labelFechaBackup.Text = "Fecha: ";
            // 
            // groupBoxInfo
            // 
            groupBoxInfo.Controls.Add(labelBackupNombre);
            groupBoxInfo.Controls.Add(labelFechaBackup);
            groupBoxInfo.Controls.Add(labelTotalArchivos);
            groupBoxInfo.Controls.Add(labelTamanioTotal);
            groupBoxInfo.Location = new Point(14, 16);
            groupBoxInfo.Margin = new Padding(3, 4, 3, 4);
            groupBoxInfo.Name = "groupBoxInfo";
            groupBoxInfo.Padding = new Padding(3, 4, 3, 4);
            groupBoxInfo.Size = new Size(754, 133);
            groupBoxInfo.TabIndex = 1;
            groupBoxInfo.TabStop = false;
            groupBoxInfo.Text = "Información del Backup";
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(682, 573);
            btnCerrar.Margin = new Padding(3, 4, 3, 4);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(86, 31);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FormBackupArchivos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 620);
            Controls.Add(btnCerrar);
            Controls.Add(dgvArchivos);
            Controls.Add(groupBoxInfo);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormBackupArchivos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Archivos del Backup";
            ((System.ComponentModel.ISupportInitialize)dgvArchivos).EndInit();
            groupBoxInfo.ResumeLayout(false);
            groupBoxInfo.PerformLayout();
            ResumeLayout(false);
        }
    }
}
