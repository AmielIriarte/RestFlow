using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormClientes : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormClientes(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
