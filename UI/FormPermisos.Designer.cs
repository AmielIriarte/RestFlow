using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class FormPermisos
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxIdUsuario = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxNombreUsuario = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxClaveUsuario = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkBoxEnriptarDesencriptar = new System.Windows.Forms.CheckBox();
            this.checkBoxDeshabilitar = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnEliminarRol = new System.Windows.Forms.Button();
            this.btnModificarRol = new System.Windows.Forms.Button();
            this.btnAgregarRol = new System.Windows.Forms.Button();
            this.textBoxIdRol = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxNombreRol = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnEliminarPermiso = new System.Windows.Forms.Button();
            this.btnAgregarPermiso = new System.Windows.Forms.Button();
            this.textBoxIdPermiso = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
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
            this.btnQuitarRolAUsuario = new System.Windows.Forms.Button();
            this.btnAgregarRolAUsuario = new System.Windows.Forms.Button();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.btnQuitarPermisoAUsuario = new System.Windows.Forms.Button();
            this.btnAgregarPermisoAUsuario = new System.Windows.Forms.Button();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.btnQuitarPermisoARol = new System.Windows.Forms.Button();
            this.btnAsociarPermisoARol = new System.Windows.Forms.Button();
            this.groupBox13 = new System.Windows.Forms.GroupBox();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEliminarUsuario = new System.Windows.Forms.Button();
            this.btnModificarUsuario = new System.Windows.Forms.Button();
            this.btnAgregarUsuario = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnModificarPermiso = new System.Windows.Forms.Button();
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
            this.textBoxIdUsuario.Location = new System.Drawing.Point(87, 22);
            this.textBoxIdUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxIdUsuario.Name = "textBoxIdUsuario";
            this.textBoxIdUsuario.Size = new System.Drawing.Size(65, 22);
            this.textBoxIdUsuario.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Nombre";
            // 
            // textBoxNombreUsuario
            // 
            this.textBoxNombreUsuario.Location = new System.Drawing.Point(87, 50);
            this.textBoxNombreUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxNombreUsuario.Name = "textBoxNombreUsuario";
            this.textBoxNombreUsuario.Size = new System.Drawing.Size(172, 22);
            this.textBoxNombreUsuario.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Contraseña";
            // 
            // textBoxClaveUsuario
            // 
            this.textBoxClaveUsuario.Location = new System.Drawing.Point(87, 79);
            this.textBoxClaveUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxClaveUsuario.Name = "textBoxClaveUsuario";
            this.textBoxClaveUsuario.Size = new System.Drawing.Size(172, 22);
            this.textBoxClaveUsuario.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.btnEliminarUsuario);
            this.groupBox1.Controls.Add(this.btnModificarUsuario);
            this.groupBox1.Controls.Add(this.btnAgregarUsuario);
            this.groupBox1.Controls.Add(this.checkBoxEnriptarDesencriptar);
            this.groupBox1.Controls.Add(this.checkBoxDeshabilitar);
            this.groupBox1.Controls.Add(this.textBoxClaveUsuario);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBoxIdUsuario);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBoxNombreUsuario);
            this.groupBox1.Location = new System.Drawing.Point(45, 6);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(373, 230);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Usuario";
            // 
            // checkBoxEnriptarDesencriptar
            // 
            this.checkBoxEnriptarDesencriptar.AutoSize = true;
            this.checkBoxEnriptarDesencriptar.Location = new System.Drawing.Point(268, 79);
            this.checkBoxEnriptarDesencriptar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBoxEnriptarDesencriptar.Name = "checkBoxEnriptarDesencriptar";
            this.checkBoxEnriptarDesencriptar.Size = new System.Drawing.Size(74, 20);
            this.checkBoxEnriptarDesencriptar.TabIndex = 10;
            this.checkBoxEnriptarDesencriptar.Text = "Mostrar";
            this.checkBoxEnriptarDesencriptar.UseVisualStyleBackColor = true;
            // 
            // checkBoxDeshabilitar
            // 
            this.checkBoxDeshabilitar.AutoSize = true;
            this.checkBoxDeshabilitar.Location = new System.Drawing.Point(268, 24);
            this.checkBoxDeshabilitar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBoxDeshabilitar.Name = "checkBoxDeshabilitar";
            this.checkBoxDeshabilitar.Size = new System.Drawing.Size(101, 20);
            this.checkBoxDeshabilitar.TabIndex = 8;
            this.checkBoxDeshabilitar.Text = "Deshabilitar";
            this.checkBoxDeshabilitar.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnEliminarRol);
            this.groupBox2.Controls.Add(this.btnModificarRol);
            this.groupBox2.Controls.Add(this.btnAgregarRol);
            this.groupBox2.Controls.Add(this.textBoxIdRol);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.textBoxNombreRol);
            this.groupBox2.Location = new System.Drawing.Point(431, 6);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(327, 120);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Rol";
            // 
            // btnEliminarRol
            // 
            this.btnEliminarRol.Location = new System.Drawing.Point(220, 78);
            this.btnEliminarRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEliminarRol.Name = "btnEliminarRol";
            this.btnEliminarRol.Size = new System.Drawing.Size(101, 33);
            this.btnEliminarRol.TabIndex = 10;
            this.btnEliminarRol.Text = "Eliminar";
            this.btnEliminarRol.UseVisualStyleBackColor = true;
            // 
            // btnModificarRol
            // 
            this.btnModificarRol.Location = new System.Drawing.Point(113, 78);
            this.btnModificarRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnModificarRol.Name = "btnModificarRol";
            this.btnModificarRol.Size = new System.Drawing.Size(101, 33);
            this.btnModificarRol.TabIndex = 9;
            this.btnModificarRol.Text = "Modificar";
            this.btnModificarRol.UseVisualStyleBackColor = true;
            // 
            // btnAgregarRol
            // 
            this.btnAgregarRol.Location = new System.Drawing.Point(6, 78);
            this.btnAgregarRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAgregarRol.Name = "btnAgregarRol";
            this.btnAgregarRol.Size = new System.Drawing.Size(101, 33);
            this.btnAgregarRol.TabIndex = 8;
            this.btnAgregarRol.Text = "Agregar";
            this.btnAgregarRol.UseVisualStyleBackColor = true;
            // 
            // textBoxIdRol
            // 
            this.textBoxIdRol.Location = new System.Drawing.Point(81, 22);
            this.textBoxIdRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxIdRol.Name = "textBoxIdRol";
            this.textBoxIdRol.Size = new System.Drawing.Size(65, 22);
            this.textBoxIdRol.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(20, 16);
            this.label5.TabIndex = 1;
            this.label5.Text = "ID";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 50);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 16);
            this.label6.TabIndex = 3;
            this.label6.Text = "Nombre";
            // 
            // textBoxNombreRol
            // 
            this.textBoxNombreRol.Location = new System.Drawing.Point(81, 50);
            this.textBoxNombreRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxNombreRol.Name = "textBoxNombreRol";
            this.textBoxNombreRol.Size = new System.Drawing.Size(157, 22);
            this.textBoxNombreRol.TabIndex = 2;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnModificarPermiso);
            this.groupBox3.Controls.Add(this.btnEliminarPermiso);
            this.groupBox3.Controls.Add(this.btnAgregarPermiso);
            this.groupBox3.Controls.Add(this.textBoxIdPermiso);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.textBoxNombrePermiso);
            this.groupBox3.Location = new System.Drawing.Point(769, 6);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Size = new System.Drawing.Size(390, 120);
            this.groupBox3.TabIndex = 8;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Permisos";
            // 
            // btnEliminarPermiso
            // 
            this.btnEliminarPermiso.Location = new System.Drawing.Point(232, 72);
            this.btnEliminarPermiso.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEliminarPermiso.Name = "btnEliminarPermiso";
            this.btnEliminarPermiso.Size = new System.Drawing.Size(101, 33);
            this.btnEliminarPermiso.TabIndex = 10;
            this.btnEliminarPermiso.Text = "Eliminar";
            this.btnEliminarPermiso.UseVisualStyleBackColor = true;
            // 
            // btnAgregarPermiso
            // 
            this.btnAgregarPermiso.Location = new System.Drawing.Point(18, 71);
            this.btnAgregarPermiso.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAgregarPermiso.Name = "btnAgregarPermiso";
            this.btnAgregarPermiso.Size = new System.Drawing.Size(101, 33);
            this.btnAgregarPermiso.TabIndex = 8;
            this.btnAgregarPermiso.Text = "Agregar";
            this.btnAgregarPermiso.UseVisualStyleBackColor = true;
            // 
            // textBoxIdPermiso
            // 
            this.textBoxIdPermiso.Location = new System.Drawing.Point(82, 14);
            this.textBoxIdPermiso.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxIdPermiso.Name = "textBoxIdPermiso";
            this.textBoxIdPermiso.Size = new System.Drawing.Size(65, 22);
            this.textBoxIdPermiso.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 19);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(20, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "ID";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(14, 43);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(56, 16);
            this.label8.TabIndex = 3;
            this.label8.Text = "Nombre";
            // 
            // textBoxNombrePermiso
            // 
            this.textBoxNombrePermiso.Location = new System.Drawing.Point(82, 40);
            this.textBoxNombrePermiso.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBoxNombrePermiso.Name = "textBoxNombrePermiso";
            this.textBoxNombrePermiso.Size = new System.Drawing.Size(157, 22);
            this.textBoxNombrePermiso.TabIndex = 2;
            // 
            // treeViewUsuarios
            // 
            this.treeViewUsuarios.Location = new System.Drawing.Point(6, 21);
            this.treeViewUsuarios.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewUsuarios.Name = "treeViewUsuarios";
            this.treeViewUsuarios.Size = new System.Drawing.Size(155, 394);
            this.treeViewUsuarios.TabIndex = 13;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.treeViewUsuarios);
            this.groupBox4.Location = new System.Drawing.Point(13, 240);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Size = new System.Drawing.Size(168, 418);
            this.groupBox4.TabIndex = 14;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Usuarios";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.treeViewRoles);
            this.groupBox5.Location = new System.Drawing.Point(458, 240);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox5.Size = new System.Drawing.Size(211, 418);
            this.groupBox5.TabIndex = 15;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Roles";
            // 
            // treeViewRoles
            // 
            this.treeViewRoles.Location = new System.Drawing.Point(6, 21);
            this.treeViewRoles.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewRoles.Name = "treeViewRoles";
            this.treeViewRoles.Size = new System.Drawing.Size(198, 394);
            this.treeViewRoles.TabIndex = 13;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.treeViewPermisos);
            this.groupBox6.Location = new System.Drawing.Point(187, 239);
            this.groupBox6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox6.Size = new System.Drawing.Size(265, 418);
            this.groupBox6.TabIndex = 15;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Permisos";
            // 
            // treeViewPermisos
            // 
            this.treeViewPermisos.Location = new System.Drawing.Point(6, 21);
            this.treeViewPermisos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewPermisos.Name = "treeViewPermisos";
            this.treeViewPermisos.Size = new System.Drawing.Size(252, 394);
            this.treeViewPermisos.TabIndex = 13;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.treeViewPermisosPorRol);
            this.groupBox7.Location = new System.Drawing.Point(684, 240);
            this.groupBox7.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox7.Size = new System.Drawing.Size(230, 418);
            this.groupBox7.TabIndex = 15;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Permisos por Rol";
            // 
            // treeViewPermisosPorRol
            // 
            this.treeViewPermisosPorRol.Location = new System.Drawing.Point(6, 21);
            this.treeViewPermisosPorRol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewPermisosPorRol.Name = "treeViewPermisosPorRol";
            this.treeViewPermisosPorRol.Size = new System.Drawing.Size(217, 394);
            this.treeViewPermisosPorRol.TabIndex = 13;
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.treeViewRolesPermisosUsuario);
            this.groupBox8.Location = new System.Drawing.Point(920, 240);
            this.groupBox8.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox8.Size = new System.Drawing.Size(280, 418);
            this.groupBox8.TabIndex = 15;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Roles/Permisos de Usuario";
            // 
            // treeViewRolesPermisosUsuario
            // 
            this.treeViewRolesPermisosUsuario.Location = new System.Drawing.Point(6, 21);
            this.treeViewRolesPermisosUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.treeViewRolesPermisosUsuario.Name = "treeViewRolesPermisosUsuario";
            this.treeViewRolesPermisosUsuario.Size = new System.Drawing.Size(268, 394);
            this.treeViewRolesPermisosUsuario.TabIndex = 13;
            // 
            // groupBox9
            // 
            this.groupBox9.Controls.Add(this.btnQuitarRolAUsuario);
            this.groupBox9.Controls.Add(this.btnAgregarRolAUsuario);
            this.groupBox9.Location = new System.Drawing.Point(431, 133);
            this.groupBox9.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox9.Size = new System.Drawing.Size(155, 107);
            this.groupBox9.TabIndex = 16;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "Roles a Usuario";
            // 
            // btnQuitarRolAUsuario
            // 
            this.btnQuitarRolAUsuario.Location = new System.Drawing.Point(7, 65);
            this.btnQuitarRolAUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuitarRolAUsuario.Name = "btnQuitarRolAUsuario";
            this.btnQuitarRolAUsuario.Size = new System.Drawing.Size(142, 35);
            this.btnQuitarRolAUsuario.TabIndex = 10;
            this.btnQuitarRolAUsuario.Text = "Quitar rol";
            this.btnQuitarRolAUsuario.UseVisualStyleBackColor = true;
            // 
            // btnAgregarRolAUsuario
            // 
            this.btnAgregarRolAUsuario.Location = new System.Drawing.Point(6, 21);
            this.btnAgregarRolAUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAgregarRolAUsuario.Name = "btnAgregarRolAUsuario";
            this.btnAgregarRolAUsuario.Size = new System.Drawing.Size(143, 35);
            this.btnAgregarRolAUsuario.TabIndex = 9;
            this.btnAgregarRolAUsuario.Text = "Agregar rol";
            this.btnAgregarRolAUsuario.UseVisualStyleBackColor = true;
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.btnQuitarPermisoAUsuario);
            this.groupBox10.Controls.Add(this.btnAgregarPermisoAUsuario);
            this.groupBox10.Location = new System.Drawing.Point(592, 133);
            this.groupBox10.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox10.Size = new System.Drawing.Size(166, 107);
            this.groupBox10.TabIndex = 17;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "Permisos a Usuario";
            // 
            // btnQuitarPermisoAUsuario
            // 
            this.btnQuitarPermisoAUsuario.Location = new System.Drawing.Point(6, 61);
            this.btnQuitarPermisoAUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuitarPermisoAUsuario.Name = "btnQuitarPermisoAUsuario";
            this.btnQuitarPermisoAUsuario.Size = new System.Drawing.Size(154, 35);
            this.btnQuitarPermisoAUsuario.TabIndex = 10;
            this.btnQuitarPermisoAUsuario.Text = "Quitar permiso";
            this.btnQuitarPermisoAUsuario.UseVisualStyleBackColor = true;
            // 
            // btnAgregarPermisoAUsuario
            // 
            this.btnAgregarPermisoAUsuario.Location = new System.Drawing.Point(6, 22);
            this.btnAgregarPermisoAUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAgregarPermisoAUsuario.Name = "btnAgregarPermisoAUsuario";
            this.btnAgregarPermisoAUsuario.Size = new System.Drawing.Size(154, 35);
            this.btnAgregarPermisoAUsuario.TabIndex = 9;
            this.btnAgregarPermisoAUsuario.Text = "Agregar permiso";
            this.btnAgregarPermisoAUsuario.UseVisualStyleBackColor = true;
            // 
            // groupBox11
            // 
            this.groupBox11.Controls.Add(this.btnQuitarPermisoARol);
            this.groupBox11.Controls.Add(this.btnAsociarPermisoARol);
            this.groupBox11.Location = new System.Drawing.Point(769, 130);
            this.groupBox11.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox11.Name = "groupBox11";
            this.groupBox11.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox11.Size = new System.Drawing.Size(186, 110);
            this.groupBox11.TabIndex = 18;
            this.groupBox11.TabStop = false;
            this.groupBox11.Text = "Permisos a Rol";
            // 
            // btnQuitarPermisoARol
            // 
            this.btnQuitarPermisoARol.Location = new System.Drawing.Point(6, 64);
            this.btnQuitarPermisoARol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuitarPermisoARol.Name = "btnQuitarPermisoARol";
            this.btnQuitarPermisoARol.Size = new System.Drawing.Size(170, 35);
            this.btnQuitarPermisoARol.TabIndex = 10;
            this.btnQuitarPermisoARol.Text = "Quitar permiso a Rol";
            this.btnQuitarPermisoARol.UseVisualStyleBackColor = true;
            // 
            // btnAsociarPermisoARol
            // 
            this.btnAsociarPermisoARol.Location = new System.Drawing.Point(6, 20);
            this.btnAsociarPermisoARol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAsociarPermisoARol.Name = "btnAsociarPermisoARol";
            this.btnAsociarPermisoARol.Size = new System.Drawing.Size(170, 35);
            this.btnAsociarPermisoARol.TabIndex = 9;
            this.btnAsociarPermisoARol.Text = "Asociar Permiso a Rol";
            this.btnAsociarPermisoARol.UseVisualStyleBackColor = true;
            // 
            // groupBox13
            // 
            this.groupBox13.Controls.Add(this.btnSalir);
            this.groupBox13.Controls.Add(this.btnLimpiar);
            this.groupBox13.Location = new System.Drawing.Point(961, 130);
            this.groupBox13.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox13.Name = "groupBox13";
            this.groupBox13.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox13.Size = new System.Drawing.Size(198, 110);
            this.groupBox13.TabIndex = 20;
            this.groupBox13.TabStop = false;
            this.groupBox13.Text = "Opciones";
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(6, 64);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(170, 35);
            this.btnSalir.TabIndex = 10;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(6, 20);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(170, 35);
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Text = "Limpiar campos";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnEliminarUsuario
            // 
            this.btnEliminarUsuario.Location = new System.Drawing.Point(241, 150);
            this.btnEliminarUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEliminarUsuario.Name = "btnEliminarUsuario";
            this.btnEliminarUsuario.Size = new System.Drawing.Size(101, 33);
            this.btnEliminarUsuario.TabIndex = 14;
            this.btnEliminarUsuario.Text = "Eliminar";
            this.btnEliminarUsuario.UseVisualStyleBackColor = true;
            // 
            // btnModificarUsuario
            // 
            this.btnModificarUsuario.Location = new System.Drawing.Point(134, 150);
            this.btnModificarUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnModificarUsuario.Name = "btnModificarUsuario";
            this.btnModificarUsuario.Size = new System.Drawing.Size(101, 33);
            this.btnModificarUsuario.TabIndex = 13;
            this.btnModificarUsuario.Text = "Modificar";
            this.btnModificarUsuario.UseVisualStyleBackColor = true;
            // 
            // btnAgregarUsuario
            // 
            this.btnAgregarUsuario.Location = new System.Drawing.Point(27, 150);
            this.btnAgregarUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAgregarUsuario.Name = "btnAgregarUsuario";
            this.btnAgregarUsuario.Size = new System.Drawing.Size(101, 33);
            this.btnAgregarUsuario.TabIndex = 12;
            this.btnAgregarUsuario.Text = "Agregar";
            this.btnAgregarUsuario.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(87, 107);
            this.textBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(172, 22);
            this.textBox1.TabIndex = 15;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 110);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 16);
            this.label7.TabIndex = 16;
            this.label7.Text = "Teléfono";
            // 
            // btnModificarPermiso
            // 
            this.btnModificarPermiso.Location = new System.Drawing.Point(125, 71);
            this.btnModificarPermiso.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnModificarPermiso.Name = "btnModificarPermiso";
            this.btnModificarPermiso.Size = new System.Drawing.Size(101, 33);
            this.btnModificarPermiso.TabIndex = 11;
            this.btnModificarPermiso.Text = "Modificar";
            this.btnModificarPermiso.UseVisualStyleBackColor = true;
            // 
            // FormPermisos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1212, 668);
            this.Controls.Add(this.groupBox13);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox11);
            this.Controls.Add(this.groupBox10);
            this.Controls.Add(this.groupBox9);
            this.Controls.Add(this.groupBox8);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormPermisos";
            this.Text = "FormPermisos";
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
            this.groupBox13.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private TextBox textBoxIdUsuario;
        private Label label1;
        private Label label2;
        private TextBox textBoxNombreUsuario;
        private Label label3;
        private TextBox textBoxClaveUsuario;
        private GroupBox groupBox1;
        private CheckBox checkBoxDeshabilitar;
        private GroupBox groupBox2;
        private TextBox textBoxIdRol;
        private Label label5;
        private Label label6;
        private TextBox textBoxNombreRol;
        private CheckBox checkBoxEnriptarDesencriptar;
        private Button btnEliminarRol;
        private Button btnModificarRol;
        private Button btnAgregarRol;
        private GroupBox groupBox3;
        private Button btnEliminarPermiso;
        private Button btnAgregarPermiso;
        private TextBox textBoxIdPermiso;
        private Label label4;
        private Label label8;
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
        private Button btnQuitarRolAUsuario;
        private Button btnAgregarRolAUsuario;
        private GroupBox groupBox10;
        private Button btnQuitarPermisoAUsuario;
        private Button btnAgregarPermisoAUsuario;
        private GroupBox groupBox11;
        private Button btnQuitarPermisoARol;
        private Button btnAsociarPermisoARol;
        private GroupBox groupBox13;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnEliminarUsuario;
        private Button btnModificarUsuario;
        private Button btnAgregarUsuario;
        private TextBox textBox1;
        private Label label7;
        private Button btnModificarPermiso;
    }
}