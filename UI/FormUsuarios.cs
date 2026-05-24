using BE;
using CTRL_UI;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormUsuarios : FormUtils
    {
        private readonly CtrlPermisos _ctrlPermisos;
        private readonly UsuarioBE _usuarioAdmin;

        private UsuarioBE _usuarioSeleccionado;
        private Rol _rolSeleccionado;
        private PermisoSimple _permisoSeleccionado;

        public FormUsuarios()
        {
            InitializeComponent();
        }

        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxNombreUsuario.Text))
                {
                    MsgError("Validación", "El nombre del usuario no puede estar vacío.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxClaveUsuario.Text) || textBoxClaveUsuario.Text.Length < 4)
                {
                    MsgError("Validación", "La contraseña debe tener al menos 4 caracteres.");
                    return;
                }

                _ctrlPermisos.CrearUsuario(
                    textBoxNombreUsuario.Text,
                    textBox1.Text,
                    textBoxClaveUsuario.Text,
                    new List<PermisoComponent>()
                );

                MsgInfo("Éxito", "Usuario creado correctamente.");
                //CargarDatos();
                //LimpiarCampos();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al crear usuario: {ex.Message}");
            }
        }
    }
}
