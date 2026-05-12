using System;
using System.Windows.Forms;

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
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var login = new FormLogin();
            if (login.ShowDialog() == DialogResult.OK && login.UsuarioLogueado != null)
            {
                Application.Run(new FormMenuPrincipal(login.UsuarioLogueado));
            }
        }
    }
}
