using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class FormUsuarios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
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

        #endregion

        private Panel panelHost;
    }
}
