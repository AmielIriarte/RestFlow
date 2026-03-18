namespace UI
{
    public static class Utils
    {
        public static void MsgError(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public static void MsgInfo(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public static void Login()
        {
            FormLogin formLogin = new FormLogin();
            Application.Run(formLogin);
            if (formLogin.Logueado == false)
            {
                Application.Exit();
            }
        }
    }
}
