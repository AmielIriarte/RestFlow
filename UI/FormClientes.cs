using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormClientes : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormClientes(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Gestión de Clientes";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Clientes",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
