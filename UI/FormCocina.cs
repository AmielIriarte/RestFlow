using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormCocina : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormCocina(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
