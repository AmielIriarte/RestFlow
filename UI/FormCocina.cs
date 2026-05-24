using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormCocina : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormCocina(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Gestión de Cocina";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Cocina",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
