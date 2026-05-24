using System.Windows.Forms;
using BE;

namespace UI
{
    public class FormReservas : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormReservas(UsuarioBE usuario)
        {
            _usuario = usuario;
            Text = "Gestión de Reservas";
            StartPosition = FormStartPosition.CenterParent;
            Width = 800;
            Height = 500;

            var lbl = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Módulo de Reservas",
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}
