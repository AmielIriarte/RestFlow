using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormMesas : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormMesas(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Gestión de Mesas";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Mesas",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
