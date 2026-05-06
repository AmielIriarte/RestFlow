namespace UI
{
    partial class FormBackupArchivos
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvArchivos;
        private System.Windows.Forms.Label labelTotalArchivos;
        private System.Windows.Forms.Label labelTamanoTotal;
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
            this.dgvArchivos = new System.Windows.Forms.DataGridView();
            this.labelTotalArchivos = new System.Windows.Forms.Label();
            this.labelTamanoTotal = new System.Windows.Forms.Label();
            this.labelBackupNombre = new System.Windows.Forms.Label();
            this.labelFechaBackup = new System.Windows.Forms.Label();
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.btnCerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchivos)).BeginInit();
            this.groupBoxInfo.SuspendLayout();
            this.SuspendLayout();

            // dgvArchivos
            this.dgvArchivos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArchivos.Location = new System.Drawing.Point(12, 120);
            this.dgvArchivos.Name = "dgvArchivos";
            this.dgvArchivos.Size = new System.Drawing.Size(660, 300);
            this.dgvArchivos.TabIndex = 0;

            // groupBoxInfo
            this.groupBoxInfo.Controls.Add(this.labelBackupNombre);
            this.groupBoxInfo.Controls.Add(this.labelFechaBackup);
            this.groupBoxInfo.Controls.Add(this.labelTotalArchivos);
            this.groupBoxInfo.Controls.Add(this.labelTamanoTotal);
            this.groupBoxInfo.Location = new System.Drawing.Point(12, 12);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new System.Drawing.Size(660, 100);
            this.groupBoxInfo.TabIndex = 1;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "Información del Backup";

            // labelBackupNombre
            this.labelBackupNombre.AutoSize = true;
            this.labelBackupNombre.Location = new System.Drawing.Point(10, 20);
            this.labelBackupNombre.Name = "labelBackupNombre";
            this.labelBackupNombre.Size = new System.Drawing.Size(55, 15);
            this.labelBackupNombre.TabIndex = 0;
            this.labelBackupNombre.Text = "Backup: ";

            // labelFechaBackup
            this.labelFechaBackup.AutoSize = true;
            this.labelFechaBackup.Location = new System.Drawing.Point(10, 40);
            this.labelFechaBackup.Name = "labelFechaBackup";
            this.labelFechaBackup.Size = new System.Drawing.Size(45, 15);
            this.labelFechaBackup.TabIndex = 1;
            this.labelFechaBackup.Text = "Fecha: ";

            // labelTotalArchivos
            this.labelTotalArchivos.AutoSize = true;
            this.labelTotalArchivos.Location = new System.Drawing.Point(350, 20);
            this.labelTotalArchivos.Name = "labelTotalArchivos";
            this.labelTotalArchivos.Size = new System.Drawing.Size(100, 15);
            this.labelTotalArchivos.TabIndex = 2;
            this.labelTotalArchivos.Text = "Total de archivos: ";

            // labelTamanoTotal
            this.labelTamanoTotal.AutoSize = true;
            this.labelTamanoTotal.Location = new System.Drawing.Point(350, 40);
            this.labelTamanoTotal.Name = "labelTamanoTotal";
            this.labelTamanoTotal.Size = new System.Drawing.Size(100, 15);
            this.labelTamanoTotal.TabIndex = 3;
            this.labelTamanoTotal.Text = "Tamaño total: ";

            // btnCerrar
            this.btnCerrar.Location = new System.Drawing.Point(597, 430);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 2;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += (sender, e) => this.Close();

            // FormBackupArchivos
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 465);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.dgvArchivos);
            this.Controls.Add(this.groupBoxInfo);
            this.Name = "FormBackupArchivos";
            this.Text = "Archivos del Backup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.dgvArchivos)).EndInit();
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
