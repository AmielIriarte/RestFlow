using CTRL_UI;

namespace UI
{
    public partial class FormLogin : Form
    {
        CtrlLogin loginControl = new CtrlLogin();
        public FormLogin()
        {
            InitializeComponent();
        }
        public bool Logueado { get; set; } = false;

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = textBoxUsuario.Text;
            string clave = textBoxClave.Text;

            if (loginControl.ValidarLogin(usuario, clave))
            {
                Utils.MsgInfo("Éxito", "Inicio de sesión exitosa.");
                Logueado = true;
                Application.Exit();
            }
            else
            {
                Utils.MsgError("Error de Login", "Usuario o clave incorrectos.");
            }
        }
    }
}
