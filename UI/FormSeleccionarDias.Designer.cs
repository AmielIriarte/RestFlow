using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class FormSeleccionarDias
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.NumericUpDown numericUpDownDias;
        private System.Windows.Forms.Label labelDias;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancelar;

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
            numericUpDownDias = new NumericUpDown();
            labelDias = new Label();
            btnOK = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDias).BeginInit();
            SuspendLayout();
            // 
            // numericUpDownDias
            // 
            numericUpDownDias.Location = new Point(66, 59);
            numericUpDownDias.Margin = new Padding(3, 4, 3, 4);
            numericUpDownDias.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownDias.Name = "numericUpDownDias";
            numericUpDownDias.Size = new Size(75, 27);
            numericUpDownDias.TabIndex = 1;
            numericUpDownDias.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // labelDias
            // 
            labelDias.AutoSize = true;
            labelDias.Location = new Point(14, 27);
            labelDias.Name = "labelDias";
            labelDias.Size = new Size(237, 20);
            labelDias.TabIndex = 0;
            labelDias.Text = "Eliminar backups más antiguos de:";
            // 
            // btnOK
            // 
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new Point(73, 106);
            btnOK.Margin = new Padding(3, 4, 3, 4);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(86, 31);
            btnOK.TabIndex = 2;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(165, 106);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(86, 31);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 61);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 4;
            label1.Text = "dìas:";
            // 
            // FormSeleccionarDias
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(269, 150);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnOK);
            Controls.Add(numericUpDownDias);
            Controls.Add(labelDias);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormSeleccionarDias";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Seleccionar Días";
            ((System.ComponentModel.ISupportInitialize)numericUpDownDias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label label1;
    }
}
