using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormOrdenesCompra : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormOrdenesCompra(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Órdenes de Compra";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Órdenes de Compra",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
