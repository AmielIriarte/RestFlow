using System;
using System.Windows.Forms;
using BE;

namespace UI
{
    public partial class FormOrdenesCompra : FormUtils
    {
        private readonly UsuarioBE _usuario;

        public FormOrdenesCompra(UsuarioBE usuario)
        {
            _usuario = usuario;
            InitializeComponent();
        }
    }
}
