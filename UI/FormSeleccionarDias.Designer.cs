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
            this.numericUpDownDias = new System.Windows.Forms.NumericUpDown();
            this.labelDias = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDias)).BeginInit();
            this.SuspendLayout();

            // labelDias
            this.labelDias.AutoSize = true;
            this.labelDias.Location = new System.Drawing.Point(12, 20);
            this.labelDias.Name = "labelDias";
            this.labelDias.Size = new System.Drawing.Size(200, 15);
            this.labelDias.TabIndex = 0;
            this.labelDias.Text = "Eliminar backups más antiguos de (días):";

            // numericUpDownDias
            this.numericUpDownDias.Location = new System.Drawing.Point(12, 50);
            this.numericUpDownDias.Name = "numericUpDownDias";
            this.numericUpDownDias.Size = new System.Drawing.Size(100, 23);
            this.numericUpDownDias.TabIndex = 1;
            this.numericUpDownDias.Minimum = 1;
            this.numericUpDownDias.Value = 30;

            // btnOK
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(70, 100);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += (sender, e) =>
            {
                DiasSeleccionados = (int)numericUpDownDias.Value;
            };

            // btnCancelar
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(150, 100);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;

            // FormSeleccionarDias
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(245, 140);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.numericUpDownDias);
            this.Controls.Add(this.labelDias);
            this.Name = "FormSeleccionarDias";
            this.Text = "Seleccionar Días";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDias)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
