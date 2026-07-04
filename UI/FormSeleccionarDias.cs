using MaterialSkin.Controls;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FormSeleccionarDias : MaterialForm
    {
        public int DiasSeleccionados { get; set; } = 1;

        public FormSeleccionarDias()
        {
            InitializeComponent();
            RestFlowUserControl.ConfigurarFormulario(this);
            numericUpDownDias.Value = 1;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DiasSeleccionados = (int)numericUpDownDias.Value;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RestFlowUserControl.AplicarEstilosFormulario(this);
        }
    }
}

