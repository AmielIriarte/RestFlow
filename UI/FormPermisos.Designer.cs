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
            textBoxIdUsuario = new TextBox();
            label1 = new Label();
            label2 = new Label();
            textBoxNombreUsuario = new TextBox();
            label3 = new Label();
            textBoxClaveUsuario = new TextBox();
            groupBox1 = new GroupBox();
            label7 = new Label();
            checkBoxEnriptarDesencriptar = new CheckBox();
            checkBoxActivo = new CheckBox();
            checkBoxBloqueado = new CheckBox();
            groupBox2 = new GroupBox();
            btnEliminarRol = new Button();
            btnModificarRol = new Button();
            btnAgregarRol = new Button();
            textBoxIdRol = new TextBox();
            label5 = new Label();
            label6 = new Label();
            textBoxNombreRol = new TextBox();
            groupBox3 = new GroupBox();
            comboBoxItem = new ComboBox();
            label10 = new Label();
            btnEliminarPermiso = new Button();
            comboBoxMenu = new ComboBox();
            label9 = new Label();
            btnAgregarPermiso = new Button();
            textBoxIdPermiso = new TextBox();
            label4 = new Label();
            label8 = new Label();
            textBoxNombrePermiso = new TextBox();
            treeViewUsuarios = new TreeView();
            groupBox4 = new GroupBox();
            groupBox5 = new GroupBox();
            treeViewRoles = new TreeView();
            groupBox6 = new GroupBox();
            treeViewPermisos = new TreeView();
            groupBox7 = new GroupBox();
            treeViewPermisosPorRol = new TreeView();
            groupBox8 = new GroupBox();
            treeViewRolesPermisosUsuario = new TreeView();
            groupBox9 = new GroupBox();
            btnQuitarRolAUsuario = new Button();
            btnAgregarRolAUsuario = new Button();
            groupBox10 = new GroupBox();
            btnQuitarPermisoAUsuario = new Button();
            btnAgregarPermisoAUsuario = new Button();
            groupBox11 = new GroupBox();
            btnQuitarPermisoARol = new Button();
            btnAsociarPermisoARol = new Button();
            groupBox12 = new GroupBox();
            textBoxIdRolAsociar = new TextBox();
            label12 = new Label();
            label13 = new Label();
            textBoxNombreRolAsociar = new TextBox();
            comboBoxRoles = new ComboBox();
            label11 = new Label();
            btnDesasociarRolAUsuario = new Button();
            btnAsociarRolAUsuario = new Button();
            groupBox13 = new GroupBox();
            btnSalir = new Button();
            btnLimpiar = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox8.SuspendLayout();
            groupBox9.SuspendLayout();
            groupBox10.SuspendLayout();
            groupBox11.SuspendLayout();
            groupBox12.SuspendLayout();
            groupBox13.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxIdUsuario
            // 
            textBoxIdUsuario.Location = new Point(81, 27);
            textBoxIdUsuario.Name = "textBoxIdUsuario";
            textBoxIdUsuario.Size = new Size(65, 27);
            textBoxIdUsuario.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 30);
            label1.Name = "label1";
            label1.Size = new Size(24, 20);
            label1.TabIndex = 1;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 63);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 3;
            label2.Text = "Nombre";
            // 
            // textBoxNombreUsuario
            // 
            textBoxNombreUsuario.Location = new Point(81, 62);
            textBoxNombreUsuario.Name = "textBoxNombreUsuario";
            textBoxNombreUsuario.Size = new Size(172, 27);
            textBoxNombreUsuario.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 98);
            label3.Name = "label3";
            label3.Size = new Size(45, 20);
            label3.TabIndex = 5;
            label3.Text = "Clave";
            // 
            // textBoxClaveUsuario
            // 
            textBoxClaveUsuario.Location = new Point(81, 95);
            textBoxClaveUsuario.Name = "textBoxClaveUsuario";
            textBoxClaveUsuario.Size = new Size(172, 27);
            textBoxClaveUsuario.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(checkBoxEnriptarDesencriptar);
            groupBox1.Controls.Add(checkBoxActivo);
            groupBox1.Controls.Add(checkBoxBloqueado);
            groupBox1.Controls.Add(textBoxClaveUsuario);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBoxIdUsuario);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBoxNombreUsuario);
            groupBox1.Location = new Point(13, 8);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(385, 150);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Usuario";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(280, 115);
            label7.Name = "label7";
            label7.Size = new Size(93, 20);
            label7.TabIndex = 11;
            label7.Text = "Desencriptar";
            // 
            // checkBoxEnriptarDesencriptar
            // 
            checkBoxEnriptarDesencriptar.AutoSize = true;
            checkBoxEnriptarDesencriptar.Location = new Point(261, 97);
            checkBoxEnriptarDesencriptar.Name = "checkBoxEnriptarDesencriptar";
            checkBoxEnriptarDesencriptar.Size = new Size(96, 24);
            checkBoxEnriptarDesencriptar.TabIndex = 10;
            checkBoxEnriptarDesencriptar.Text = "Encriptar/";
            checkBoxEnriptarDesencriptar.UseVisualStyleBackColor = true;
            // 
            // checkBoxActivo
            // 
            checkBoxActivo.AutoSize = true;
            checkBoxActivo.Location = new Point(261, 64);
            checkBoxActivo.Name = "checkBoxActivo";
            checkBoxActivo.Size = new Size(73, 24);
            checkBoxActivo.TabIndex = 9;
            checkBoxActivo.Text = "Activo";
            checkBoxActivo.UseVisualStyleBackColor = true;
            // 
            // checkBoxBloqueado
            // 
            checkBoxBloqueado.AutoSize = true;
            checkBoxBloqueado.Location = new Point(261, 30);
            checkBoxBloqueado.Name = "checkBoxBloqueado";
            checkBoxBloqueado.Size = new Size(104, 24);
            checkBoxBloqueado.TabIndex = 8;
            checkBoxBloqueado.Text = "Bloqueado";
            checkBoxBloqueado.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnEliminarRol);
            groupBox2.Controls.Add(btnModificarRol);
            groupBox2.Controls.Add(btnAgregarRol);
            groupBox2.Controls.Add(textBoxIdRol);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(textBoxNombreRol);
            groupBox2.Location = new Point(404, 8);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(327, 150);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Rol";
            // 
            // btnEliminarRol
            // 
            btnEliminarRol.Location = new Point(220, 97);
            btnEliminarRol.Name = "btnEliminarRol";
            btnEliminarRol.Size = new Size(101, 41);
            btnEliminarRol.TabIndex = 10;
            btnEliminarRol.Text = "Eliminar";
            btnEliminarRol.UseVisualStyleBackColor = true;
            btnEliminarRol.Click += BtnEliminarRol_Click;
            // 
            // btnModificarRol
            // 
            btnModificarRol.Location = new Point(113, 98);
            btnModificarRol.Name = "btnModificarRol";
            btnModificarRol.Size = new Size(101, 41);
            btnModificarRol.TabIndex = 9;
            btnModificarRol.Text = "Modificar";
            btnModificarRol.UseVisualStyleBackColor = true;
            btnModificarRol.Click += BtnModificarRol_Click;
            // 
            // btnAgregarRol
            // 
            btnAgregarRol.Location = new Point(6, 98);
            btnAgregarRol.Name = "btnAgregarRol";
            btnAgregarRol.Size = new Size(101, 41);
            btnAgregarRol.TabIndex = 8;
            btnAgregarRol.Text = "Agregar";
            btnAgregarRol.UseVisualStyleBackColor = true;
            btnAgregarRol.Click += BtnAgregarRol_Click;
            // 
            // textBoxIdRol
            // 
            textBoxIdRol.Location = new Point(81, 27);
            textBoxIdRol.Name = "textBoxIdRol";
            textBoxIdRol.Size = new Size(65, 27);
            textBoxIdRol.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 30);
            label5.Name = "label5";
            label5.Size = new Size(24, 20);
            label5.TabIndex = 1;
            label5.Text = "ID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 63);
            label6.Name = "label6";
            label6.Size = new Size(64, 20);
            label6.TabIndex = 3;
            label6.Text = "Nombre";
            // 
            // textBoxNombreRol
            // 
            textBoxNombreRol.Location = new Point(81, 62);
            textBoxNombreRol.Name = "textBoxNombreRol";
            textBoxNombreRol.Size = new Size(157, 27);
            textBoxNombreRol.TabIndex = 2;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(comboBoxItem);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(btnEliminarPermiso);
            groupBox3.Controls.Add(comboBoxMenu);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(btnAgregarPermiso);
            groupBox3.Controls.Add(textBoxIdPermiso);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(textBoxNombrePermiso);
            groupBox3.Location = new Point(737, 8);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(390, 150);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Permisos";
            // 
            // comboBoxItem
            // 
            comboBoxItem.FormattingEnabled = true;
            comboBoxItem.Location = new Point(82, 115);
            comboBoxItem.Name = "comboBoxItem";
            comboBoxItem.Size = new Size(157, 28);
            comboBoxItem.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(14, 119);
            label10.Name = "label10";
            label10.Size = new Size(39, 20);
            label10.TabIndex = 17;
            label10.Text = "Item";
            // 
            // btnEliminarPermiso
            // 
            btnEliminarPermiso.Location = new Point(267, 97);
            btnEliminarPermiso.Name = "btnEliminarPermiso";
            btnEliminarPermiso.Size = new Size(101, 41);
            btnEliminarPermiso.TabIndex = 10;
            btnEliminarPermiso.Text = "Eliminar";
            btnEliminarPermiso.UseVisualStyleBackColor = true;
            btnEliminarPermiso.Click += BtnEliminarPermiso_Click;
            // 
            // comboBoxMenu
            // 
            comboBoxMenu.FormattingEnabled = true;
            comboBoxMenu.Location = new Point(82, 82);
            comboBoxMenu.Name = "comboBoxMenu";
            comboBoxMenu.Size = new Size(157, 28);
            comboBoxMenu.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(14, 86);
            label9.Name = "label9";
            label9.Size = new Size(46, 20);
            label9.TabIndex = 5;
            label9.Text = "Menú";
            // 
            // btnAgregarPermiso
            // 
            btnAgregarPermiso.Location = new Point(267, 50);
            btnAgregarPermiso.Name = "btnAgregarPermiso";
            btnAgregarPermiso.Size = new Size(101, 41);
            btnAgregarPermiso.TabIndex = 8;
            btnAgregarPermiso.Text = "Agregar";
            btnAgregarPermiso.UseVisualStyleBackColor = true;
            btnAgregarPermiso.Click += BtnAgregarPermiso_Click;
            // 
            // textBoxIdPermiso
            // 
            textBoxIdPermiso.Location = new Point(82, 18);
            textBoxIdPermiso.Name = "textBoxIdPermiso";
            textBoxIdPermiso.Size = new Size(65, 27);
            textBoxIdPermiso.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 24);
            label4.Name = "label4";
            label4.Size = new Size(24, 20);
            label4.TabIndex = 1;
            label4.Text = "ID";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(14, 54);
            label8.Name = "label8";
            label8.Size = new Size(64, 20);
            label8.TabIndex = 3;
            label8.Text = "Nombre";
            // 
            // textBoxNombrePermiso
            // 
            textBoxNombrePermiso.Location = new Point(82, 50);
            textBoxNombrePermiso.Name = "textBoxNombrePermiso";
            textBoxNombrePermiso.Size = new Size(157, 27);
            textBoxNombrePermiso.TabIndex = 2;
            // 
            // treeViewUsuarios
            // 
            treeViewUsuarios.Location = new Point(6, 26);
            treeViewUsuarios.Name = "treeViewUsuarios";
            treeViewUsuarios.Size = new Size(169, 491);
            treeViewUsuarios.TabIndex = 13;
            treeViewUsuarios.AfterSelect += TreeViewUsuarios_AfterSelect;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(treeViewUsuarios);
            groupBox4.Location = new Point(13, 300);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(182, 523);
            groupBox4.TabIndex = 14;
            groupBox4.TabStop = false;
            groupBox4.Text = "Usuarios";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(treeViewRoles);
            groupBox5.Location = new Point(461, 300);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(197, 523);
            groupBox5.TabIndex = 15;
            groupBox5.TabStop = false;
            groupBox5.Text = "Roles";
            // 
            // treeViewRoles
            // 
            treeViewRoles.Location = new Point(6, 26);
            treeViewRoles.Name = "treeViewRoles";
            treeViewRoles.Size = new Size(184, 491);
            treeViewRoles.TabIndex = 13;
            treeViewRoles.AfterSelect += TreeViewRoles_AfterSelect;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(treeViewPermisos);
            groupBox6.Location = new Point(202, 300);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(251, 523);
            groupBox6.TabIndex = 15;
            groupBox6.TabStop = false;
            groupBox6.Text = "Permisos";
            // 
            // treeViewPermisos
            // 
            treeViewPermisos.Location = new Point(6, 26);
            treeViewPermisos.Name = "treeViewPermisos";
            treeViewPermisos.Size = new Size(238, 491);
            treeViewPermisos.TabIndex = 13;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(treeViewPermisosPorRol);
            groupBox7.Location = new Point(664, 300);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(218, 523);
            groupBox7.TabIndex = 15;
            groupBox7.TabStop = false;
            groupBox7.Text = "Permisos por Rol";
            // 
            // treeViewPermisosPorRol
            // 
            treeViewPermisosPorRol.Location = new Point(6, 26);
            treeViewPermisosPorRol.Name = "treeViewPermisosPorRol";
            treeViewPermisosPorRol.Size = new Size(205, 491);
            treeViewPermisosPorRol.TabIndex = 13;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(treeViewRolesPermisosUsuario);
            groupBox8.Location = new Point(888, 300);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(239, 523);
            groupBox8.TabIndex = 15;
            groupBox8.TabStop = false;
            groupBox8.Text = "Roles/Permisos de Usuario";
            // 
            // treeViewRolesPermisosUsuario
            // 
            treeViewRolesPermisosUsuario.Location = new Point(6, 26);
            treeViewRolesPermisosUsuario.Name = "treeViewRolesPermisosUsuario";
            treeViewRolesPermisosUsuario.Size = new Size(226, 491);
            treeViewRolesPermisosUsuario.TabIndex = 13;
            // 
            // groupBox9
            // 
            groupBox9.Controls.Add(btnQuitarRolAUsuario);
            groupBox9.Controls.Add(btnAgregarRolAUsuario);
            groupBox9.Location = new Point(13, 162);
            groupBox9.Name = "groupBox9";
            groupBox9.Size = new Size(275, 70);
            groupBox9.TabIndex = 16;
            groupBox9.TabStop = false;
            groupBox9.Text = "Roles a Usuario";
            // 
            // btnQuitarRolAUsuario
            // 
            btnQuitarRolAUsuario.Location = new Point(145, 22);
            btnQuitarRolAUsuario.Name = "btnQuitarRolAUsuario";
            btnQuitarRolAUsuario.Size = new Size(125, 37);
            btnQuitarRolAUsuario.TabIndex = 10;
            btnQuitarRolAUsuario.Text = "Quitar rol";
            btnQuitarRolAUsuario.UseVisualStyleBackColor = true;
            btnQuitarRolAUsuario.Click += btnDesasociarRolAUsuario_Click;
            // 
            // btnAgregarRolAUsuario
            // 
            btnAgregarRolAUsuario.Location = new Point(6, 22);
            btnAgregarRolAUsuario.Name = "btnAgregarRolAUsuario";
            btnAgregarRolAUsuario.Size = new Size(135, 37);
            btnAgregarRolAUsuario.TabIndex = 9;
            btnAgregarRolAUsuario.Text = "Agregar rol";
            btnAgregarRolAUsuario.UseVisualStyleBackColor = true;
            btnAgregarRolAUsuario.Click += btnAsociarRolAUsuario_Click;
            // 
            // groupBox10
            // 
            groupBox10.Controls.Add(btnQuitarPermisoAUsuario);
            groupBox10.Controls.Add(btnAgregarPermisoAUsuario);
            groupBox10.Location = new Point(13, 230);
            groupBox10.Name = "groupBox10";
            groupBox10.Size = new Size(276, 70);
            groupBox10.TabIndex = 17;
            groupBox10.TabStop = false;
            groupBox10.Text = "Permisos a Usuario";
            // 
            // btnQuitarPermisoAUsuario
            // 
            btnQuitarPermisoAUsuario.Location = new Point(145, 25);
            btnQuitarPermisoAUsuario.Name = "btnQuitarPermisoAUsuario";
            btnQuitarPermisoAUsuario.Size = new Size(125, 37);
            btnQuitarPermisoAUsuario.TabIndex = 10;
            btnQuitarPermisoAUsuario.Text = "Quitar permiso";
            btnQuitarPermisoAUsuario.UseVisualStyleBackColor = true;
            btnQuitarPermisoAUsuario.Click += btnQuitarPermisoAUsuario_Click;
            // 
            // btnAgregarPermisoAUsuario
            // 
            btnAgregarPermisoAUsuario.Location = new Point(6, 25);
            btnAgregarPermisoAUsuario.Name = "btnAgregarPermisoAUsuario";
            btnAgregarPermisoAUsuario.Size = new Size(135, 37);
            btnAgregarPermisoAUsuario.TabIndex = 9;
            btnAgregarPermisoAUsuario.Text = "Agregar permiso";
            btnAgregarPermisoAUsuario.UseVisualStyleBackColor = true;
            btnAgregarPermisoAUsuario.Click += btnAgregarPermisoAUsuario_Click;
            // 
            // groupBox11
            // 
            groupBox11.Controls.Add(btnQuitarPermisoARol);
            groupBox11.Controls.Add(btnAsociarPermisoARol);
            groupBox11.Location = new Point(737, 162);
            groupBox11.Name = "groupBox11";
            groupBox11.Size = new Size(186, 138);
            groupBox11.TabIndex = 18;
            groupBox11.TabStop = false;
            groupBox11.Text = "Permisos a Rol";
            // 
            // btnQuitarPermisoARol
            // 
            btnQuitarPermisoARol.Location = new Point(6, 80);
            btnQuitarPermisoARol.Name = "btnQuitarPermisoARol";
            btnQuitarPermisoARol.Size = new Size(170, 44);
            btnQuitarPermisoARol.TabIndex = 10;
            btnQuitarPermisoARol.Text = "Quitar permiso a Rol";
            btnQuitarPermisoARol.UseVisualStyleBackColor = true;
            btnQuitarPermisoARol.Click += btnQuitarPermisoARol_Click;
            // 
            // btnAsociarPermisoARol
            // 
            btnAsociarPermisoARol.Location = new Point(6, 25);
            btnAsociarPermisoARol.Name = "btnAsociarPermisoARol";
            btnAsociarPermisoARol.Size = new Size(170, 44);
            btnAsociarPermisoARol.TabIndex = 9;
            btnAsociarPermisoARol.Text = "Asociar Permiso a Rol";
            btnAsociarPermisoARol.UseVisualStyleBackColor = true;
            btnAsociarPermisoARol.Click += btnAsociarPermisoARol_Click;
            // 
            // groupBox12
            // 
            groupBox12.Controls.Add(textBoxIdRolAsociar);
            groupBox12.Controls.Add(label12);
            groupBox12.Controls.Add(label13);
            groupBox12.Controls.Add(textBoxNombreRolAsociar);
            groupBox12.Controls.Add(comboBoxRoles);
            groupBox12.Controls.Add(label11);
            groupBox12.Controls.Add(btnDesasociarRolAUsuario);
            groupBox12.Controls.Add(btnAsociarRolAUsuario);
            groupBox12.Location = new Point(294, 160);
            groupBox12.Name = "groupBox12";
            groupBox12.Size = new Size(437, 140);
            groupBox12.TabIndex = 19;
            groupBox12.TabStop = false;
            groupBox12.Text = "Rol para asociar/desasociar otro rol";
            // 
            // textBoxIdRolAsociar
            // 
            textBoxIdRolAsociar.Location = new Point(80, 26);
            textBoxIdRolAsociar.Name = "textBoxIdRolAsociar";
            textBoxIdRolAsociar.Size = new Size(65, 27);
            textBoxIdRolAsociar.TabIndex = 20;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(12, 32);
            label12.Name = "label12";
            label12.Size = new Size(24, 20);
            label12.TabIndex = 21;
            label12.Text = "ID";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(12, 62);
            label13.Name = "label13";
            label13.Size = new Size(64, 20);
            label13.TabIndex = 23;
            label13.Text = "Nombre";
            // 
            // textBoxNombreRolAsociar
            // 
            textBoxNombreRolAsociar.Location = new Point(80, 58);
            textBoxNombreRolAsociar.Name = "textBoxNombreRolAsociar";
            textBoxNombreRolAsociar.Size = new Size(157, 27);
            textBoxNombreRolAsociar.TabIndex = 22;
            // 
            // comboBoxRoles
            // 
            comboBoxRoles.FormattingEnabled = true;
            comboBoxRoles.Location = new Point(80, 91);
            comboBoxRoles.Name = "comboBoxRoles";
            comboBoxRoles.Size = new Size(157, 28);
            comboBoxRoles.TabIndex = 19;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(12, 94);
            label11.Name = "label11";
            label11.Size = new Size(45, 20);
            label11.TabIndex = 11;
            label11.Text = "Roles";
            // 
            // btnDesasociarRolAUsuario
            // 
            btnDesasociarRolAUsuario.Location = new Point(263, 80);
            btnDesasociarRolAUsuario.Name = "btnDesasociarRolAUsuario";
            btnDesasociarRolAUsuario.Size = new Size(168, 49);
            btnDesasociarRolAUsuario.TabIndex = 10;
            btnDesasociarRolAUsuario.Text = "Desasociar roles a Usuario";
            btnDesasociarRolAUsuario.UseVisualStyleBackColor = true;
            btnDesasociarRolAUsuario.Click += btnDesasociarRolAUsuario_Click;
            // 
            // btnAsociarRolAUsuario
            // 
            btnAsociarRolAUsuario.Location = new Point(263, 23);
            btnAsociarRolAUsuario.Name = "btnAsociarRolAUsuario";
            btnAsociarRolAUsuario.Size = new Size(168, 49);
            btnAsociarRolAUsuario.TabIndex = 9;
            btnAsociarRolAUsuario.Text = "Asociar roles a Usuario";
            btnAsociarRolAUsuario.UseVisualStyleBackColor = true;
            btnAsociarRolAUsuario.Click += btnAsociarRolAUsuario_Click;
            // 
            // groupBox13
            // 
            groupBox13.Controls.Add(btnSalir);
            groupBox13.Controls.Add(btnLimpiar);
            groupBox13.Location = new Point(929, 162);
            groupBox13.Name = "groupBox13";
            groupBox13.Size = new Size(198, 138);
            groupBox13.TabIndex = 20;
            groupBox13.TabStop = false;
            groupBox13.Text = "Opciones";
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(6, 80);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(170, 44);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(6, 25);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(170, 44);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar campos";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // FormPermisos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1142, 835);
            Controls.Add(groupBox13);
            Controls.Add(groupBox5);
            Controls.Add(groupBox12);
            Controls.Add(groupBox11);
            Controls.Add(groupBox10);
            Controls.Add(groupBox9);
            Controls.Add(groupBox8);
            Controls.Add(groupBox7);
            Controls.Add(groupBox6);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormPermisos";
            Text = "FormPermisos";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox7.ResumeLayout(false);
            groupBox8.ResumeLayout(false);
            groupBox9.ResumeLayout(false);
            groupBox10.ResumeLayout(false);
            groupBox11.ResumeLayout(false);
            groupBox12.ResumeLayout(false);
            groupBox12.PerformLayout();
            groupBox13.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBoxIdUsuario;
        private Label label1;
        private Label label2;
        private TextBox textBoxNombreUsuario;
        private Label label3;
        private TextBox textBoxClaveUsuario;
        private GroupBox groupBox1;
        private CheckBox checkBoxActivo;
        private CheckBox checkBoxBloqueado;
        private GroupBox groupBox2;
        private TextBox textBoxIdRol;
        private Label label5;
        private Label label6;
        private TextBox textBoxNombreRol;
        private Label label7;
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
        private ComboBox comboBoxItem;
        private Label label10;
        private ComboBox comboBoxMenu;
        private Label label9;
        private GroupBox groupBox9;
        private Button btnQuitarRolAUsuario;
        private Button btnAgregarRolAUsuario;
        private GroupBox groupBox10;
        private Button btnQuitarPermisoAUsuario;
        private Button btnAgregarPermisoAUsuario;
        private GroupBox groupBox11;
        private Button btnQuitarPermisoARol;
        private Button btnAsociarPermisoARol;
        private GroupBox groupBox12;
        private Button btnDesasociarRolAUsuario;
        private Button btnAsociarRolAUsuario;
        private ComboBox comboBoxRoles;
        private Label label11;
        private TextBox textBoxIdRolAsociar;
        private Label label12;
        private Label label13;
        private TextBox textBoxNombreRolAsociar;
        private GroupBox groupBox13;
        private Button btnSalir;
        private Button btnLimpiar;
    }
}