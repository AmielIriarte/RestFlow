using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormStock : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormStock(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
