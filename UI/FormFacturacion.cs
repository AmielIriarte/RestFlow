using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormFacturacion : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormFacturacion(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
