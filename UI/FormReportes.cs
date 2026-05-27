using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormReportes : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormReportes(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
