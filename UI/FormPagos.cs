using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormPagos : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormPagos(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
