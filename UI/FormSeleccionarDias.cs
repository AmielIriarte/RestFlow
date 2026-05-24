using System;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FormSeleccionarDias : FormUtils
    {
        public int DiasSeleccionados { get; set; } = 1;

        public FormSeleccionarDias()
        {
            InitializeComponent();
            numericUpDownDias.Value = 1;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DiasSeleccionados = (int)numericUpDownDias.Value;
        }
    }
}
