namespace UI
{
    partial class UserControlStock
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
            this.gridStock = new System.Windows.Forms.DataGridView();
            this.lblInsumoInfo = new MaterialSkin.Controls.MaterialLabel();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnIngresar = new MaterialSkin.Controls.MaterialButton();
            this.btnDescontar = new MaterialSkin.Controls.MaterialButton();
            this.btnChequearStock = new MaterialSkin.Controls.MaterialButton();
            this.lblCantidad = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)(this.gridStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            this.SuspendLayout();
            //
            // gridStock
            //
            this.gridStock.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStock.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridStock.Location = new System.Drawing.Point(20, 154);
            this.gridStock.Name = "gridStock";
            this.gridStock.ReadOnly = true;
            this.gridStock.RowHeadersWidth = 51;
            this.gridStock.Size = new System.Drawing.Size(1340, 600);
            this.gridStock.TabIndex = 0;
            this.gridStock.SelectionChanged += new System.EventHandler(this.GridStock_SelectionChanged);
            //
            // lblInsumoInfo
            //
            this.lblInsumoInfo.AutoSize = true;
            this.lblInsumoInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblInsumoInfo.Depth = 0;
            this.lblInsumoInfo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblInsumoInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblInsumoInfo.Location = new System.Drawing.Point(20, 74);
            this.lblInsumoInfo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblInsumoInfo.Name = "lblInsumoInfo";
            this.lblInsumoInfo.Size = new System.Drawing.Size(156, 19);
            this.lblInsumoInfo.TabIndex = 1;
            this.lblInsumoInfo.Text = "Seleccione un insumo";
            //
            // numCantidad
            //
            this.numCantidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.numCantidad.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.numCantidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.numCantidad.Location = new System.Drawing.Point(110, 106);
            this.numCantidad.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(100, 24);
            this.numCantidad.TabIndex = 2;
            this.numCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // btnIngresar
            //
            this.btnIngresar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnIngresar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnIngresar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnIngresar.Depth = 0;
            this.btnIngresar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIngresar.HighEmphasis = true;
            this.btnIngresar.Icon = null;
            this.btnIngresar.Location = new System.Drawing.Point(220, 104);
            this.btnIngresar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnIngresar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnIngresar.Size = new System.Drawing.Size(91, 36);
            this.btnIngresar.TabIndex = 3;
            this.btnIngresar.Text = "Ingresar";
            this.btnIngresar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnIngresar.UseAccentColor = false;
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.Click += new System.EventHandler(this.BtnIngresar_Click);
            //
            // btnDescontar
            //
            this.btnDescontar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDescontar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnDescontar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDescontar.Depth = 0;
            this.btnDescontar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDescontar.HighEmphasis = true;
            this.btnDescontar.Icon = null;
            this.btnDescontar.Location = new System.Drawing.Point(330, 104);
            this.btnDescontar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDescontar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDescontar.Name = "btnDescontar";
            this.btnDescontar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDescontar.Size = new System.Drawing.Size(106, 36);
            this.btnDescontar.TabIndex = 4;
            this.btnDescontar.Text = "Descontar";
            this.btnDescontar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnDescontar.UseAccentColor = false;
            this.btnDescontar.UseVisualStyleBackColor = false;
            this.btnDescontar.Click += new System.EventHandler(this.BtnDescontar_Click);
            //
            // btnChequearStock
            //
            this.btnChequearStock.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnChequearStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnChequearStock.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnChequearStock.Depth = 0;
            this.btnChequearStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnChequearStock.HighEmphasis = true;
            this.btnChequearStock.Icon = null;
            this.btnChequearStock.Location = new System.Drawing.Point(456, 104);
            this.btnChequearStock.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnChequearStock.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnChequearStock.Name = "btnChequearStock";
            this.btnChequearStock.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnChequearStock.Size = new System.Drawing.Size(142, 36);
            this.btnChequearStock.TabIndex = 6;
            this.btnChequearStock.Text = "Chequear Stock";
            this.btnChequearStock.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnChequearStock.UseAccentColor = false;
            this.btnChequearStock.UseVisualStyleBackColor = false;
            this.btnChequearStock.Click += new System.EventHandler(this.BtnChequearStock_Click);
            //
            // lblCantidad
            //
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblCantidad.Depth = 0;
            this.lblCantidad.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCantidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblCantidad.Location = new System.Drawing.Point(20, 109);
            this.lblCantidad.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(69, 19);
            this.lblCantidad.TabIndex = 7;
            this.lblCantidad.Text = "Cantidad:";
            //
            // FormStock
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(1400, 802);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.btnChequearStock);
            this.Controls.Add(this.btnDescontar);
            this.Controls.Add(this.btnIngresar);
            this.Controls.Add(this.numCantidad);
            this.Controls.Add(this.lblInsumoInfo);
            this.Controls.Add(this.gridStock);
            this.Name = "UserControlStock";
                        this.Text = "Gestión de Stock";
            ((System.ComponentModel.ISupportInitialize)(this.gridStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridStock;
        private MaterialSkin.Controls.MaterialLabel lblInsumoInfo;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private MaterialSkin.Controls.MaterialButton btnIngresar;
        private MaterialSkin.Controls.MaterialButton btnDescontar;
        private MaterialSkin.Controls.MaterialButton btnChequearStock;
        private MaterialSkin.Controls.MaterialLabel lblCantidad;
    }
}
