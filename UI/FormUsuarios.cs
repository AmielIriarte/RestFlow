using System;
using BE;
using MaterialSkin.Controls;

namespace UI
{
    public partial class FormUsuarios : MaterialForm
    {
        private readonly UsuarioBE _usuarioAdmin;

        public FormUsuarios(UsuarioBE usuarioAdmin)
        {
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
            InitializeComponent();
            RestFlowUserControl.ConfigurarFormulario(this);
            CargarControl();
        }

        private void CargarControl()
        {
            panelHost.SuspendLayout();
            panelHost.Controls.Clear();
            panelHost.Controls.Add(new UserControlUsuarios(_usuarioAdmin)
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
