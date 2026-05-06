using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FormSeleccionarDias : Form
    {
        public int DiasSeleccionados { get; set; } = 30;

        public FormSeleccionarDias()
        {
            InitializeComponent();
            numericUpDownDias.Value = 30;
        }
    }
}
