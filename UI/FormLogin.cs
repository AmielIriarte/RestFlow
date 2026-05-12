using System;
using System.Windows.Forms;
using CTRL_UI;
using BE;

namespace UI
{
    public partial class FormLogin : Form
    {
        private readonly CtrlLogin loginControl = new CtrlLogin();

        public FormLogin()
        {
            InitializeComponent();
            AcceptButton = btnIngresar;
            StartPosition = FormStartPosition.CenterScreen;
        }

        public bool Logueado { get; private set; }
        public UsuarioBE? UsuarioLogueado { get; private set; }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                var usuario = loginControl.ValidarLogin(textBoxUsuario.Text, textBoxClave.Text);

                if (usuario != null)
                {
                    UsuarioLogueado = usuario;
                    Logueado = true;
                    Utils.MsgInfo("Éxito", $"Bienvenido {usuario.Nombre}");
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                Utils.MsgError("Error", "Usuario o clave incorrectos");
                textBoxClave.Clear();
                textBoxClave.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de Login: " + ex.Message, "Error");
            }
        }
    }
}
