using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormPagos : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormPagos(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Gestión de Pagos";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Pagos",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
