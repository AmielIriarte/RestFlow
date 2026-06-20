using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class UserControlProveedores : RestFlowUserControl
    {
        public UserControlProveedores()
        {
            InitializeComponent();
        }

        private readonly UsuarioBE _usuario;

        public UserControlProveedores(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}

