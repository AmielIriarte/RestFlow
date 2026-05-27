using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormPedidos : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormPedidos(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
