using System;
using System.Windows.Forms;
using BLL;
using Services;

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
            {
                Test();

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Inicializar el sistema (crear usuario admin si no existe)
                var inicializador = new InicializadorSistema();
                inicializador.InicializarSistema();

                // Mostrar login
                var login = new FormLogin();
                if (login.ShowDialog() == DialogResult.OK && login.UsuarioLogueado != null)
                {
                    Application.Run(new FormMenuPrincipal(login.UsuarioLogueado));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar la aplicación: {ex.Message}", "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void Test()
        {
            bool enable = false;

            if (!enable) return;

            TestFunc();
        }
        private static void TestFunc()
        {
            var pass = Encriptacion.Encriptar("Amiel1234");
            var des = Encriptacion.Desencriptar(pass);
        }
    }
}
