namespace UI
{
    partial class FormBackup
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvBackups;
        private System.Windows.Forms.TextBox textBoxDescripcion;
        private System.Windows.Forms.Button btnCrearBackup;
        private System.Windows.Forms.Button btnRestaurar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnRecargar;
        private System.Windows.Forms.Button btnVerArchivos;
        private System.Windows.Forms.Button btnLimpiarAntiguos;
        private System.Windows.Forms.Label labelDescripcion;
        private System.Windows.Forms.Label labelTotalBackups;
        private System.Windows.Forms.Label labelTamanoTotal;
        private System.Windows.Forms.Label labelUltimoBackup;
        private System.Windows.Forms.Label labelInfoSeleccionado;
        private System.Windows.Forms.GroupBox groupBoxNuevoBackup;
        private System.Windows.Forms.GroupBox groupBoxOpciones;
        private System.Windows.Forms.GroupBox groupBoxInformacion;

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
            this.dgvBackups = new System.Windows.Forms.DataGridView();
            this.textBoxDescripcion = new System.Windows.Forms.TextBox();
            this.btnCrearBackup = new System.Windows.Forms.Button();
            this.btnRestaurar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnRecargar = new System.Windows.Forms.Button();
            this.btnVerArchivos = new System.Windows.Forms.Button();
            this.btnLimpiarAntiguos = new System.Windows.Forms.Button();
            this.labelDescripcion = new System.Windows.Forms.Label();
            this.labelTotalBackups = new System.Windows.Forms.Label();
            this.labelTamanoTotal = new System.Windows.Forms.Label();
            this.labelUltimoBackup = new System.Windows.Forms.Label();
            this.labelInfoSeleccionado = new System.Windows.Forms.Label();
            this.groupBoxNuevoBackup = new System.Windows.Forms.GroupBox();
            this.groupBoxOpciones = new System.Windows.Forms.GroupBox();
            this.groupBoxInformacion = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).BeginInit();
            this.groupBoxNuevoBackup.SuspendLayout();
            this.groupBoxOpciones.SuspendLayout();
            this.groupBoxInformacion.SuspendLayout();
            this.SuspendLayout();

            // dgvBackups
            this.dgvBackups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBackups.Location = new System.Drawing.Point(12, 200);
            this.dgvBackups.Name = "dgvBackups";
            this.dgvBackups.Size = new System.Drawing.Size(960, 350);
            this.dgvBackups.TabIndex = 0;

            // groupBoxNuevoBackup
            this.groupBoxNuevoBackup.Controls.Add(this.labelDescripcion);
            this.groupBoxNuevoBackup.Controls.Add(this.textBoxDescripcion);
            this.groupBoxNuevoBackup.Controls.Add(this.btnCrearBackup);
            this.groupBoxNuevoBackup.Location = new System.Drawing.Point(12, 12);
            this.groupBoxNuevoBackup.Name = "groupBoxNuevoBackup";
            this.groupBoxNuevoBackup.Size = new System.Drawing.Size(450, 100);
            this.groupBoxNuevoBackup.TabIndex = 1;
            this.groupBoxNuevoBackup.TabStop = false;
            this.groupBoxNuevoBackup.Text = "Crear Nuevo Backup";

            // labelDescripcion
            this.labelDescripcion.AutoSize = true;
            this.labelDescripcion.Location = new System.Drawing.Point(10, 20);
            this.labelDescripcion.Name = "labelDescripcion";
            this.labelDescripcion.Size = new System.Drawing.Size(79, 15);
            this.labelDescripcion.TabIndex = 0;
            this.labelDescripcion.Text = "Descripción (opcional):";

            // textBoxDescripcion
            this.textBoxDescripcion.Location = new System.Drawing.Point(10, 40);
            this.textBoxDescripcion.Name = "textBoxDescripcion";
            this.textBoxDescripcion.Size = new System.Drawing.Size(300, 23);
            this.textBoxDescripcion.TabIndex = 1;

            // btnCrearBackup
            this.btnCrearBackup.Location = new System.Drawing.Point(320, 40);
            this.btnCrearBackup.Name = "btnCrearBackup";
            this.btnCrearBackup.Size = new System.Drawing.Size(110, 50);
            this.btnCrearBackup.TabIndex = 2;
            this.btnCrearBackup.Text = "Crear Backup";
            this.btnCrearBackup.UseVisualStyleBackColor = true;

            // groupBoxOpciones
            this.groupBoxOpciones.Controls.Add(this.btnRestaurar);
            this.groupBoxOpciones.Controls.Add(this.btnEliminar);
            this.groupBoxOpciones.Controls.Add(this.btnRecargar);
            this.groupBoxOpciones.Controls.Add(this.btnVerArchivos);
            this.groupBoxOpciones.Controls.Add(this.btnLimpiarAntiguos);
            this.groupBoxOpciones.Location = new System.Drawing.Point(500, 12);
            this.groupBoxOpciones.Name = "groupBoxOpciones";
            this.groupBoxOpciones.Size = new System.Drawing.Size(472, 100);
            this.groupBoxOpciones.TabIndex = 2;
            this.groupBoxOpciones.TabStop = false;
            this.groupBoxOpciones.Text = "Opciones";

            // btnRestaurar
            this.btnRestaurar.Location = new System.Drawing.Point(10, 20);
            this.btnRestaurar.Name = "btnRestaurar";
            this.btnRestaurar.Size = new System.Drawing.Size(90, 40);
            this.btnRestaurar.TabIndex = 0;
            this.btnRestaurar.Text = "Restaurar";
            this.btnRestaurar.UseVisualStyleBackColor = true;
            this.btnRestaurar.Enabled = false;

            // btnEliminar
            this.btnEliminar.Location = new System.Drawing.Point(110, 20);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(90, 40);
            this.btnEliminar.TabIndex = 1;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Enabled = false;

            // btnVerArchivos
            this.btnVerArchivos.Location = new System.Drawing.Point(210, 20);
            this.btnVerArchivos.Name = "btnVerArchivos";
            this.btnVerArchivos.Size = new System.Drawing.Size(90, 40);
            this.btnVerArchivos.TabIndex = 2;
            this.btnVerArchivos.Text = "Ver Archivos";
            this.btnVerArchivos.UseVisualStyleBackColor = true;
            this.btnVerArchivos.Enabled = false;

            // btnRecargar
            this.btnRecargar.Location = new System.Drawing.Point(310, 20);
            this.btnRecargar.Name = "btnRecargar";
            this.btnRecargar.Size = new System.Drawing.Size(90, 40);
            this.btnRecargar.TabIndex = 3;
            this.btnRecargar.Text = "Recargar";
            this.btnRecargar.UseVisualStyleBackColor = true;

            // btnLimpiarAntiguos
            this.btnLimpiarAntiguos.Location = new System.Drawing.Point(310, 65);
            this.btnLimpiarAntiguos.Name = "btnLimpiarAntiguos";
            this.btnLimpiarAntiguos.Size = new System.Drawing.Size(150, 25);
            this.btnLimpiarAntiguos.TabIndex = 4;
            this.btnLimpiarAntiguos.Text = "Limpiar Backups Antiguos";
            this.btnLimpiarAntiguos.UseVisualStyleBackColor = true;

            // groupBoxInformacion
            this.groupBoxInformacion.Controls.Add(this.labelTotalBackups);
            this.groupBoxInformacion.Controls.Add(this.labelTamanoTotal);
            this.groupBoxInformacion.Controls.Add(this.labelUltimoBackup);
            this.groupBoxInformacion.Location = new System.Drawing.Point(12, 125);
            this.groupBoxInformacion.Name = "groupBoxInformacion";
            this.groupBoxInformacion.Size = new System.Drawing.Size(960, 60);
            this.groupBoxInformacion.TabIndex = 3;
            this.groupBoxInformacion.TabStop = false;
            this.groupBoxInformacion.Text = "Información";

            // labelTotalBackups
            this.labelTotalBackups.AutoSize = true;
            this.labelTotalBackups.Location = new System.Drawing.Point(10, 20);
            this.labelTotalBackups.Name = "labelTotalBackups";
            this.labelTotalBackups.Size = new System.Drawing.Size(100, 15);
            this.labelTotalBackups.TabIndex = 0;
            this.labelTotalBackups.Text = "Total: 0 backups";

            // labelTamanoTotal
            this.labelTamanoTotal.AutoSize = true;
            this.labelTamanoTotal.Location = new System.Drawing.Point(350, 20);
            this.labelTamanoTotal.Name = "labelTamanoTotal";
            this.labelTamanoTotal.Size = new System.Drawing.Size(130, 15);
            this.labelTamanoTotal.TabIndex = 1;
            this.labelTamanoTotal.Text = "Tamaño total: 0 KB";

            // labelUltimoBackup
            this.labelUltimoBackup.AutoSize = true;
            this.labelUltimoBackup.Location = new System.Drawing.Point(700, 20);
            this.labelUltimoBackup.Name = "labelUltimoBackup";
            this.labelUltimoBackup.Size = new System.Drawing.Size(150, 15);
            this.labelUltimoBackup.TabIndex = 2;
            this.labelUltimoBackup.Text = "Último backup: No disponible";

            // labelInfoSeleccionado
            this.labelInfoSeleccionado.AutoSize = true;
            this.labelInfoSeleccionado.Location = new System.Drawing.Point(12, 565);
            this.labelInfoSeleccionado.Name = "labelInfoSeleccionado";
            this.labelInfoSeleccionado.Size = new System.Drawing.Size(250, 15);
            this.labelInfoSeleccionado.TabIndex = 4;
            this.labelInfoSeleccionado.Text = "Seleccione un backup para ver más detalles";

            // FormBackup
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 591);
            this.Controls.Add(this.labelInfoSeleccionado);
            this.Controls.Add(this.groupBoxInformacion);
            this.Controls.Add(this.groupBoxOpciones);
            this.Controls.Add(this.groupBoxNuevoBackup);
            this.Controls.Add(this.dgvBackups);
            this.Name = "FormBackup";
            this.Text = "Gestión de Backups";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).EndInit();
            this.groupBoxNuevoBackup.ResumeLayout(false);
            this.groupBoxNuevoBackup.PerformLayout();
            this.groupBoxOpciones.ResumeLayout(false);
            this.groupBoxInformacion.ResumeLayout(false);
            this.groupBoxInformacion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
