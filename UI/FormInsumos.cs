using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormInsumos : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormInsumos(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Gestión de Insumos";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Insumos",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
