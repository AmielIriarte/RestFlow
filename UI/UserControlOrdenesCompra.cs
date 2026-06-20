using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class UserControlOrdenesCompra : RestFlowUserControl
    {
        public UserControlOrdenesCompra()
        {
            InitializeComponent();
        }

        private readonly UsuarioBE _usuario;

        public UserControlOrdenesCompra(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}

