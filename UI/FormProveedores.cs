using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormProveedores : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormProveedores(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Gestión de Proveedores";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Proveedores",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
