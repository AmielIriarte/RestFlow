using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class FormUsuarios
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox groupBoxListado;
        private DataGridView dgvUsuarios;
        private GroupBox groupBoxDatos;
        private TextBox txtId;
        private TextBox txtNombre;
        private TextBox txtClave;
        private TextBox txtTelefono;
        private MaterialSkin.Controls.MaterialCheckbox chkDeshabilitar;
        private MaterialSkin.Controls.MaterialLabel lblId;
        private MaterialSkin.Controls.MaterialLabel lblNombre;
        private MaterialSkin.Controls.MaterialLabel lblClave;
        private MaterialSkin.Controls.MaterialLabel lblTelefono;
        private MaterialSkin.Controls.MaterialButton btnAgregar;
        private MaterialSkin.Controls.MaterialButton btnModificar;
        private MaterialSkin.Controls.MaterialButton btnDesactivar;
        private MaterialSkin.Controls.MaterialButton btnLimpiar;
        private MaterialSkin.Controls.MaterialButton btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBoxListado = new GroupBox();
            this.dgvUsuarios = new DataGridView();
            this.groupBoxDatos = new GroupBox();
            this.btnCerrar = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
            this.btnDesactivar = new MaterialSkin.Controls.MaterialButton();
            this.btnModificar = new MaterialSkin.Controls.MaterialButton();
            this.btnAgregar = new MaterialSkin.Controls.MaterialButton();
            this.chkDeshabilitar = new MaterialSkin.Controls.MaterialCheckbox();
            this.txtTelefono = new TextBox();
            this.txtClave = new TextBox();
            this.txtNombre = new TextBox();
            this.txtId = new TextBox();
            this.lblTelefono = new MaterialSkin.Controls.MaterialLabel();
            this.lblClave = new MaterialSkin.Controls.MaterialLabel();
            this.lblNombre = new MaterialSkin.Controls.MaterialLabel();
            this.lblId = new MaterialSkin.Controls.MaterialLabel();
            this.groupBoxListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.groupBoxDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxListado
            // 
            this.groupBoxListado.BackColor = Color.FromArgb(245, 247, 250);
            this.groupBoxListado.Controls.Add(this.dgvUsuarios);
            this.groupBoxListado.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.groupBoxListado.ForeColor = Color.FromArgb(222, 0, 0, 0);
            this.groupBoxListado.Location = new Point(18, 74);
            this.groupBoxListado.Name = "groupBoxListado";
            this.groupBoxListado.Size = new Size(420, 470);
            this.groupBoxListado.TabIndex = 0;
            this.groupBoxListado.TabStop = false;
            this.groupBoxListado.Text = "Usuarios existentes";
            // 
            // dgvUsuarios
            // 
            this.dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsuarios.Location = new Point(10, 24);
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.RowHeadersWidth = 51;
            this.dgvUsuarios.Size = new Size(400, 436);
            this.dgvUsuarios.TabIndex = 0;
            this.dgvUsuarios.SelectionChanged += new System.EventHandler(this.dgvUsuarios_SelectionChanged);
            // 
            // groupBoxDatos
            // 
            this.groupBoxDatos.BackColor = Color.FromArgb(245, 247, 250);
            this.groupBoxDatos.Controls.Add(this.btnCerrar);
            this.groupBoxDatos.Controls.Add(this.btnLimpiar);
            this.groupBoxDatos.Controls.Add(this.btnDesactivar);
            this.groupBoxDatos.Controls.Add(this.btnModificar);
            this.groupBoxDatos.Controls.Add(this.btnAgregar);
            this.groupBoxDatos.Controls.Add(this.chkDeshabilitar);
            this.groupBoxDatos.Controls.Add(this.txtTelefono);
            this.groupBoxDatos.Controls.Add(this.txtClave);
            this.groupBoxDatos.Controls.Add(this.txtNombre);
            this.groupBoxDatos.Controls.Add(this.txtId);
            this.groupBoxDatos.Controls.Add(this.lblTelefono);
            this.groupBoxDatos.Controls.Add(this.lblClave);
            this.groupBoxDatos.Controls.Add(this.lblNombre);
            this.groupBoxDatos.Controls.Add(this.lblId);
            this.groupBoxDatos.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.groupBoxDatos.ForeColor = Color.FromArgb(222, 0, 0, 0);
            this.groupBoxDatos.Location = new Point(450, 74);
            this.groupBoxDatos.Name = "groupBoxDatos";
            this.groupBoxDatos.Size = new Size(410, 470);
            this.groupBoxDatos.TabIndex = 1;
            this.groupBoxDatos.TabStop = false;
            this.groupBoxDatos.Text = "ABM de usuarios";
            // 
            // btnCerrar
            // 
            this.btnCerrar.AutoSize = false;
            this.btnCerrar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnCerrar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCerrar.Depth = 0;
            this.btnCerrar.HighEmphasis = true;
            this.btnCerrar.Icon = null;
            this.btnCerrar.Location = new Point(288, 412);
            this.btnCerrar.Margin = new Padding(4, 6, 4, 6);
            this.btnCerrar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.NoAccentTextColor = Color.Empty;
            this.btnCerrar.Size = new Size(110, 36);
            this.btnCerrar.TabIndex = 13;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCerrar.UseAccentColor = false;
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.AutoSize = false;
            this.btnLimpiar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnLimpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLimpiar.Depth = 0;
            this.btnLimpiar.HighEmphasis = true;
            this.btnLimpiar.Icon = null;
            this.btnLimpiar.Location = new Point(208, 228);
            this.btnLimpiar.Margin = new Padding(4, 6, 4, 6);
            this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.NoAccentTextColor = Color.Empty;
            this.btnLimpiar.Size = new Size(170, 36);
            this.btnLimpiar.TabIndex = 12;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiar.UseAccentColor = false;
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnDesactivar
            // 
            this.btnDesactivar.AutoSize = false;
            this.btnDesactivar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnDesactivar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDesactivar.Depth = 0;
            this.btnDesactivar.HighEmphasis = true;
            this.btnDesactivar.Icon = null;
            this.btnDesactivar.Location = new Point(18, 228);
            this.btnDesactivar.Margin = new Padding(4, 6, 4, 6);
            this.btnDesactivar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDesactivar.Name = "btnDesactivar";
            this.btnDesactivar.NoAccentTextColor = Color.Empty;
            this.btnDesactivar.Size = new Size(170, 36);
            this.btnDesactivar.TabIndex = 11;
            this.btnDesactivar.Text = "Desactivar";
            this.btnDesactivar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnDesactivar.UseAccentColor = false;
            this.btnDesactivar.UseVisualStyleBackColor = true;
            this.btnDesactivar.Click += new System.EventHandler(this.btnDesactivar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.AutoSize = false;
            this.btnModificar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnModificar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnModificar.Depth = 0;
            this.btnModificar.HighEmphasis = true;
            this.btnModificar.Icon = null;
            this.btnModificar.Location = new Point(208, 182);
            this.btnModificar.Margin = new Padding(4, 6, 4, 6);
            this.btnModificar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.NoAccentTextColor = Color.Empty;
            this.btnModificar.Size = new Size(170, 36);
            this.btnModificar.TabIndex = 10;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnModificar.UseAccentColor = false;
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.AutoSize = false;
            this.btnAgregar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.btnAgregar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAgregar.Depth = 0;
            this.btnAgregar.HighEmphasis = true;
            this.btnAgregar.Icon = null;
            this.btnAgregar.Location = new Point(18, 182);
            this.btnAgregar.Margin = new Padding(4, 6, 4, 6);
            this.btnAgregar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.NoAccentTextColor = Color.Empty;
            this.btnAgregar.Size = new Size(170, 36);
            this.btnAgregar.TabIndex = 9;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAgregar.UseAccentColor = false;
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // chkDeshabilitar
            // 
            this.chkDeshabilitar.AutoSize = true;
            this.chkDeshabilitar.Depth = 0;
            this.chkDeshabilitar.Location = new Point(18, 140);
            this.chkDeshabilitar.Margin = new Padding(0);
            this.chkDeshabilitar.MouseLocation = new Point(-1, -1);
            this.chkDeshabilitar.MouseState = MaterialSkin.MouseState.HOVER;
            this.chkDeshabilitar.Name = "chkDeshabilitar";
            this.chkDeshabilitar.Ripple = true;
            this.chkDeshabilitar.Size = new Size(120, 37);
            this.chkDeshabilitar.TabIndex = 8;
            this.chkDeshabilitar.Text = "Deshabilitar";
            this.chkDeshabilitar.UseVisualStyleBackColor = true;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new Point(118, 107);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new Size(260, 23);
            this.txtTelefono.TabIndex = 7;
            // 
            // txtClave
            // 
            this.txtClave.Location = new Point(118, 79);
            this.txtClave.Name = "txtClave";
            this.txtClave.Size = new Size(260, 23);
            this.txtClave.TabIndex = 6;
            this.txtClave.UseSystemPasswordChar = true;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new Point(118, 51);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new Size(260, 23);
            this.txtNombre.TabIndex = 5;
            // 
            // txtId
            // 
            this.txtId.Location = new Point(118, 23);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new Size(80, 23);
            this.txtId.TabIndex = 4;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Depth = 0;
            this.lblTelefono.Location = new Point(18, 109);
            this.lblTelefono.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new Size(65, 19);
            this.lblTelefono.TabIndex = 3;
            this.lblTelefono.Text = "Teléfono";
            // 
            // lblClave
            // 
            this.lblClave.AutoSize = true;
            this.lblClave.Depth = 0;
            this.lblClave.Location = new Point(18, 81);
            this.lblClave.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblClave.Name = "lblClave";
            this.lblClave.Size = new Size(82, 19);
            this.lblClave.TabIndex = 2;
            this.lblClave.Text = "Contraseña";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Depth = 0;
            this.lblNombre.Location = new Point(18, 53);
            this.lblNombre.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new Size(57, 19);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Depth = 0;
            this.lblId.Location = new Point(18, 25);
            this.lblId.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblId.Name = "lblId";
            this.lblId.Size = new Size(16, 19);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "ID";
            // 
            // FormUsuarios
            // 
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(880, 564);
            this.Controls.Add(this.groupBoxDatos);
            this.Controls.Add(this.groupBoxListado);
            this.Name = "FormUsuarios";
            this.Padding = new Padding(3, 64, 3, 3);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Gestión de usuarios";
            this.groupBoxListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.groupBoxDatos.ResumeLayout(false);
            this.groupBoxDatos.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
