using System;
using System.Windows.Forms;
using CTRL_UI;
using BE;
using MaterialSkin.Controls;

namespace UI
{
    public partial class FormLogin : MaterialForm
    {
        private readonly CtrlLogin loginControl = new CtrlLogin();

        public FormLogin()
        {
            InitializeComponent();
            RestFlowUserControl.ConfigurarFormulario(this);
            AcceptButton = btnIngresar;
            StartPosition = FormStartPosition.CenterScreen;
        }

        public bool Logueado { get; private set; }

        public UsuarioBE UsuarioLogueado { get; private set; }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                var usuario = loginControl.ValidarLogin(textBoxUsuario.Text, textBoxClave.Text);

                if (usuario != null)
                {
                    UsuarioLogueado = usuario;
                    Logueado = true;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    RestFlowUserControl.MsgError("Error", "Usuario o clave incorrectos");
                    textBoxClave.Clear();
                    textBoxClave.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de Login: " + ex.Message, "Error");
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RestFlowUserControl.AplicarEstilosFormulario(this);
        }

        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            textBoxClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
        }
    }
}
