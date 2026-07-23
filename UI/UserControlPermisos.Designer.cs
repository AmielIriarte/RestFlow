using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class UserControlPermisos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxIdUsuario = new System.Windows.Forms.TextBox();
            this.label1 = new MaterialSkin.Controls.MaterialLabel();
            this.label2 = new MaterialSkin.Controls.MaterialLabel();
            this.textBoxNombreUsuario = new System.Windows.Forms.TextBox();
            this.label3 = new MaterialSkin.Controls.MaterialLabel();
            this.textBoxClaveUsuario = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBoxTelefono = new System.Windows.Forms.TextBox();
            this.label7 = new MaterialSkin.Controls.MaterialLabel();
            this.checkBoxEnriptarDesencriptar = new MaterialSkin.Controls.MaterialCheckbox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnEliminarRol = new MaterialSkin.Controls.MaterialButton();
            this.btnModificarRol = new MaterialSkin.Controls.MaterialButton();
            this.btnAgregarRol = new MaterialSkin.Controls.MaterialButton();
            this.textBoxIdRol = new System.Windows.Forms.TextBox();
            this.label5 = new MaterialSkin.Controls.MaterialLabel();
            this.label6 = new MaterialSkin.Controls.MaterialLabel();
            this.textBoxNombreRol = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.textBoxIdPermiso = new System.Windows.Forms.TextBox();
            this.label4 = new MaterialSkin.Controls.MaterialLabel();
            this.label8 = new MaterialSkin.Controls.MaterialLabel();
            this.textBoxNombrePermiso = new System.Windows.Forms.TextBox();
            this.treeViewUsuarios = new System.Windows.Forms.TreeView();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.treeViewRoles = new System.Windows.Forms.TreeView();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.treeViewPermisos = new System.Windows.Forms.TreeView();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.treeViewPermisosPorRol = new System.Windows.Forms.TreeView();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.treeViewRolesPermisosUsuario = new System.Windows.Forms.TreeView();
            this.groupBox9 = new System.Windows.Forms.GroupBox();
            this.btnQuitarRolAUsuario = new MaterialSkin.Controls.MaterialButton();
            this.btnAgregarRolAUsuario = new MaterialSkin.Controls.MaterialButton();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.btnQuitarPermisoAUsuario = new MaterialSkin.Controls.MaterialButton();
            this.btnAgregarPermisoAUsuario = new MaterialSkin.Controls.MaterialButton();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.comboBoxRolComponente = new System.Windows.Forms.ComboBox();
            this.labelRolComponente = new MaterialSkin.Controls.MaterialLabel();
            this.btnQuitarPermisoARol = new MaterialSkin.Controls.MaterialButton();
            this.btnAsociarPermisoARol = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.groupBox13 = new System.Windows.Forms.GroupBox();
            this.object_7e4d9242_0672_4970_b979_c4d3a13d0fe6 = new UI.RestFlowUserControl();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.groupBox10.SuspendLayout();
            this.groupBox11.SuspendLayout();
            this.groupBox13.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBoxIdUsuario
            // 
            this.textBoxIdUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.textBoxIdUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxIdUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.textBoxIdUsuario.Location = new System.Drawing.Point(97, 22);
            this.textBoxIdUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxIdUsuario.Name = "textBoxIdUsuario";
            this.textBoxIdUsuario.ReadOnly = true;
            this.textBoxIdUsuario.Size = new System.Drawing.Size(55, 23);
            this.textBoxIdUsuario.TabIndex = 0;
            this.textBoxIdUsuario.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label1.Depth = 0;
            this.label1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(9, 24);
            this.label1.MouseState = MaterialSkin.MouseState.HOVER;
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(16, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label2.Depth = 0;
            this.label2.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(9, 51);
            this.label2.MouseState = MaterialSkin.MouseState.HOVER;
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 19);
            this.label2.TabIndex = 3;
            this.label2.Text = "Nombre";
            // 
            // textBoxNombreUsuario
            // 
            this.textBoxNombreUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.textBoxNombreUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxNombreUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.textBoxNombreUsuario.Location = new System.Drawing.Point(97, 50);
            this.textBoxNombreUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxNombreUsuario.Name = "textBoxNombreUsuario";
            this.textBoxNombreUsuario.ReadOnly = true;
            this.textBoxNombreUsuario.Size = new System.Drawing.Size(182, 23);
            this.textBoxNombreUsuario.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label3.Depth = 0;
            this.label3.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(9, 82);
            this.label3.MouseState = MaterialSkin.MouseState.HOVER;
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 19);
            this.label3.TabIndex = 5;
            this.label3.Text = "Contraseña";
            // 
            // textBoxClaveUsuario
            // 
            this.textBoxClaveUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.textBoxClaveUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxClaveUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.textBoxClaveUsuario.Location = new System.Drawing.Point(97, 79);
            this.textBoxClaveUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxClaveUsuario.Name = "textBoxClaveUsuario";
            this.textBoxClaveUsuario.ReadOnly = true;
            this.textBoxClaveUsuario.Size = new System.Drawing.Size(182, 23);
            this.textBoxClaveUsuario.TabIndex = 4;
            this.textBoxClaveUsuario.UseSystemPasswordChar = true;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox1.Controls.Add(this.textBoxTelefono);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.checkBoxEnriptarDesencriptar);
            this.groupBox1.Controls.Add(this.textBoxClaveUsuario);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBoxIdUsuario);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBoxNombreUsuario);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox1.Location = new System.Drawing.Point(68, 16);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(406, 147);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Usuario seleccionado";
            // 
            // textBoxTelefono
            // 
            this.textBoxTelefono.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.textBoxTelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxTelefono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.textBoxTelefono.Location = new System.Drawing.Point(97, 107);
            this.textBoxTelefono.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxTelefono.Name = "textBoxTelefono";
            this.textBoxTelefono.ReadOnly = true;
            this.textBoxTelefono.Size = new System.Drawing.Size(182, 23);
            this.textBoxTelefono.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label7.Depth = 0;
            this.label7.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label7.Location = new System.Drawing.Point(9, 110);
            this.label7.MouseState = MaterialSkin.MouseState.HOVER;
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 19);
            this.label7.TabIndex = 16;
            this.label7.Text = "Teléfono";
            // 
            // checkBoxEnriptarDesencriptar
            // 
            this.checkBoxEnriptarDesencriptar.AutoSize = true;
            this.checkBoxEnriptarDesencriptar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.checkBoxEnriptarDesencriptar.Depth = 0;
            this.checkBoxEnriptarDesencriptar.Enabled = false;
            this.checkBoxEnriptarDesencriptar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.checkBoxEnriptarDesencriptar.Location = new System.Drawing.Point(282, 73);
            this.checkBoxEnriptarDesencriptar.Margin = new System.Windows.Forms.Padding(0);
            this.checkBoxEnriptarDesencriptar.MouseLocation = new System.Drawing.Point(-1, -1);
            this.checkBoxEnriptarDesencriptar.MouseState = MaterialSkin.MouseState.HOVER;
            this.checkBoxEnriptarDesencriptar.Name = "checkBoxEnriptarDesencriptar";
            this.checkBoxEnriptarDesencriptar.ReadOnly = false;
            this.checkBoxEnriptarDesencriptar.Ripple = true;
            this.checkBoxEnriptarDesencriptar.Size = new System.Drawing.Size(90, 37);
            this.checkBoxEnriptarDesencriptar.TabIndex = 10;
            this.checkBoxEnriptarDesencriptar.Text = "Mostrar";
            this.checkBoxEnriptarDesencriptar.UseVisualStyleBackColor = false;
            this.checkBoxEnriptarDesencriptar.CheckedChanged += new System.EventHandler(this.checkBoxEnriptarDesencriptar_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox2.Controls.Add(this.btnEliminarRol);
            this.groupBox2.Controls.Add(this.btnModificarRol);
            this.groupBox2.Controls.Add(this.btnAgregarRol);
            this.groupBox2.Controls.Add(this.textBoxIdRol);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.textBoxNombreRol);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox2.Location = new System.Drawing.Point(486, 21);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(327, 145);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Rol";
            // 
            // btnEliminarRol
            // 
            this.btnEliminarRol.AutoSize = false;
            this.btnEliminarRol.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEliminarRol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnEliminarRol.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEliminarRol.Depth = 0;
            this.btnEliminarRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEliminarRol.HighEmphasis = true;
            this.btnEliminarRol.Icon = null;
            this.btnEliminarRol.Location = new System.Drawing.Point(219, 93);
            this.btnEliminarRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEliminarRol.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEliminarRol.Name = "btnEliminarRol";
            this.btnEliminarRol.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEliminarRol.Size = new System.Drawing.Size(88, 36);
            this.btnEliminarRol.TabIndex = 10;
            this.btnEliminarRol.Text = "Eliminar";
            this.btnEliminarRol.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEliminarRol.UseAccentColor = false;
            this.btnEliminarRol.UseVisualStyleBackColor = false;
            this.btnEliminarRol.Click += new System.EventHandler(this.btnEliminarRol_Click);
            // 
            // btnModificarRol
            // 
            this.btnModificarRol.AutoSize = false;
            this.btnModificarRol.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnModificarRol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnModificarRol.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnModificarRol.Depth = 0;
            this.btnModificarRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnModificarRol.HighEmphasis = true;
            this.btnModificarRol.Icon = null;
            this.btnModificarRol.Location = new System.Drawing.Point(112, 93);
            this.btnModificarRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnModificarRol.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnModificarRol.Name = "btnModificarRol";
            this.btnModificarRol.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnModificarRol.Size = new System.Drawing.Size(99, 36);
            this.btnModificarRol.TabIndex = 9;
            this.btnModificarRol.Text = "Modificar";
            this.btnModificarRol.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnModificarRol.UseAccentColor = false;
            this.btnModificarRol.UseVisualStyleBackColor = false;
            this.btnModificarRol.Click += new System.EventHandler(this.btnModificarRol_Click);
            // 
            // btnAgregarRol
            // 
            this.btnAgregarRol.AutoSize = false;
            this.btnAgregarRol.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAgregarRol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnAgregarRol.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAgregarRol.Depth = 0;
            this.btnAgregarRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAgregarRol.HighEmphasis = true;
            this.btnAgregarRol.Icon = null;
            this.btnAgregarRol.Location = new System.Drawing.Point(16, 93);
            this.btnAgregarRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAgregarRol.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAgregarRol.Name = "btnAgregarRol";
            this.btnAgregarRol.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAgregarRol.Size = new System.Drawing.Size(88, 36);
            this.btnAgregarRol.TabIndex = 8;
            this.btnAgregarRol.Text = "Agregar";
            this.btnAgregarRol.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAgregarRol.UseAccentColor = false;
            this.btnAgregarRol.UseVisualStyleBackColor = false;
            this.btnAgregarRol.Click += new System.EventHandler(this.btnAgregarRol_Click);
            // 
            // textBoxIdRol
            // 
            this.textBoxIdRol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.textBoxIdRol.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxIdRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.textBoxIdRol.Location = new System.Drawing.Point(81, 22);
            this.textBoxIdRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxIdRol.Name = "textBoxIdRol";
            this.textBoxIdRol.Size = new System.Drawing.Size(65, 23);
            this.textBoxIdRol.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label5.Depth = 0;
            this.label5.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label5.Location = new System.Drawing.Point(13, 26);
            this.label5.MouseState = MaterialSkin.MouseState.HOVER;
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(16, 19);
            this.label5.TabIndex = 1;
            this.label5.Text = "ID";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label6.Depth = 0;
            this.label6.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label6.Location = new System.Drawing.Point(13, 52);
            this.label6.MouseState = MaterialSkin.MouseState.HOVER;
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 19);
            this.label6.TabIndex = 3;
            this.label6.Text = "Nombre";
            // 
            // textBoxNombreRol
            // 
            this.textBoxNombreRol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.textBoxNombreRol.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxNombreRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.textBoxNombreRol.Location = new System.Drawing.Point(81, 50);
            this.textBoxNombreRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxNombreRol.Name = "textBoxNombreRol";
            this.textBoxNombreRol.Size = new System.Drawing.Size(196, 23);
            this.textBoxNombreRol.TabIndex = 2;
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox3.Controls.Add(this.textBoxIdPermiso);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.textBoxNombrePermiso);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox3.Location = new System.Drawing.Point(535, 193);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Size = new System.Drawing.Size(390, 86);
            this.groupBox3.TabIndex = 8;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Permiso seleccionado";
            // 
            // textBoxIdPermiso
            // 
            this.textBoxIdPermiso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.textBoxIdPermiso.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxIdPermiso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.textBoxIdPermiso.Location = new System.Drawing.Point(82, 20);
            this.textBoxIdPermiso.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxIdPermiso.Name = "textBoxIdPermiso";
            this.textBoxIdPermiso.ReadOnly = true;
            this.textBoxIdPermiso.Size = new System.Drawing.Size(65, 23);
            this.textBoxIdPermiso.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label4.Depth = 0;
            this.label4.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(14, 27);
            this.label4.MouseState = MaterialSkin.MouseState.HOVER;
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(16, 19);
            this.label4.TabIndex = 1;
            this.label4.Text = "ID";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label8.Depth = 0;
            this.label8.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label8.Location = new System.Drawing.Point(14, 51);
            this.label8.MouseState = MaterialSkin.MouseState.HOVER;
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(57, 19);
            this.label8.TabIndex = 3;
            this.label8.Text = "Nombre";
            // 
            // textBoxNombrePermiso
            // 
            this.textBoxNombrePermiso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.textBoxNombrePermiso.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxNombrePermiso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.textBoxNombrePermiso.Location = new System.Drawing.Point(82, 46);
            this.textBoxNombrePermiso.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxNombrePermiso.Name = "textBoxNombrePermiso";
            this.textBoxNombrePermiso.ReadOnly = true;
            this.textBoxNombrePermiso.Size = new System.Drawing.Size(285, 23);
            this.textBoxNombrePermiso.TabIndex = 2;
            // 
            // treeViewUsuarios
            // 
            this.treeViewUsuarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.treeViewUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.treeViewUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.treeViewUsuarios.Location = new System.Drawing.Point(6, 21);
            this.treeViewUsuarios.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewUsuarios.Name = "treeViewUsuarios";
            this.treeViewUsuarios.Size = new System.Drawing.Size(155, 403);
            this.treeViewUsuarios.TabIndex = 13;
            this.treeViewUsuarios.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeViewUsuarios_NodeMouseClick);
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox4.Controls.Add(this.treeViewUsuarios);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox4.Location = new System.Drawing.Point(8, 298);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Size = new System.Drawing.Size(168, 427);
            this.groupBox4.TabIndex = 14;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Usuarios";
            // 
            // groupBox5
            // 
            this.groupBox5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox5.Controls.Add(this.treeViewRoles);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox5.Location = new System.Drawing.Point(453, 298);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox5.Size = new System.Drawing.Size(211, 427);
            this.groupBox5.TabIndex = 15;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Roles";
            // 
            // treeViewRoles
            // 
            this.treeViewRoles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.treeViewRoles.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.treeViewRoles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.treeViewRoles.Location = new System.Drawing.Point(6, 21);
            this.treeViewRoles.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewRoles.Name = "treeViewRoles";
            this.treeViewRoles.Size = new System.Drawing.Size(190, 403);
            this.treeViewRoles.TabIndex = 13;
            this.treeViewRoles.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeViewRoles_NodeMouseClick);
            // 
            // groupBox6
            // 
            this.groupBox6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox6.Controls.Add(this.treeViewPermisos);
            this.groupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox6.Location = new System.Drawing.Point(182, 297);
            this.groupBox6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox6.Size = new System.Drawing.Size(265, 427);
            this.groupBox6.TabIndex = 15;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Permisos simples";
            // 
            // treeViewPermisos
            // 
            this.treeViewPermisos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.treeViewPermisos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.treeViewPermisos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.treeViewPermisos.Location = new System.Drawing.Point(6, 21);
            this.treeViewPermisos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewPermisos.Name = "treeViewPermisos";
            this.treeViewPermisos.Size = new System.Drawing.Size(252, 403);
            this.treeViewPermisos.TabIndex = 13;
            this.treeViewPermisos.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeViewPermisos_NodeMouseClick);
            // 
            // groupBox7
            // 
            this.groupBox7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox7.Controls.Add(this.treeViewPermisosPorRol);
            this.groupBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox7.Location = new System.Drawing.Point(670, 298);
            this.groupBox7.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox7.Size = new System.Drawing.Size(225, 427);
            this.groupBox7.TabIndex = 15;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Permisos por Rol";
            // 
            // treeViewPermisosPorRol
            // 
            this.treeViewPermisosPorRol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.treeViewPermisosPorRol.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.treeViewPermisosPorRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.treeViewPermisosPorRol.Location = new System.Drawing.Point(6, 21);
            this.treeViewPermisosPorRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewPermisosPorRol.Name = "treeViewPermisosPorRol";
            this.treeViewPermisosPorRol.Size = new System.Drawing.Size(210, 403);
            this.treeViewPermisosPorRol.TabIndex = 13;
            this.treeViewPermisosPorRol.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeViewPermisosPorRol_NodeMouseClick);
            // 
            // groupBox8
            // 
            this.groupBox8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox8.Controls.Add(this.treeViewRolesPermisosUsuario);
            this.groupBox8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox8.Location = new System.Drawing.Point(901, 298);
            this.groupBox8.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox8.Size = new System.Drawing.Size(260, 427);
            this.groupBox8.TabIndex = 15;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Roles/Permisos de Usuario";
            // 
            // treeViewRolesPermisosUsuario
            // 
            this.treeViewRolesPermisosUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.treeViewRolesPermisosUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.treeViewRolesPermisosUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.treeViewRolesPermisosUsuario.Location = new System.Drawing.Point(6, 21);
            this.treeViewRolesPermisosUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewRolesPermisosUsuario.Name = "treeViewRolesPermisosUsuario";
            this.treeViewRolesPermisosUsuario.Size = new System.Drawing.Size(238, 403);
            this.treeViewRolesPermisosUsuario.TabIndex = 13;
            // 
            // groupBox9
            // 
            this.groupBox9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox9.Controls.Add(this.btnQuitarRolAUsuario);
            this.groupBox9.Controls.Add(this.btnAgregarRolAUsuario);
            this.groupBox9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox9.Location = new System.Drawing.Point(68, 172);
            this.groupBox9.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox9.Size = new System.Drawing.Size(207, 107);
            this.groupBox9.TabIndex = 16;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Roles a Usuario";
            // 
            // btnQuitarRolAUsuario
            // 
            this.btnQuitarRolAUsuario.AutoSize = false;
            this.btnQuitarRolAUsuario.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnQuitarRolAUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnQuitarRolAUsuario.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnQuitarRolAUsuario.Depth = 0;
            this.btnQuitarRolAUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnQuitarRolAUsuario.HighEmphasis = true;
            this.btnQuitarRolAUsuario.Icon = null;
            this.btnQuitarRolAUsuario.Location = new System.Drawing.Point(13, 63);
            this.btnQuitarRolAUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuitarRolAUsuario.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnQuitarRolAUsuario.Name = "btnQuitarRolAUsuario";
            this.btnQuitarRolAUsuario.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnQuitarRolAUsuario.Size = new System.Drawing.Size(188, 35);
            this.btnQuitarRolAUsuario.TabIndex = 10;
            this.btnQuitarRolAUsuario.Text = "Quitar rol";
            this.btnQuitarRolAUsuario.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnQuitarRolAUsuario.UseAccentColor = false;
            this.btnQuitarRolAUsuario.UseVisualStyleBackColor = false;
            this.btnQuitarRolAUsuario.Click += new System.EventHandler(this.btnQuitarRolAUsuario_Click);
            // 
            // btnAgregarRolAUsuario
            // 
            this.btnAgregarRolAUsuario.AutoSize = false;
            this.btnAgregarRolAUsuario.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAgregarRolAUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnAgregarRolAUsuario.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAgregarRolAUsuario.Depth = 0;
            this.btnAgregarRolAUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAgregarRolAUsuario.HighEmphasis = true;
            this.btnAgregarRolAUsuario.Icon = null;
            this.btnAgregarRolAUsuario.Location = new System.Drawing.Point(12, 21);
            this.btnAgregarRolAUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAgregarRolAUsuario.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAgregarRolAUsuario.Name = "btnAgregarRolAUsuario";
            this.btnAgregarRolAUsuario.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAgregarRolAUsuario.Size = new System.Drawing.Size(189, 36);
            this.btnAgregarRolAUsuario.TabIndex = 9;
            this.btnAgregarRolAUsuario.Text = "Agregar rol";
            this.btnAgregarRolAUsuario.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAgregarRolAUsuario.UseAccentColor = false;
            this.btnAgregarRolAUsuario.UseVisualStyleBackColor = false;
            this.btnAgregarRolAUsuario.Click += new System.EventHandler(this.btnAgregarRolAUsuario_Click);
            // 
            // groupBox10
            // 
            this.groupBox10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox10.Controls.Add(this.btnQuitarPermisoAUsuario);
            this.groupBox10.Controls.Add(this.btnAgregarPermisoAUsuario);
            this.groupBox10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox10.Location = new System.Drawing.Point(281, 172);
            this.groupBox10.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox10.Size = new System.Drawing.Size(248, 107);
            this.groupBox10.TabIndex = 17;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "Permisos a Usuario";
            // 
            // btnQuitarPermisoAUsuario
            // 
            this.btnQuitarPermisoAUsuario.AutoSize = false;
            this.btnQuitarPermisoAUsuario.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnQuitarPermisoAUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnQuitarPermisoAUsuario.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnQuitarPermisoAUsuario.Depth = 0;
            this.btnQuitarPermisoAUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnQuitarPermisoAUsuario.HighEmphasis = true;
            this.btnQuitarPermisoAUsuario.Icon = null;
            this.btnQuitarPermisoAUsuario.Location = new System.Drawing.Point(18, 63);
            this.btnQuitarPermisoAUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuitarPermisoAUsuario.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnQuitarPermisoAUsuario.Name = "btnQuitarPermisoAUsuario";
            this.btnQuitarPermisoAUsuario.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnQuitarPermisoAUsuario.Size = new System.Drawing.Size(214, 35);
            this.btnQuitarPermisoAUsuario.TabIndex = 10;
            this.btnQuitarPermisoAUsuario.Text = "Quitar permiso";
            this.btnQuitarPermisoAUsuario.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnQuitarPermisoAUsuario.UseAccentColor = false;
            this.btnQuitarPermisoAUsuario.UseVisualStyleBackColor = false;
            this.btnQuitarPermisoAUsuario.Click += new System.EventHandler(this.btnQuitarPermisoAUsuario_Click);
            // 
            // btnAgregarPermisoAUsuario
            // 
            this.btnAgregarPermisoAUsuario.AutoSize = false;
            this.btnAgregarPermisoAUsuario.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAgregarPermisoAUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnAgregarPermisoAUsuario.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAgregarPermisoAUsuario.Depth = 0;
            this.btnAgregarPermisoAUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAgregarPermisoAUsuario.HighEmphasis = true;
            this.btnAgregarPermisoAUsuario.Icon = null;
            this.btnAgregarPermisoAUsuario.Location = new System.Drawing.Point(18, 21);
            this.btnAgregarPermisoAUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAgregarPermisoAUsuario.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAgregarPermisoAUsuario.Name = "btnAgregarPermisoAUsuario";
            this.btnAgregarPermisoAUsuario.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAgregarPermisoAUsuario.Size = new System.Drawing.Size(214, 36);
            this.btnAgregarPermisoAUsuario.TabIndex = 9;
            this.btnAgregarPermisoAUsuario.Text = "Agregar permiso";
            this.btnAgregarPermisoAUsuario.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAgregarPermisoAUsuario.UseAccentColor = false;
            this.btnAgregarPermisoAUsuario.UseVisualStyleBackColor = false;
            this.btnAgregarPermisoAUsuario.Click += new System.EventHandler(this.btnAgregarPermisoAUsuario_Click);
            // 
            // groupBox11
            // 
            this.groupBox11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox11.Controls.Add(this.comboBoxRolComponente);
            this.groupBox11.Controls.Add(this.labelRolComponente);
            this.groupBox11.Controls.Add(this.btnQuitarPermisoARol);
            this.groupBox11.Controls.Add(this.btnAsociarPermisoARol);
            this.groupBox11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox11.Location = new System.Drawing.Point(816, 27);
            this.groupBox11.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox11.Size = new System.Drawing.Size(297, 162);
            this.groupBox11.TabIndex = 18;
            this.groupBox11.TabStop = false;
            this.groupBox11.Text = "Roles/Permisos a Rol";
            // 
            // comboBoxRolComponente
            // 
            this.comboBoxRolComponente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxRolComponente.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.comboBoxRolComponente.FormattingEnabled = true;
            this.comboBoxRolComponente.Location = new System.Drawing.Point(15, 44);
            this.comboBoxRolComponente.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxRolComponente.Name = "comboBoxRolComponente";
            this.comboBoxRolComponente.Size = new System.Drawing.Size(259, 25);
            this.comboBoxRolComponente.TabIndex = 8;
            this.comboBoxRolComponente.SelectedIndexChanged += new System.EventHandler(this.comboBoxRolComponente_SelectedIndexChanged);
            // 
            // labelRolComponente
            // 
            this.labelRolComponente.AutoSize = true;
            this.labelRolComponente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelRolComponente.Depth = 0;
            this.labelRolComponente.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelRolComponente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelRolComponente.Location = new System.Drawing.Point(6, 23);
            this.labelRolComponente.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelRolComponente.Name = "labelRolComponente";
            this.labelRolComponente.Size = new System.Drawing.Size(86, 19);
            this.labelRolComponente.TabIndex = 11;
            this.labelRolComponente.Text = "Rol a anidar";
            // 
            // btnQuitarPermisoARol
            // 
            this.btnQuitarPermisoARol.AutoSize = false;
            this.btnQuitarPermisoARol.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnQuitarPermisoARol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnQuitarPermisoARol.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnQuitarPermisoARol.Depth = 0;
            this.btnQuitarPermisoARol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnQuitarPermisoARol.HighEmphasis = true;
            this.btnQuitarPermisoARol.Icon = null;
            this.btnQuitarPermisoARol.Location = new System.Drawing.Point(15, 115);
            this.btnQuitarPermisoARol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuitarPermisoARol.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnQuitarPermisoARol.Name = "btnQuitarPermisoARol";
            this.btnQuitarPermisoARol.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnQuitarPermisoARol.Size = new System.Drawing.Size(259, 35);
            this.btnQuitarPermisoARol.TabIndex = 10;
            this.btnQuitarPermisoARol.Text = "Quitar Permiso";
            this.btnQuitarPermisoARol.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnQuitarPermisoARol.UseAccentColor = false;
            this.btnQuitarPermisoARol.UseVisualStyleBackColor = false;
            this.btnQuitarPermisoARol.Click += new System.EventHandler(this.btnQuitarPermisoARol_Click);
            // 
            // btnAsociarPermisoARol
            // 
            this.btnAsociarPermisoARol.AutoSize = false;
            this.btnAsociarPermisoARol.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAsociarPermisoARol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnAsociarPermisoARol.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAsociarPermisoARol.Depth = 0;
            this.btnAsociarPermisoARol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAsociarPermisoARol.HighEmphasis = true;
            this.btnAsociarPermisoARol.Icon = null;
            this.btnAsociarPermisoARol.Location = new System.Drawing.Point(15, 74);
            this.btnAsociarPermisoARol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAsociarPermisoARol.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAsociarPermisoARol.Name = "btnAsociarPermisoARol";
            this.btnAsociarPermisoARol.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAsociarPermisoARol.Size = new System.Drawing.Size(259, 36);
            this.btnAsociarPermisoARol.TabIndex = 9;
            this.btnAsociarPermisoARol.Text = "Asociar Permiso";
            this.btnAsociarPermisoARol.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAsociarPermisoARol.UseAccentColor = false;
            this.btnAsociarPermisoARol.UseVisualStyleBackColor = false;
            this.btnAsociarPermisoARol.Click += new System.EventHandler(this.btnAsociarPermisoARol_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.AutoSize = false;
            this.btnLimpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnLimpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLimpiar.Depth = 0;
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLimpiar.HighEmphasis = true;
            this.btnLimpiar.Icon = null;
            this.btnLimpiar.Location = new System.Drawing.Point(15, 27);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiar.Size = new System.Drawing.Size(143, 36);
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Text = "Limpiar campos";
            this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiar.UseAccentColor = false;
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // groupBox13
            // 
            this.groupBox13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.groupBox13.Controls.Add(this.btnLimpiar);
            this.groupBox13.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBox13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBox13.Location = new System.Drawing.Point(940, 188);
            this.groupBox13.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox13.Name = "groupBox13";
            this.groupBox13.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox13.Size = new System.Drawing.Size(173, 91);
            this.groupBox13.TabIndex = 20;
            this.groupBox13.TabStop = false;
            // 
            // object_7e4d9242_0672_4970_b979_c4d3a13d0fe6
            // 
            this.object_7e4d9242_0672_4970_b979_c4d3a13d0fe6.AutoScroll = true;
            this.object_7e4d9242_0672_4970_b979_c4d3a13d0fe6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.object_7e4d9242_0672_4970_b979_c4d3a13d0fe6.Location = new System.Drawing.Point(19, 19);
            this.object_7e4d9242_0672_4970_b979_c4d3a13d0fe6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.object_7e4d9242_0672_4970_b979_c4d3a13d0fe6.Name = "object_7e4d9242_0672_4970_b979_c4d3a13d0fe6";
            this.object_7e4d9242_0672_4970_b979_c4d3a13d0fe6.Size = new System.Drawing.Size(1173, 548);
            this.object_7e4d9242_0672_4970_b979_c4d3a13d0fe6.TabIndex = 0;
            this.object_7e4d9242_0672_4970_b979_c4d3a13d0fe6.Visible = false;
            // 
            // UserControlPermisos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.groupBox13);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox11);
            this.Controls.Add(this.groupBox10);
            this.Controls.Add(this.groupBox9);
            this.Controls.Add(this.groupBox8);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "UserControlPermisos";
            this.Size = new System.Drawing.Size(1170, 773);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox8.ResumeLayout(false);
            this.groupBox9.ResumeLayout(false);
            this.groupBox10.ResumeLayout(false);
            this.groupBox11.ResumeLayout(false);
            this.groupBox11.PerformLayout();
            this.groupBox13.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private TextBox textBoxIdUsuario;
        private MaterialSkin.Controls.MaterialLabel label1;
        private MaterialSkin.Controls.MaterialLabel label2;
        private TextBox textBoxNombreUsuario;
        private MaterialSkin.Controls.MaterialLabel label3;
        private TextBox textBoxClaveUsuario;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox textBoxIdRol;
        private MaterialSkin.Controls.MaterialLabel label5;
        private MaterialSkin.Controls.MaterialLabel label6;
        private TextBox textBoxNombreRol;
        private MaterialSkin.Controls.MaterialCheckbox checkBoxEnriptarDesencriptar;
        private MaterialSkin.Controls.MaterialButton btnEliminarRol;
        private MaterialSkin.Controls.MaterialButton btnModificarRol;
        private MaterialSkin.Controls.MaterialButton btnAgregarRol;
        private GroupBox groupBox3;
        private TextBox textBoxIdPermiso;
        private MaterialSkin.Controls.MaterialLabel label4;
        private MaterialSkin.Controls.MaterialLabel label8;
        private TextBox textBoxNombrePermiso;
        private TreeView treeViewUsuarios;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private TreeView treeViewRoles;
        private GroupBox groupBox6;
        private TreeView treeViewPermisos;
        private GroupBox groupBox7;
        private TreeView treeViewPermisosPorRol;
        private GroupBox groupBox8;
        private TreeView treeViewRolesPermisosUsuario;
        private GroupBox groupBox9;
        private MaterialSkin.Controls.MaterialButton btnQuitarRolAUsuario;
        private MaterialSkin.Controls.MaterialButton btnAgregarRolAUsuario;
        private GroupBox groupBox10;
        private MaterialSkin.Controls.MaterialButton btnQuitarPermisoAUsuario;
        private MaterialSkin.Controls.MaterialButton btnAgregarPermisoAUsuario;
        private GroupBox groupBox11;
        private ComboBox comboBoxRolComponente;
        private MaterialSkin.Controls.MaterialLabel labelRolComponente;
        private MaterialSkin.Controls.MaterialButton btnQuitarPermisoARol;
        private MaterialSkin.Controls.MaterialButton btnAsociarPermisoARol;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private TextBox textBoxTelefono;
        private MaterialSkin.Controls.MaterialLabel label7;
        private GroupBox groupBox13;
        private RestFlowUserControl object_7e4d9242_0672_4970_b979_c4d3a13d0fe6;
    }
}
