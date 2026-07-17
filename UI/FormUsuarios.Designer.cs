using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class FormUsuarios
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHost;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHost = new Panel();
            this.SuspendLayout();
            // 
            // panelHost
            // 
            this.panelHost.Dock = DockStyle.Fill;
            this.panelHost.Location = new Point(3, 64);
            this.panelHost.Name = "panelHost";
            this.panelHost.Size = new Size(874, 497);
            this.panelHost.TabIndex = 0;
            // 
            // FormUsuarios
            // 
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(880, 564);
            this.Controls.Add(this.panelHost);
            this.MinimumSize = new Size(880, 564);
            this.Name = "FormUsuarios";
            this.Padding = new Padding(3, 64, 3, 3);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Gestion de usuarios";
            this.ResumeLayout(false);
        }
    }
}
