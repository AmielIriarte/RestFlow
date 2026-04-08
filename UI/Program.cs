namespace UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var login = new FormLogin();
            if (login.ShowDialog() == DialogResult.OK && login.UsuarioLogueado is not null)
            {
                Application.Run(new FormMenuPrincipal(login.UsuarioLogueado));
            }
        }
    }
}
