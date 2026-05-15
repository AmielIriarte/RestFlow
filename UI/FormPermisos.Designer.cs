namespace UI
{
    partial class FormPermisos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // Crear controles
            var label1 = new System.Windows.Forms.Label();
            var label2 = new System.Windows.Forms.Label();
            var label3 = new System.Windows.Forms.Label();
            var label4 = new System.Windows.Forms.Label();
            var label5 = new System.Windows.Forms.Label();
            var label6 = new System.Windows.Forms.Label();

            textBoxIdUsuario = new System.Windows.Forms.TextBox();
            textBoxNombreUsuario = new System.Windows.Forms.TextBox();
            textBoxClaveUsuario = new System.Windows.Forms.TextBox();
            textBoxTelefono = new System.Windows.Forms.TextBox();
            textBoxClaveDesencriptada = new System.Windows.Forms.TextBox();

            checkBoxEnriptarDesencriptar = new System.Windows.Forms.CheckBox();
            checkBoxActivo = new System.Windows.Forms.CheckBox();

            btnAgregarUsuario = new System.Windows.Forms.Button();
            btnModificarUsuario = new System.Windows.Forms.Button();
            btnEliminarUsuario = new System.Windows.Forms.Button();

            comboBoxRol = new System.Windows.Forms.ComboBox();
            treeViewUsuarios = new System.Windows.Forms.TreeView();
            treeViewRolesPermisosUsuario = new System.Windows.Forms.TreeView();

            var groupBox1 = new System.Windows.Forms.GroupBox();
            var groupBox2 = new System.Windows.Forms.GroupBox();
            var groupBox3 = new System.Windows.Forms.GroupBox();

            // GroupBox1: Datos del Usuario
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(12, 30);
            label1.Text = "ID:";

            textBoxIdUsuario.Location = new System.Drawing.Point(60, 27);
            textBoxIdUsuario.Width = 60;
            textBoxIdUsuario.ReadOnly = true;

            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(12, 63);
            label2.Text = "Nombre:";

            textBoxNombreUsuario.Location = new System.Drawing.Point(60, 60);
            textBoxNombreUsuario.Width = 150;

            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(12, 96);
            label3.Text = "Contraseña:";

            textBoxClaveUsuario.Location = new System.Drawing.Point(60, 93);
            textBoxClaveUsuario.Width = 150;
            textBoxClaveUsuario.ReadOnly = true;

            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(12, 129);
            label4.Text = "Teléfono:";

            textBoxTelefono.Location = new System.Drawing.Point(60, 126);
            textBoxTelefono.Width = 150;

            checkBoxEnriptarDesencriptar.AutoSize = true;
            checkBoxEnriptarDesencriptar.Location = new System.Drawing.Point(12, 162);
            checkBoxEnriptarDesencriptar.Text = "Mostrar Contraseña (Desencriptar)";

            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(12, 195);
            label5.Text = "Contraseña Desencriptada:";

            textBoxClaveDesencriptada.Location = new System.Drawing.Point(12, 218);
            textBoxClaveDesencriptada.Width = 198;
            textBoxClaveDesencriptada.Height = 30;
            textBoxClaveDesencriptada.ReadOnly = true;

            checkBoxActivo.AutoSize = true;
            checkBoxActivo.Location = new System.Drawing.Point(12, 255);
            checkBoxActivo.Text = "Activo";
            checkBoxActivo.Checked = true;

            groupBox1.Text = "Detalles del Usuario";
            groupBox1.Location = new System.Drawing.Point(10, 10);
            groupBox1.Size = new System.Drawing.Size(220, 280);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBoxIdUsuario);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBoxNombreUsuario);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBoxClaveUsuario);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(textBoxTelefono);
            groupBox1.Controls.Add(checkBoxEnriptarDesencriptar);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBoxClaveDesencriptada);
            groupBox1.Controls.Add(checkBoxActivo);

            // GroupBox2: Botones de Acción
            btnAgregarUsuario.Location = new System.Drawing.Point(12, 30);
            btnAgregarUsuario.Text = "? Agregar Usuario";
            btnAgregarUsuario.Width = 200;

            btnModificarUsuario.Location = new System.Drawing.Point(12, 70);
            btnModificarUsuario.Text = "?? Modificar Usuario";
            btnModificarUsuario.Width = 200;

            btnEliminarUsuario.Location = new System.Drawing.Point(12, 110);
            btnEliminarUsuario.Text = "??? Desactivar Usuario";
            btnEliminarUsuario.Width = 200;

            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(12, 155);
            label6.Text = "Rol por defecto:";

            comboBoxRol.Location = new System.Drawing.Point(12, 180);
            comboBoxRol.Width = 200;

            groupBox2.Text = "Operaciones";
            groupBox2.Location = new System.Drawing.Point(10, 300);
            groupBox2.Size = new System.Drawing.Size(220, 220);
            groupBox2.Controls.Add(btnAgregarUsuario);
            groupBox2.Controls.Add(btnModificarUsuario);
            groupBox2.Controls.Add(btnEliminarUsuario);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(comboBoxRol);

            // GroupBox3: Lista de Usuarios
            treeViewUsuarios.Location = new System.Drawing.Point(12, 30);
            treeViewUsuarios.Size = new System.Drawing.Size(300, 250);

            groupBox3.Text = "Usuarios del Sistema";
            groupBox3.Location = new System.Drawing.Point(240, 10);
            groupBox3.Size = new System.Drawing.Size(325, 300);
            groupBox3.Controls.Add(treeViewUsuarios);

            // GroupBox4: Permisos del Usuario
            treeViewRolesPermisosUsuario.Location = new System.Drawing.Point(12, 30);
            treeViewRolesPermisosUsuario.Size = new System.Drawing.Size(300, 250);

            var groupBox4 = new System.Windows.Forms.GroupBox();
            groupBox4.Text = "Permisos/Roles del Usuario Seleccionado";
            groupBox4.Location = new System.Drawing.Point(240, 320);
            groupBox4.Size = new System.Drawing.Size(325, 300);
            groupBox4.Controls.Add(treeViewRolesPermisosUsuario);

            // Configurar Form
            this.ClientSize = new System.Drawing.Size(580, 640);
            this.Text = "Gestión de Usuarios y Permisos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            this.Controls.Add(groupBox1);
            this.Controls.Add(groupBox2);
            this.Controls.Add(groupBox3);
            this.Controls.Add(groupBox4);
        }

        private System.Windows.Forms.TextBox textBoxIdUsuario;
        private System.Windows.Forms.TextBox textBoxNombreUsuario;
        private System.Windows.Forms.TextBox textBoxClaveUsuario;
        private System.Windows.Forms.TextBox textBoxTelefono;
        private System.Windows.Forms.TextBox textBoxClaveDesencriptada;
        private System.Windows.Forms.CheckBox checkBoxEnriptarDesencriptar;
        private System.Windows.Forms.CheckBox checkBoxActivo;
        private System.Windows.Forms.Button btnAgregarUsuario;
        private System.Windows.Forms.Button btnModificarUsuario;
        private System.Windows.Forms.Button btnEliminarUsuario;
        private System.Windows.Forms.ComboBox comboBoxRol;
        private System.Windows.Forms.TreeView treeViewUsuarios;
        private System.Windows.Forms.TreeView treeViewRolesPermisosUsuario;
    }
}
