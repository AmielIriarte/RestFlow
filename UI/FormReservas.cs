using BE;

namespace UI
{
    public partial class FormReservas : FormUtils
    {
        public FormReservas(UsuarioBE usuario)
        {
            InitializeComponent();

            var control = new UserControlReservas(usuario);
            control.CerrarSolicitado += (sender, e) => Close();
            Controls.Add(control);
        }
    }
}
