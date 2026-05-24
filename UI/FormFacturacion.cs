using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormFacturacion : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormFacturacion(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Gestión de Facturación";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Facturación",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
