using CTRL_UI;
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
            try
            {   // Configuración de la aplicación para WindowsForms
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Inicializo el sistema y asegurar los XML base.
                var ctrlSistema = new CtrlSistema();
                ctrlSistema.InicializarSistema();

                // Muestro el formulario de login
                using (var login = new FormLogin())
                {
                    if (login.ShowDialog() == DialogResult.OK && login.UsuarioLogueado != null)
                    {
                        // Si es correcto el login, muestro la ventana principal
                        Application.Run(new FormMenuPrincipal(login.UsuarioLogueado));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al iniciar la aplicación: {ex.Message}", "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

