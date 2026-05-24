using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormReportes : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormReportes(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Gestión de Reportes";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Reportes",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
