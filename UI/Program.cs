using CTRL_UI;
using System;
using System.Windows.Forms;

namespace UI
{
    internal static class Program
    {
        private static readonly bool DEBUG = true;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Inicializar el sistema (crear usuario admin si no existe)
                var ctrlSistema = new CtrlSistema();
                ctrlSistema.InicializarSistema();

                // Login: si estamos en DEBUG, saltea el login e ingresa como admin
                var login = new FormLogin();
                if (DEBUG)
                {
                    Application.Run(new FormMenuPrincipal(login.getAdminLog()));
                }
                // Mostrar login
                else if (login.ShowDialog() == DialogResult.OK && login.UsuarioLogueado != null)
                {
                    Application.Run(new FormMenuPrincipal(login.UsuarioLogueado));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar la aplicaci�n: {ex.Message}", "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

