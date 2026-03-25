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
        {   // Leo los datos de los textbox
            string usuario = textBoxUsuario.Text;
            string clave = textBoxClave.Text;
            // Valido el login
            bool logueado = false;
            try
            {
                logueado = loginControl.ValidarLogin(usuario, clave);
                if (loginControl.ValidarLogin(usuario, clave))
                {
                    Utils.MsgInfo("Éxito", "Inicio de sesión exitosa.");
                    Logueado = true;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    Utils.MsgError("Error de Login", "Usuario o clave incorrectos.");
                }
            }
            catch (Exception ex) { MessageBox.Show("Error de Login: " + ex.Message, "Error"); }
        }
    }
}
