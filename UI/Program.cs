using BE;
using BLL;
using Services;
using System;
using System.Collections.Generic;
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
                Test();

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Inicializar el sistema (crear usuario admin si no existe)
                var inicializador = new InicializadorSistema();
                inicializador.InicializarSistema();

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
                MessageBox.Show($"Error al iniciar la aplicación: {ex.Message}", "Error Fatal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void Test()
        {
            bool enable = false;

            if (!DEBUG || !enable) return;
            TestFunc();
        }
        private static void TestFunc()
        {
            var pass = Encriptacion.Encriptar("Amiel1234");
            var des = Encriptacion.Desencriptar(pass);
        }
    }
}
