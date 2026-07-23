namespace UI
{
    partial class UserControlAdministracion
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
            this.lblTitulo = new MaterialSkin.Controls.MaterialLabel();
            this.lblUsuario = new MaterialSkin.Controls.MaterialLabel();
            this.lblTelefono = new MaterialSkin.Controls.MaterialLabel();
            this.lblPermisos = new MaterialSkin.Controls.MaterialLabel();
            this.txtPermisos = new System.Windows.Forms.TextBox();
            this.lblUsuarios = new MaterialSkin.Controls.MaterialLabel();
            this.lblClientes = new MaterialSkin.Controls.MaterialLabel();
            this.lblProveedores = new MaterialSkin.Controls.MaterialLabel();
            this.lblInsumos = new MaterialSkin.Controls.MaterialLabel();
            this.lblFacturas = new MaterialSkin.Controls.MaterialLabel();
            this.lblPedidos = new MaterialSkin.Controls.MaterialLabel();
            this.lblOrdenes = new MaterialSkin.Controls.MaterialLabel();
            this.btnActualizar = new MaterialSkin.Controls.MaterialButton();
            this.btnGestionarUsuarios = new MaterialSkin.Controls.MaterialButton();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Depth = 0;
            this.lblTitulo.Location = new System.Drawing.Point(24, 28);
            this.lblTitulo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(188, 19);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Tag = "Titulo";
            this.lblTitulo.Text = "Panel de administración";
            //
            // lblUsuario
            //
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Depth = 0;
            this.lblUsuario.Location = new System.Drawing.Point(28, 78);
            this.lblUsuario.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(61, 19);
            this.lblUsuario.TabIndex = 1;
            this.lblUsuario.Text = "Usuario:";
            //
            // lblTelefono
            //
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Depth = 0;
            this.lblTelefono.Location = new System.Drawing.Point(28, 110);
            this.lblTelefono.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(70, 19);
            this.lblTelefono.TabIndex = 2;
            this.lblTelefono.Text = "Teléfono:";
            //
            // lblPermisos
            //
            this.lblPermisos.AutoSize = true;
            this.lblPermisos.Depth = 0;
            this.lblPermisos.Location = new System.Drawing.Point(28, 154);
            this.lblPermisos.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPermisos.Name = "lblPermisos";
            this.lblPermisos.Size = new System.Drawing.Size(140, 19);
            this.lblPermisos.TabIndex = 3;
            this.lblPermisos.Text = "Permisos efectivos:";
            //
            // txtPermisos
            //
            this.txtPermisos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPermisos.Location = new System.Drawing.Point(28, 180);
            this.txtPermisos.Multiline = true;
            this.txtPermisos.Name = "txtPermisos";
            this.txtPermisos.ReadOnly = true;
            this.txtPermisos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPermisos.Size = new System.Drawing.Size(1330, 110);
            this.txtPermisos.TabIndex = 4;
            //
            // lblUsuarios
            //
            this.lblUsuarios.AutoSize = true;
            this.lblUsuarios.Depth = 0;
            this.lblUsuarios.Location = new System.Drawing.Point(28, 330);
            this.lblUsuarios.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblUsuarios.Name = "lblUsuarios";
            this.lblUsuarios.Size = new System.Drawing.Size(79, 19);
            this.lblUsuarios.TabIndex = 5;
            this.lblUsuarios.Text = "Usuarios: 0";
            //
            // lblClientes
            //
            this.lblClientes.AutoSize = true;
            this.lblClientes.Depth = 0;
            this.lblClientes.Location = new System.Drawing.Point(260, 330);
            this.lblClientes.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblClientes.Name = "lblClientes";
            this.lblClientes.Size = new System.Drawing.Size(76, 19);
            this.lblClientes.TabIndex = 6;
            this.lblClientes.Text = "Clientes: 0";
            //
            // lblProveedores
            //
            this.lblProveedores.AutoSize = true;
            this.lblProveedores.Depth = 0;
            this.lblProveedores.Location = new System.Drawing.Point(500, 330);
            this.lblProveedores.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblProveedores.Name = "lblProveedores";
            this.lblProveedores.Size = new System.Drawing.Size(106, 19);
            this.lblProveedores.TabIndex = 7;
            this.lblProveedores.Text = "Proveedores: 0";
            //
            // lblInsumos
            //
            this.lblInsumos.AutoSize = true;
            this.lblInsumos.Depth = 0;
            this.lblInsumos.Location = new System.Drawing.Point(28, 374);
            this.lblInsumos.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblInsumos.Name = "lblInsumos";
            this.lblInsumos.Size = new System.Drawing.Size(77, 19);
            this.lblInsumos.TabIndex = 8;
            this.lblInsumos.Text = "Insumos: 0";
            //
            // lblFacturas
            //
            this.lblFacturas.AutoSize = true;
            this.lblFacturas.Depth = 0;
            this.lblFacturas.Location = new System.Drawing.Point(260, 374);
            this.lblFacturas.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblFacturas.Name = "lblFacturas";
            this.lblFacturas.Size = new System.Drawing.Size(76, 19);
            this.lblFacturas.TabIndex = 9;
            this.lblFacturas.Text = "Facturas: 0";
            //
            // lblPedidos
            //
            this.lblPedidos.AutoSize = true;
            this.lblPedidos.Depth = 0;
            this.lblPedidos.Location = new System.Drawing.Point(500, 374);
            this.lblPedidos.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblPedidos.Name = "lblPedidos";
            this.lblPedidos.Size = new System.Drawing.Size(72, 19);
            this.lblPedidos.TabIndex = 10;
            this.lblPedidos.Text = "Pedidos: 0";
            //
            // lblOrdenes
            //
            this.lblOrdenes.AutoSize = true;
            this.lblOrdenes.Depth = 0;
            this.lblOrdenes.Location = new System.Drawing.Point(28, 418);
            this.lblOrdenes.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblOrdenes.Name = "lblOrdenes";
            this.lblOrdenes.Size = new System.Drawing.Size(158, 19);
            this.lblOrdenes.TabIndex = 11;
            this.lblOrdenes.Text = "Reposiciones: 0";
            //
            // btnActualizar
            //
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualizar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnActualizar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnActualizar.Depth = 0;
            this.btnActualizar.HighEmphasis = true;
            this.btnActualizar.Icon = null;
            this.btnActualizar.Location = new System.Drawing.Point(1254, 72);
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnActualizar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnActualizar.Size = new System.Drawing.Size(104, 36);
            this.btnActualizar.TabIndex = 12;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnActualizar.UseAccentColor = false;
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.BtnActualizar_Click);
            //
            // btnGestionarUsuarios
            //
            this.btnGestionarUsuarios.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGestionarUsuarios.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnGestionarUsuarios.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnGestionarUsuarios.Depth = 0;
            this.btnGestionarUsuarios.HighEmphasis = true;
            this.btnGestionarUsuarios.Icon = null;
            this.btnGestionarUsuarios.Location = new System.Drawing.Point(1088, 72);
            this.btnGestionarUsuarios.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnGestionarUsuarios.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnGestionarUsuarios.Name = "btnGestionarUsuarios";
            this.btnGestionarUsuarios.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnGestionarUsuarios.Size = new System.Drawing.Size(154, 36);
            this.btnGestionarUsuarios.TabIndex = 13;
            this.btnGestionarUsuarios.Text = "ABM usuarios";
            this.btnGestionarUsuarios.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnGestionarUsuarios.UseAccentColor = false;
            this.btnGestionarUsuarios.UseVisualStyleBackColor = true;
            this.btnGestionarUsuarios.Click += new System.EventHandler(this.BtnGestionarUsuarios_Click);
            //
            // UserControlAdministracion
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnGestionarUsuarios);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.lblOrdenes);
            this.Controls.Add(this.lblPedidos);
            this.Controls.Add(this.lblFacturas);
            this.Controls.Add(this.lblInsumos);
            this.Controls.Add(this.lblProveedores);
            this.Controls.Add(this.lblClientes);
            this.Controls.Add(this.lblUsuarios);
            this.Controls.Add(this.txtPermisos);
            this.Controls.Add(this.lblPermisos);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblTitulo);
            this.Name = "UserControlAdministracion";
            this.Size = new System.Drawing.Size(1400, 802);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private MaterialSkin.Controls.MaterialLabel lblTitulo;
        private MaterialSkin.Controls.MaterialLabel lblUsuario;
        private MaterialSkin.Controls.MaterialLabel lblTelefono;
        private MaterialSkin.Controls.MaterialLabel lblPermisos;
        private System.Windows.Forms.TextBox txtPermisos;
        private MaterialSkin.Controls.MaterialLabel lblUsuarios;
        private MaterialSkin.Controls.MaterialLabel lblClientes;
        private MaterialSkin.Controls.MaterialLabel lblProveedores;
        private MaterialSkin.Controls.MaterialLabel lblInsumos;
        private MaterialSkin.Controls.MaterialLabel lblFacturas;
        private MaterialSkin.Controls.MaterialLabel lblPedidos;
        private MaterialSkin.Controls.MaterialLabel lblOrdenes;
        private MaterialSkin.Controls.MaterialButton btnActualizar;
        private MaterialSkin.Controls.MaterialButton btnGestionarUsuarios;
    }
}
