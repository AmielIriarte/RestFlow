using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormPedidos : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormPedidos(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Gestión de Pedidos";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Pedidos",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
