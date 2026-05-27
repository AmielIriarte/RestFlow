using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormInsumos : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormInsumos(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
