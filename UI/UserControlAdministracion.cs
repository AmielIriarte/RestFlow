using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class UserControlAdministracion : RestFlowUserControl
    {
        public UserControlAdministracion()
        {
            InitializeComponent();
        }

        private readonly UsuarioBE _usuario;

        public UserControlAdministracion(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}

