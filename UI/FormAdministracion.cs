using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormAdministracion : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormAdministracion(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
