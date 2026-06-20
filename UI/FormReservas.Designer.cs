namespace UI
{
    partial class FormReservas
    {
        private System.ComponentModel.IContainer components = null;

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
            SuspendLayout();

            AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            ClientSize = new System.Drawing.Size(1400, 802);
            Name = "FormReservas";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Gestion de Reservas";

            ResumeLayout(false);
        }
    }
}
