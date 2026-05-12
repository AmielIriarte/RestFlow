using System;
using System.Drawing;
using System.Windows.Forms;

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
        private System.Windows.Forms.Label labelTamanioTotal;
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
            dgvBackups = new DataGridView();
            textBoxDescripcion = new TextBox();
            btnCrearBackup = new Button();
            btnRestaurar = new Button();
            btnEliminar = new Button();
            btnRecargar = new Button();
            btnVerArchivos = new Button();
            btnLimpiarAntiguos = new Button();
            labelDescripcion = new Label();
            labelTotalBackups = new Label();
            labelTamanioTotal = new Label();
            labelUltimoBackup = new Label();
            labelInfoSeleccionado = new Label();
            groupBoxNuevoBackup = new GroupBox();
            groupBoxOpciones = new GroupBox();
            btnSalir = new Button();
            groupBoxInformacion = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvBackups).BeginInit();
            groupBoxNuevoBackup.SuspendLayout();
            groupBoxOpciones.SuspendLayout();
            groupBoxInformacion.SuspendLayout();
            SuspendLayout();
            // 
            // dgvBackups
            // 
            dgvBackups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBackups.Location = new Point(18, 253);
            dgvBackups.Margin = new Padding(3, 4, 3, 4);
            dgvBackups.Name = "dgvBackups";
            dgvBackups.RowHeadersWidth = 51;
            dgvBackups.Size = new Size(1086, 467);
            dgvBackups.TabIndex = 0;
            dgvBackups.SelectionChanged += DgvBackups_SelectionChanged;
            // 
            // textBoxDescripcion
            // 
            textBoxDescripcion.Location = new Point(11, 53);
            textBoxDescripcion.Margin = new Padding(3, 4, 3, 4);
            textBoxDescripcion.Name = "textBoxDescripcion";
            textBoxDescripcion.Size = new Size(329, 27);
            textBoxDescripcion.TabIndex = 1;
            // 
            // btnCrearBackup
            // 
            btnCrearBackup.Location = new Point(355, 41);
            btnCrearBackup.Margin = new Padding(3, 4, 3, 4);
            btnCrearBackup.Name = "btnCrearBackup";
            btnCrearBackup.Size = new Size(90, 53);
            btnCrearBackup.TabIndex = 2;
            btnCrearBackup.Text = "Crear Backup";
            btnCrearBackup.UseVisualStyleBackColor = true;
            btnCrearBackup.Click += btnCrearBackup_Click;
            // 
            // btnRestaurar
            // 
            btnRestaurar.Location = new Point(28, 41);
            btnRestaurar.Margin = new Padding(3, 4, 3, 4);
            btnRestaurar.Name = "btnRestaurar";
            btnRestaurar.Size = new Size(90, 53);
            btnRestaurar.TabIndex = 0;
            btnRestaurar.Text = "Restaurar";
            btnRestaurar.UseVisualStyleBackColor = true;
            btnRestaurar.Click += btnRestaurar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(124, 41);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(90, 53);
            btnEliminar.TabIndex = 1;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnRecargar
            // 
            btnRecargar.Location = new Point(316, 40);
            btnRecargar.Margin = new Padding(3, 4, 3, 4);
            btnRecargar.Name = "btnRecargar";
            btnRecargar.Size = new Size(90, 53);
            btnRecargar.TabIndex = 3;
            btnRecargar.Text = "Recargar";
            btnRecargar.UseVisualStyleBackColor = true;
            btnRecargar.Click += btnRecargar_Click;
            // 
            // btnVerArchivos
            // 
            btnVerArchivos.Location = new Point(220, 40);
            btnVerArchivos.Margin = new Padding(3, 4, 3, 4);
            btnVerArchivos.Name = "btnVerArchivos";
            btnVerArchivos.Size = new Size(90, 53);
            btnVerArchivos.TabIndex = 2;
            btnVerArchivos.Text = "Ver Archivos";
            btnVerArchivos.UseVisualStyleBackColor = true;
            btnVerArchivos.Click += btnVerArchivos_Click;
            // 
            // btnLimpiarAntiguos
            // 
            btnLimpiarAntiguos.Location = new Point(412, 40);
            btnLimpiarAntiguos.Margin = new Padding(3, 4, 3, 4);
            btnLimpiarAntiguos.Name = "btnLimpiarAntiguos";
            btnLimpiarAntiguos.Size = new Size(90, 53);
            btnLimpiarAntiguos.TabIndex = 4;
            btnLimpiarAntiguos.Text = "Limpiar Backups";
            btnLimpiarAntiguos.UseVisualStyleBackColor = true;
            btnLimpiarAntiguos.Click += btnLimpiarAntiguos_Click;
            // 
            // labelDescripcion
            // 
            labelDescripcion.AutoSize = true;
            labelDescripcion.Location = new Point(11, 27);
            labelDescripcion.Name = "labelDescripcion";
            labelDescripcion.Size = new Size(162, 20);
            labelDescripcion.TabIndex = 0;
            labelDescripcion.Text = "Descripción (opcional):";
            // 
            // labelTotalBackups
            // 
            labelTotalBackups.AutoSize = true;
            labelTotalBackups.Location = new Point(11, 27);
            labelTotalBackups.Name = "labelTotalBackups";
            labelTotalBackups.Size = new Size(115, 20);
            labelTotalBackups.TabIndex = 0;
            labelTotalBackups.Text = "Total: 0 backups";
            // 
            // labelTamanioTotal
            // 
            labelTamanioTotal.AutoSize = true;
            labelTamanioTotal.Location = new Point(400, 27);
            labelTamanioTotal.Name = "labelTamanioTotal";
            labelTamanioTotal.Size = new Size(133, 20);
            labelTamanioTotal.TabIndex = 1;
            labelTamanioTotal.Text = "Tamaño total: 0 KB";
            // 
            // labelUltimoBackup
            // 
            labelUltimoBackup.AutoSize = true;
            labelUltimoBackup.Location = new Point(800, 27);
            labelUltimoBackup.Name = "labelUltimoBackup";
            labelUltimoBackup.Size = new Size(207, 20);
            labelUltimoBackup.TabIndex = 2;
            labelUltimoBackup.Text = "Último backup: No disponible";
            // 
            // labelInfoSeleccionado
            // 
            labelInfoSeleccionado.AutoSize = true;
            labelInfoSeleccionado.Location = new Point(18, 229);
            labelInfoSeleccionado.Name = "labelInfoSeleccionado";
            labelInfoSeleccionado.Size = new Size(297, 20);
            labelInfoSeleccionado.TabIndex = 4;
            labelInfoSeleccionado.Text = "Seleccione un backup para ver más detalles";
            // 
            // groupBoxNuevoBackup
            // 
            groupBoxNuevoBackup.Controls.Add(labelDescripcion);
            groupBoxNuevoBackup.Controls.Add(textBoxDescripcion);
            groupBoxNuevoBackup.Controls.Add(btnCrearBackup);
            groupBoxNuevoBackup.Location = new Point(18, 16);
            groupBoxNuevoBackup.Margin = new Padding(3, 4, 3, 4);
            groupBoxNuevoBackup.Name = "groupBoxNuevoBackup";
            groupBoxNuevoBackup.Padding = new Padding(3, 4, 3, 4);
            groupBoxNuevoBackup.Size = new Size(460, 120);
            groupBoxNuevoBackup.TabIndex = 1;
            groupBoxNuevoBackup.TabStop = false;
            groupBoxNuevoBackup.Text = "Crear Nuevo Backup";
            // 
            // groupBoxOpciones
            // 
            groupBoxOpciones.Controls.Add(btnSalir);
            groupBoxOpciones.Controls.Add(btnRestaurar);
            groupBoxOpciones.Controls.Add(btnEliminar);
            groupBoxOpciones.Controls.Add(btnRecargar);
            groupBoxOpciones.Controls.Add(btnVerArchivos);
            groupBoxOpciones.Controls.Add(btnLimpiarAntiguos);
            groupBoxOpciones.Location = new Point(484, 16);
            groupBoxOpciones.Margin = new Padding(3, 4, 3, 4);
            groupBoxOpciones.Name = "groupBoxOpciones";
            groupBoxOpciones.Padding = new Padding(3, 4, 3, 4);
            groupBoxOpciones.Size = new Size(620, 120);
            groupBoxOpciones.TabIndex = 2;
            groupBoxOpciones.TabStop = false;
            groupBoxOpciones.Text = "Opciones";
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(508, 40);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(90, 53);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // groupBoxInformacion
            // 
            groupBoxInformacion.Controls.Add(labelTotalBackups);
            groupBoxInformacion.Controls.Add(labelTamanioTotal);
            groupBoxInformacion.Controls.Add(labelUltimoBackup);
            groupBoxInformacion.Location = new Point(18, 144);
            groupBoxInformacion.Margin = new Padding(3, 4, 3, 4);
            groupBoxInformacion.Name = "groupBoxInformacion";
            groupBoxInformacion.Padding = new Padding(3, 4, 3, 4);
            groupBoxInformacion.Size = new Size(1086, 80);
            groupBoxInformacion.TabIndex = 3;
            groupBoxInformacion.TabStop = false;
            groupBoxInformacion.Text = "Información";
            // 
            // FormBackup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1125, 749);
            Controls.Add(labelInfoSeleccionado);
            Controls.Add(groupBoxInformacion);
            Controls.Add(groupBoxOpciones);
            Controls.Add(groupBoxNuevoBackup);
            Controls.Add(dgvBackups);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormBackup";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestión de Backups";
            ((System.ComponentModel.ISupportInitialize)dgvBackups).EndInit();
            groupBoxNuevoBackup.ResumeLayout(false);
            groupBoxNuevoBackup.PerformLayout();
            groupBoxOpciones.ResumeLayout(false);
            groupBoxInformacion.ResumeLayout(false);
            groupBoxInformacion.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private Button btnSalir;
    }
}
