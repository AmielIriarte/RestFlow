using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormStock : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormStock(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Gestión de Stock";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Stock",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
