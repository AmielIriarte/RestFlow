using System;
using MaterialSkin.Controls;

namespace UI
{
    public partial class FormUsuarios : MaterialForm
    {
        public FormUsuarios()
        {
            InitializeComponent();
            RestFlowUserControl.ConfigurarFormulario(this);
            CargarControl();
        }

        private void CargarControl()
        {
            panelHost.SuspendLayout();
            panelHost.Controls.Clear();
            panelHost.Controls.Add(new UserControlUsuarios()
            {
                Dock = System.Windows.Forms.DockStyle.Fill
            });
            panelHost.ResumeLayout(true);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RestFlowUserControl.AplicarEstilosFormulario(this);
        }
    }
}
