using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class UserControlBackup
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
            this.dgvBackups = new System.Windows.Forms.DataGridView();
            this.textBoxDescripcion = new System.Windows.Forms.TextBox();
            this.btnCrearBackup = new MaterialSkin.Controls.MaterialButton();
            this.btnRestaurar = new MaterialSkin.Controls.MaterialButton();
            this.btnEliminar = new MaterialSkin.Controls.MaterialButton();
            this.btnFiltrar = new MaterialSkin.Controls.MaterialButton();
            this.btnRestaurarDatosPrueba = new MaterialSkin.Controls.MaterialButton();
            this.labelDescripcion = new MaterialSkin.Controls.MaterialLabel();
            this.labelFiltroDesde = new MaterialSkin.Controls.MaterialLabel();
            this.labelFiltroHasta = new MaterialSkin.Controls.MaterialLabel();
            this.labelTotalBackups = new MaterialSkin.Controls.MaterialLabel();
            this.labelTamanioTotal = new MaterialSkin.Controls.MaterialLabel();
            this.labelUltimoBackup = new MaterialSkin.Controls.MaterialLabel();
            this.labelInfoSeleccionado = new MaterialSkin.Controls.MaterialLabel();
            this.dtpFiltroDesde = new System.Windows.Forms.DateTimePicker();
            this.dtpFiltroHasta = new System.Windows.Forms.DateTimePicker();
            this.groupBoxNuevoBackup = new System.Windows.Forms.GroupBox();
            this.groupBoxOpciones = new System.Windows.Forms.GroupBox();
            this.btnLimpiarFiltro = new MaterialSkin.Controls.MaterialButton();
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
            this.dgvBackups.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvBackups.Location = new System.Drawing.Point(18, 305);
            this.dgvBackups.Name = "dgvBackups";
            this.dgvBackups.RowHeadersWidth = 51;
            this.dgvBackups.Size = new System.Drawing.Size(1115, 470);
            this.dgvBackups.TabIndex = 0;
            this.dgvBackups.SelectionChanged += new System.EventHandler(this.dgvBackups_SelectionChanged);
            // 
            // textBoxDescripcion
            // 
            this.textBoxDescripcion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxDescripcion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.textBoxDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxDescripcion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.textBoxDescripcion.Location = new System.Drawing.Point(14, 56);
            this.textBoxDescripcion.Name = "textBoxDescripcion";
            this.textBoxDescripcion.Size = new System.Drawing.Size(412, 23);
            this.textBoxDescripcion.TabIndex = 1;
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
            this.btnCrearBackup.Location = new System.Drawing.Point(307, 91);
            this.btnCrearBackup.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCrearBackup.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCrearBackup.Name = "btnCrearBackup";
            this.btnCrearBackup.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCrearBackup.Size = new System.Drawing.Size(119, 44);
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
            this.btnRestaurar.Location = new System.Drawing.Point(29, 33);
            this.btnRestaurar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRestaurar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRestaurar.Name = "btnRestaurar";
            this.btnRestaurar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRestaurar.Size = new System.Drawing.Size(96, 44);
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
            this.btnEliminar.Location = new System.Drawing.Point(133, 33);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEliminar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEliminar.Size = new System.Drawing.Size(96, 44);
            this.btnEliminar.TabIndex = 1;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEliminar.UseAccentColor = false;
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.AutoSize = false;
            this.btnFiltrar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnFiltrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnFiltrar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnFiltrar.Depth = 0;
            this.btnFiltrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnFiltrar.HighEmphasis = true;
            this.btnFiltrar.Icon = null;
            this.btnFiltrar.Location = new System.Drawing.Point(275, 61);
            this.btnFiltrar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnFiltrar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnFiltrar.Size = new System.Drawing.Size(167, 42);
            this.btnFiltrar.TabIndex = 4;
            this.btnFiltrar.Text = "Filtrar rango";
            this.btnFiltrar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnFiltrar.UseAccentColor = false;
            this.btnFiltrar.UseVisualStyleBackColor = false;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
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
            this.btnRestaurarDatosPrueba.Location = new System.Drawing.Point(29, 91);
            this.btnRestaurarDatosPrueba.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRestaurarDatosPrueba.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnRestaurarDatosPrueba.Name = "btnRestaurarDatosPrueba";
            this.btnRestaurarDatosPrueba.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnRestaurarDatosPrueba.Size = new System.Drawing.Size(200, 44);
            this.btnRestaurarDatosPrueba.TabIndex = 6;
            this.btnRestaurarDatosPrueba.Text = "Cargar datos de prueba";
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
            this.labelDescripcion.Location = new System.Drawing.Point(11, 36);
            this.labelDescripcion.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelDescripcion.Name = "labelDescripcion";
            this.labelDescripcion.Size = new System.Drawing.Size(164, 19);
            this.labelDescripcion.TabIndex = 0;
            this.labelDescripcion.Text = "Descripcion (opcional):";
            // 
            // labelFiltroDesde
            // 
            this.labelFiltroDesde.AutoSize = true;
            this.labelFiltroDesde.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelFiltroDesde.Depth = 0;
            this.labelFiltroDesde.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelFiltroDesde.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelFiltroDesde.Location = new System.Drawing.Point(265, 33);
            this.labelFiltroDesde.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelFiltroDesde.Name = "labelFiltroDesde";
            this.labelFiltroDesde.Size = new System.Drawing.Size(49, 19);
            this.labelFiltroDesde.TabIndex = 5;
            this.labelFiltroDesde.Text = "Desde:";
            // 
            // labelFiltroHasta
            // 
            this.labelFiltroHasta.AutoSize = true;
            this.labelFiltroHasta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.labelFiltroHasta.Depth = 0;
            this.labelFiltroHasta.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.labelFiltroHasta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.labelFiltroHasta.Location = new System.Drawing.Point(450, 33);
            this.labelFiltroHasta.MouseState = MaterialSkin.MouseState.HOVER;
            this.labelFiltroHasta.Name = "labelFiltroHasta";
            this.labelFiltroHasta.Size = new System.Drawing.Size(47, 19);
            this.labelFiltroHasta.TabIndex = 6;
            this.labelFiltroHasta.Text = "Hasta:";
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
            this.labelTamanioTotal.Text = "Tamano total: 0 KB";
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
            this.labelUltimoBackup.Text = "Ultimo backup: No disponible";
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
            this.labelInfoSeleccionado.Text = "Seleccione un backup para ver mas detalles";
            // 
            // dtpFiltroDesde
            // 
            this.dtpFiltroDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltroDesde.Location = new System.Drawing.Point(320, 29);
            this.dtpFiltroDesde.Name = "dtpFiltroDesde";
            this.dtpFiltroDesde.Size = new System.Drawing.Size(122, 23);
            this.dtpFiltroDesde.TabIndex = 7;
            // 
            // dtpFiltroHasta
            // 
            this.dtpFiltroHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltroHasta.Location = new System.Drawing.Point(502, 29);
            this.dtpFiltroHasta.Name = "dtpFiltroHasta";
            this.dtpFiltroHasta.Size = new System.Drawing.Size(122, 23);
            this.dtpFiltroHasta.TabIndex = 8;
            // 
            // groupBoxNuevoBackup
            // 
            this.groupBoxNuevoBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.groupBoxNuevoBackup.Controls.Add(this.labelDescripcion);
            this.groupBoxNuevoBackup.Controls.Add(this.textBoxDescripcion);
            this.groupBoxNuevoBackup.Controls.Add(this.btnCrearBackup);
            this.groupBoxNuevoBackup.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBoxNuevoBackup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBoxNuevoBackup.Location = new System.Drawing.Point(18, 60);
            this.groupBoxNuevoBackup.Name = "groupBoxNuevoBackup";
            this.groupBoxNuevoBackup.Size = new System.Drawing.Size(451, 155);
            this.groupBoxNuevoBackup.TabIndex = 1;
            this.groupBoxNuevoBackup.TabStop = false;
            this.groupBoxNuevoBackup.Text = "Crear Backup";
            // 
            // groupBoxOpciones
            // 
            this.groupBoxOpciones.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxOpciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.groupBoxOpciones.Controls.Add(this.btnLimpiarFiltro);
            this.groupBoxOpciones.Controls.Add(this.dtpFiltroHasta);
            this.groupBoxOpciones.Controls.Add(this.dtpFiltroDesde);
            this.groupBoxOpciones.Controls.Add(this.btnRestaurarDatosPrueba);
            this.groupBoxOpciones.Controls.Add(this.labelFiltroHasta);
            this.groupBoxOpciones.Controls.Add(this.labelFiltroDesde);
            this.groupBoxOpciones.Controls.Add(this.btnRestaurar);
            this.groupBoxOpciones.Controls.Add(this.btnEliminar);
            this.groupBoxOpciones.Controls.Add(this.btnFiltrar);
            this.groupBoxOpciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBoxOpciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBoxOpciones.Location = new System.Drawing.Point(475, 60);
            this.groupBoxOpciones.Name = "groupBoxOpciones";
            this.groupBoxOpciones.Size = new System.Drawing.Size(658, 155);
            this.groupBoxOpciones.TabIndex = 2;
            this.groupBoxOpciones.TabStop = false;
            this.groupBoxOpciones.Text = "Opciones";
            // 
            // btnLimpiarFiltro
            // 
            this.btnLimpiarFiltro.AutoSize = false;
            this.btnLimpiarFiltro.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLimpiarFiltro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnLimpiarFiltro.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnLimpiarFiltro.Depth = 0;
            this.btnLimpiarFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLimpiarFiltro.HighEmphasis = true;
            this.btnLimpiarFiltro.Icon = null;
            this.btnLimpiarFiltro.Location = new System.Drawing.Point(457, 61);
            this.btnLimpiarFiltro.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLimpiarFiltro.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnLimpiarFiltro.Name = "btnLimpiarFiltro";
            this.btnLimpiarFiltro.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnLimpiarFiltro.Size = new System.Drawing.Size(167, 42);
            this.btnLimpiarFiltro.TabIndex = 9;
            this.btnLimpiarFiltro.Text = "Quitar filtro";
            this.btnLimpiarFiltro.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnLimpiarFiltro.UseAccentColor = false;
            this.btnLimpiarFiltro.UseVisualStyleBackColor = false;
            this.btnLimpiarFiltro.Click += new System.EventHandler(this.BtnLimpiarFiltro_Click);
            // 
            // groupBoxInformacion
            // 
            this.groupBoxInformacion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxInformacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.groupBoxInformacion.Controls.Add(this.labelTotalBackups);
            this.groupBoxInformacion.Controls.Add(this.labelTamanioTotal);
            this.groupBoxInformacion.Controls.Add(this.labelUltimoBackup);
            this.groupBoxInformacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.groupBoxInformacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.groupBoxInformacion.Location = new System.Drawing.Point(18, 221);
            this.groupBoxInformacion.Name = "groupBoxInformacion";
            this.groupBoxInformacion.Size = new System.Drawing.Size(1115, 53);
            this.groupBoxInformacion.TabIndex = 3;
            this.groupBoxInformacion.TabStop = false;
            this.groupBoxInformacion.Text = "Informacion";
            // 
            // UserControlBackup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.labelInfoSeleccionado);
            this.Controls.Add(this.groupBoxInformacion);
            this.Controls.Add(this.groupBoxOpciones);
            this.Controls.Add(this.groupBoxNuevoBackup);
            this.Controls.Add(this.dgvBackups);
            this.Name = "UserControlBackup";
            this.Padding = new System.Windows.Forms.Padding(3, 51, 3, 2);
            this.Size = new System.Drawing.Size(1175, 802);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).EndInit();
            this.groupBoxNuevoBackup.ResumeLayout(false);
            this.groupBoxNuevoBackup.PerformLayout();
            this.groupBoxOpciones.ResumeLayout(false);
            this.groupBoxOpciones.PerformLayout();
            this.groupBoxInformacion.ResumeLayout(false);
            this.groupBoxInformacion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvBackups;
        private System.Windows.Forms.TextBox textBoxDescripcion;
        private MaterialSkin.Controls.MaterialButton btnCrearBackup;
        private MaterialSkin.Controls.MaterialButton btnRestaurar;
        private MaterialSkin.Controls.MaterialButton btnEliminar;
        private MaterialSkin.Controls.MaterialButton btnFiltrar;
        private MaterialSkin.Controls.MaterialButton btnRestaurarDatosPrueba;
        private MaterialSkin.Controls.MaterialLabel labelDescripcion;
        private MaterialSkin.Controls.MaterialLabel labelFiltroDesde;
        private MaterialSkin.Controls.MaterialLabel labelFiltroHasta;
        private MaterialSkin.Controls.MaterialLabel labelTotalBackups;
        private MaterialSkin.Controls.MaterialLabel labelTamanioTotal;
        private MaterialSkin.Controls.MaterialLabel labelUltimoBackup;
        private MaterialSkin.Controls.MaterialLabel labelInfoSeleccionado;
        private System.Windows.Forms.DateTimePicker dtpFiltroDesde;
        private System.Windows.Forms.DateTimePicker dtpFiltroHasta;
        private System.Windows.Forms.GroupBox groupBoxNuevoBackup;
        private System.Windows.Forms.GroupBox groupBoxOpciones;
        private System.Windows.Forms.GroupBox groupBoxInformacion;
        private MaterialSkin.Controls.MaterialButton btnLimpiarFiltro;
    }
}
