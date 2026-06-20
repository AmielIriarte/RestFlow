using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class UserControlReportes : RestFlowUserControl
    {
        public UserControlReportes()
        {
            InitializeComponent();
        }

        private readonly UsuarioBE _usuario;

        public UserControlReportes(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}

