using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormMesas : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormMesas(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
