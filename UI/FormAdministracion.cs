using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormAdministracion : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormAdministracion(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Administración";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Administración",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
