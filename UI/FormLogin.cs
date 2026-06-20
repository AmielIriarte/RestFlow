using System;
using System.Windows.Forms;
using CTRL_UI;
using BE;

namespace UI
{
    public partial class FormLogin : FormUtils
    {
        private readonly CtrlLogin loginControl = new CtrlLogin();

        public FormLogin()
        {
            InitializeComponent();
            AcceptButton = btnIngresar;
            StartPosition = FormStartPosition.CenterScreen;
        }

        public bool Logueado { get; private set; }

        public UsuarioBE getAdminLog() // TODO : Eliminar metodo al finalizar pruebas
        {
            var usuario = loginControl.ValidarLogin("Usuario1", "a");
            return usuario;
        }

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
                    MsgInfo("Éxito", $"Bienvenido {usuario.Nombre}");
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                MsgError("Error", "Usuario o clave incorrectos");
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
