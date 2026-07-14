using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class UserControlBackup
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvBackups;
        private MaterialSkin.Controls.MaterialTextBox2 textBoxDescripcion;
        private MaterialSkin.Controls.MaterialButton btnCrearBackup;
        private MaterialSkin.Controls.MaterialButton btnRestaurar;
        private MaterialSkin.Controls.MaterialButton btnEliminar;
        private MaterialSkin.Controls.MaterialButton btnRecargar;
        private MaterialSkin.Controls.MaterialButton btnVerArchivos;
        private MaterialSkin.Controls.MaterialButton btnLimpiarAntiguos;
        private MaterialSkin.Controls.MaterialButton btnRestaurarDatosPrueba;
        private MaterialSkin.Controls.MaterialLabel labelDescripcion;
        private MaterialSkin.Controls.MaterialLabel labelTotalBackups;
        private MaterialSkin.Controls.MaterialLabel labelTamanioTotal;
        private MaterialSkin.Controls.MaterialLabel labelUltimoBackup;
        private MaterialSkin.Controls.MaterialLabel labelInfoSeleccionado;
        private System.Windows.Forms.GroupBox groupBoxNuevoBackup;
        private System.Windows.Forms.GroupBox groupBoxOpciones;
        private System.Windows.Forms.GroupBox groupBoxInformacion;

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
            this.dgvBackups = new System.Windows.Forms.DataGridView();
            this.textBoxDescripcion = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnCrearBackup = new MaterialSkin.Controls.MaterialButton();
            this.btnRestaurar = new MaterialSkin.Controls.MaterialButton();
            this.btnEliminar = new MaterialSkin.Controls.MaterialButton();
            this.btnRecargar = new MaterialSkin.Controls.MaterialButton();
            this.btnVerArchivos = new MaterialSkin.Controls.MaterialButton();
            this.btnLimpiarAntiguos = new MaterialSkin.Controls.MaterialButton();
            this.btnRestaurarDatosPrueba = new MaterialSkin.Controls.MaterialButton();
            this.labelDescripcion = new MaterialSkin.Controls.MaterialLabel();
            this.labelTotalBackups = new MaterialSkin.Controls.MaterialLabel();
            this.labelTamanioTotal = new MaterialSkin.Controls.MaterialLabel();
            this.labelUltimoBackup = new MaterialSkin.Controls.MaterialLabel();
            this.labelInfoSeleccionado = new MaterialSkin.Controls.MaterialLabel();
            this.groupBoxNuevoBackup = new System.Windows.Forms.GroupBox();
            this.groupBoxOpciones = new System.Windows.Forms.GroupBox();
            this.btnSalir = new MaterialSkin.Controls.MaterialButton();
            this.groupBoxInformacion = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).BeginInit();
            this.groupBoxNuevoBackup.SuspendLayout();
            this.groupBoxOpciones.SuspendLayout();
            this.groupBoxInformacion.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvBackups
            // 
            this.dgvBackups.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBackups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBackups.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvBackups.Location = new System.Drawing.Point(18, 305);
            this.dgvBackups.Name = "dgvBackups";
            this.dgvBackups.RowHeadersWidth = 51;
            this.dgvBackups.Size = new System.Drawing.Size(1340, 470);
            this.dgvBackups.TabIndex = 0;
            // 
            // textBoxDescripcion
            // 
            this.textBoxDescripcion.AnimateReadOnly = false;
            this.textBoxDescripcion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxDescripcion.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.textBoxDescripcion.Depth = 0;
            this.textBoxDescripcion.HideSelection = true;
            this.textBoxDescripcion.Hint = "";
            this.textBoxDescripcion.LeadingIcon = null;
            this.textBoxDescripcion.Location = new System.Drawing.Point(11, 42);
            this.textBoxDescripcion.MaxLength = 32767;
            this.textBoxDescripcion.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxDescripcion.Name = "textBoxDescripcion";
            this.textBoxDescripcion.PasswordChar = '\0';
            this.textBoxDescripcion.PrefixSuffixText = null;
            this.textBoxDescripcion.ReadOnly = false;
            this.textBoxDescripcion.SelectedText = "";
            this.textBoxDescripcion.SelectionLength = 0;
            this.textBoxDescripcion.SelectionStart = 0;
            this.textBoxDescripcion.ShortcutsEnabled = true;
            this.textBoxDescripcion.Size = new System.Drawing.Size(329, 48);
            this.textBoxDescripcion.TabIndex = 1;
            this.textBoxDescripcion.TabStop = true;
            this.textBoxDescripcion.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.textBoxDescripcion.TrailingIcon = null;
            this.textBoxDescripcion.UseSystemPasswordChar = false;
            // 
            // btnCrearBackup
            // 
            this.btnCrearBackup.AutoSize = false;
            this.btnCrearBackup.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCrearBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnCrearBackup.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCrearBackup.Depth = 0;
            this.btnCrearBackup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCrearBackup.HighEmphasis = true;
            this.btnCrearBackup.Icon = null;
            this.btnCrearBackup.Location = new System.Drawing.Point(347, 31);
            this.btnCrearBackup.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCrearBackup.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCrearBackup.Name = "btnCrearBackup";
            this.btnCrearBackup.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCrearBackup.Size = new System.Drawing.Size(93, 45);
            this.btnCrearBackup.TabIndex = 2;
            this.btnCrearBackup.Text = "Crear Backup";
            this.btnCrearBackup.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCrearBackup.UseAccentColor = false;
            this.btnCrearBackup.UseVisualStyleBackColor = false;
            this.btnCrearBackup.Click += new System.EventHandler(this.btnCrearBackup_Click);
            // 
            // btnRestaurar
            // 
            this.btnRestaurar.AutoSize = false;
            this.btnRestaurar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRestaurar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnRestaurar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRestaurar.Depth = 0;
            this.btnRestaurar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnRestaurar.HighEmphasis = true;
            this.btnRestaurar.Icon = null;
            this.btnRestaurar.Location = new System.Drawing.Point(21, 35);
            this.btnRestaurar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRestaurar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRestaurar.Name = "btnRestaurar";
            this.btnRestaurar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRestaurar.Size = new System.Drawing.Size(96, 36);
            this.btnRestaurar.TabIndex = 0;
            this.btnRestaurar.Text = "Restaurar";
            this.btnRestaurar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRestaurar.UseAccentColor = false;
            this.btnRestaurar.UseVisualStyleBackColor = false;
            this.btnRestaurar.Click += new System.EventHandler(this.btnRestaurar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.AutoSize = false;
            this.btnEliminar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnEliminar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEliminar.Depth = 0;
            this.btnEliminar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEliminar.HighEmphasis = true;
            this.btnEliminar.Icon = null;
            this.btnEliminar.Location = new System.Drawing.Point(125, 35);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEliminar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEliminar.Size = new System.Drawing.Size(88, 36);
            this.btnEliminar.TabIndex = 1;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEliminar.UseAccentColor = false;
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnRecargar
            // 
            this.btnRecargar.AutoSize = false;
            this.btnRecargar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRecargar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnRecargar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRecargar.Depth = 0;
            this.btnRecargar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnRecargar.HighEmphasis = true;
            this.btnRecargar.Icon = null;
            this.btnRecargar.Location = new System.Drawing.Point(353, 35);
            this.btnRecargar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRecargar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRecargar.Name = "btnRecargar";
            this.btnRecargar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRecargar.Size = new System.Drawing.Size(96, 36);
            this.btnRecargar.TabIndex = 3;
            this.btnRecargar.Text = "Recargar";
            this.btnRecargar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRecargar.UseAccentColor = false;
            this.btnRecargar.UseVisualStyleBackColor = false;
            this.btnRecargar.Click += new System.EventHandler(this.btnRecargar_Click);
            // 
            // btnVerArchivos
            // 
            this.btnVerArchivos.AutoSize = false;
            this.btnVerArchivos.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnVerArchivos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnVerArchivos.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnVerArchivos.Depth = 0;
            this.btnVerArchivos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnVerArchivos.HighEmphasis = true;
            this.btnVerArchivos.Icon = null;
            this.btnVerArchivos.Location = new System.Drawing.Point(221, 35);
            this.btnVerArchivos.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnVerArchivos.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnVerArchivos.Name = "btnVerArchivos";
            this.btnVerArchivos.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnVerArchivos.Size = new System.Drawing.Size(124, 36);
            this.btnVerArchivos.TabIndex = 2;
            this.btnVerArchivos.Text = "Ver Archivos";
            this.btnVerArchivos.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnVerArchivos.UseAccentColor = false;
            this.btnVerArchivos.UseVisualStyleBackColor = false;
            this.btnVerArchivos.Click += new System.EventHandler(this.btnVerArchivos_Click);
            // 
            // btnLimpiarAntiguos
            // 
            this.btnLimpiarAntiguos.AutoSize = false;
            this.btnLimpiarAntiguos.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLimpiarAntiguos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnLimpiarAntiguos.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLimpiarAntiguos.Depth = 0;
            this.btnLimpiarAntiguos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLimpiarAntiguos.HighEmphasis = true;
            this.btnLimpiarAntiguos.Icon = null;
            this.btnLimpiarAntiguos.Location = new System.Drawing.Point(457, 35);
            this.btnLimpiarAntiguos.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLimpiarAntiguos.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiarAntiguos.Name = "btnLimpiarAntiguos";
            this.btnLimpiarAntiguos.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiarAntiguos.Size = new System.Drawing.Size(148, 36);
            this.btnLimpiarAntiguos.TabIndex = 4;
            this.btnLimpiarAntiguos.Text = "Limpiar Backups";
            this.btnLimpiarAntiguos.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiarAntiguos.UseAccentColor = false;
            this.btnLimpiarAntiguos.UseVisualStyleBackColor = false;
            this.btnLimpiarAntiguos.Click += new System.EventHandler(this.btnLimpiarAntiguos_Click);
            // 
            // btnRestaurarDatosPrueba
            // 
            this.btnRestaurarDatosPrueba.AutoSize = false;
            this.btnRestaurarDatosPrueba.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnRestaurarDatosPrueba.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnRestaurarDatosPrueba.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnRestaurarDatosPrueba.Depth = 0;
            this.btnRestaurarDatosPrueba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnRestaurarDatosPrueba.HighEmphasis = true;
            this.btnRestaurarDatosPrueba.Icon = null;
            this.btnRestaurarDatosPrueba.Location = new System.Drawing.Point(613, 35);
            this.btnRestaurarDatosPrueba.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRestaurarDatosPrueba.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRestaurarDatosPrueba.Name = "btnRestaurarDatosPrueba";
            this.btnRestaurarDatosPrueba.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRestaurarDatosPrueba.Size = new System.Drawing.Size(142, 36);
            this.btnRestaurarDatosPrueba.TabIndex = 6;
            this.btnRestaurarDatosPrueba.Text = "Datos prueba";
            this.btnRestaurarDatosPrueba.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnRestaurarDatosPrueba.UseAccentColor = false;
            this.btnRestaurarDatosPrueba.UseVisualStyleBackColor = false;
            this.btnRestaurarDatosPrueba.Click += new System.EventHandler(this.btnRestaurarDatosPrueba_Click);
            // 
            // labelDescripcion
            // 
            this.labelDescripcion.AutoSize = true;
            this.labelDescripcion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelDescripcion.Depth = 0;
            this.labelDescripcion.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelDescripcion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelDescripcion.Location = new System.Drawing.Point(11, 22);
            this.labelDescripcion.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelDescripcion.Name = "labelDescripcion";
            this.labelDescripcion.Size = new System.Drawing.Size(164, 19);
            this.labelDescripcion.TabIndex = 0;
            this.labelDescripcion.Text = "Descripción (opcional):";
            // 
            // labelTotalBackups
            // 
            this.labelTotalBackups.AutoSize = true;
            this.labelTotalBackups.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelTotalBackups.Depth = 0;
            this.labelTotalBackups.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelTotalBackups.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelTotalBackups.Location = new System.Drawing.Point(11, 22);
            this.labelTotalBackups.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelTotalBackups.Name = "labelTotalBackups";
            this.labelTotalBackups.Size = new System.Drawing.Size(119, 19);
            this.labelTotalBackups.TabIndex = 0;
            this.labelTotalBackups.Text = "Total: 0 backups";
            // 
            // labelTamanioTotal
            // 
            this.labelTamanioTotal.AutoSize = true;
            this.labelTamanioTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelTamanioTotal.Depth = 0;
            this.labelTamanioTotal.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelTamanioTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelTamanioTotal.Location = new System.Drawing.Point(322, 22);
            this.labelTamanioTotal.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelTamanioTotal.Name = "labelTamanioTotal";
            this.labelTamanioTotal.Size = new System.Drawing.Size(138, 19);
            this.labelTamanioTotal.TabIndex = 1;
            this.labelTamanioTotal.Text = "Tamaño total: 0 KB";
            // 
            // labelUltimoBackup
            // 
            this.labelUltimoBackup.AutoSize = true;
            this.labelUltimoBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelUltimoBackup.Depth = 0;
            this.labelUltimoBackup.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelUltimoBackup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelUltimoBackup.Location = new System.Drawing.Point(674, 22);
            this.labelUltimoBackup.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelUltimoBackup.Name = "labelUltimoBackup";
            this.labelUltimoBackup.Size = new System.Drawing.Size(208, 19);
            this.labelUltimoBackup.TabIndex = 2;
            this.labelUltimoBackup.Text = "Último backup: No disponible";
            // 
            // labelInfoSeleccionado
            // 
            this.labelInfoSeleccionado.AutoSize = true;
            this.labelInfoSeleccionado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelInfoSeleccionado.Depth = 0;
            this.labelInfoSeleccionado.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelInfoSeleccionado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelInfoSeleccionado.Location = new System.Drawing.Point(18, 280);
            this.labelInfoSeleccionado.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelInfoSeleccionado.Name = "labelInfoSeleccionado";
            this.labelInfoSeleccionado.Size = new System.Drawing.Size(310, 19);
            this.labelInfoSeleccionado.TabIndex = 4;
            this.labelInfoSeleccionado.Text = "Seleccione un backup para ver más detalles";
            // 
            // groupBoxNuevoBackup
            // 
            this.groupBoxNuevoBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.groupBoxNuevoBackup.Controls.Add(this.labelDescripcion);
            this.groupBoxNuevoBackup.Controls.Add(this.textBoxDescripcion);
            this.groupBoxNuevoBackup.Controls.Add(this.btnCrearBackup);
            this.groupBoxNuevoBackup.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBoxNuevoBackup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBoxNuevoBackup.Location = new System.Drawing.Point(18, 72);
            this.groupBoxNuevoBackup.Name = "groupBoxNuevoBackup";
            this.groupBoxNuevoBackup.Size = new System.Drawing.Size(451, 130);
            this.groupBoxNuevoBackup.TabIndex = 1;
            this.groupBoxNuevoBackup.TabStop = false;
            this.groupBoxNuevoBackup.Text = "Crear Nuevo Backup";
            // 
            // groupBoxOpciones
            // 
            this.groupBoxOpciones.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxOpciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.groupBoxOpciones.Controls.Add(this.btnSalir);
            this.groupBoxOpciones.Controls.Add(this.btnRestaurar);
            this.groupBoxOpciones.Controls.Add(this.btnEliminar);
            this.groupBoxOpciones.Controls.Add(this.btnRecargar);
            this.groupBoxOpciones.Controls.Add(this.btnVerArchivos);
            this.groupBoxOpciones.Controls.Add(this.btnLimpiarAntiguos);
            this.groupBoxOpciones.Controls.Add(this.btnRestaurarDatosPrueba);
            this.groupBoxOpciones.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBoxOpciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBoxOpciones.Location = new System.Drawing.Point(475, 72);
            this.groupBoxOpciones.Name = "groupBoxOpciones";
            this.groupBoxOpciones.Size = new System.Drawing.Size(883, 130);
            this.groupBoxOpciones.TabIndex = 2;
            this.groupBoxOpciones.TabStop = false;
            this.groupBoxOpciones.Text = "Opciones";
            // 
            // btnSalir
            // 
            this.btnSalir.AutoSize = false;
            this.btnSalir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnSalir.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnSalir.Depth = 0;
            this.btnSalir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnSalir.HighEmphasis = true;
            this.btnSalir.Icon = null;
            this.btnSalir.Location = new System.Drawing.Point(457, 83);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSalir.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnSalir.Size = new System.Drawing.Size(148, 36);
            this.btnSalir.TabIndex = 5;
            this.btnSalir.Text = "Salir";
            this.btnSalir.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnSalir.UseAccentColor = false;
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // groupBoxInformacion
            // 
            this.groupBoxInformacion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxInformacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.groupBoxInformacion.Controls.Add(this.labelTotalBackups);
            this.groupBoxInformacion.Controls.Add(this.labelTamanioTotal);
            this.groupBoxInformacion.Controls.Add(this.labelUltimoBackup);
            this.groupBoxInformacion.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBoxInformacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBoxInformacion.Location = new System.Drawing.Point(18, 219);
            this.groupBoxInformacion.Name = "groupBoxInformacion";
            this.groupBoxInformacion.Size = new System.Drawing.Size(1340, 53);
            this.groupBoxInformacion.TabIndex = 3;
            this.groupBoxInformacion.TabStop = false;
            this.groupBoxInformacion.Text = "Información";
            // 
            // FormBackup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(1400, 802);
            this.Controls.Add(this.labelInfoSeleccionado);
            this.Controls.Add(this.groupBoxInformacion);
            this.Controls.Add(this.groupBoxOpciones);
            this.Controls.Add(this.groupBoxNuevoBackup);
            this.Controls.Add(this.dgvBackups);
            this.Name = "UserControlBackup";
            this.Padding = new System.Windows.Forms.Padding(3, 51, 3, 2);
                        this.Text = "Gestión de Backups";
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).EndInit();
            this.groupBoxNuevoBackup.ResumeLayout(false);
            this.groupBoxNuevoBackup.PerformLayout();
            this.groupBoxOpciones.ResumeLayout(false);
            this.groupBoxInformacion.ResumeLayout(false);
            this.groupBoxInformacion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private MaterialSkin.Controls.MaterialButton btnSalir;
    }
}


