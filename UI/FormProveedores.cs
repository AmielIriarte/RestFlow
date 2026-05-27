using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormProveedores : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormProveedores(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
