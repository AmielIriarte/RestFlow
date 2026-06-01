namespace UI
{
    partial class FormStock
    {
        private System.ComponentModel.IContainer components;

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
            this.gridStock = new System.Windows.Forms.DataGridView();
            this.lblInsumoInfo = new System.Windows.Forms.Label();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.btnDescontar = new System.Windows.Forms.Button();
            this.lblCantidad = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.gridStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            this.SuspendLayout();

            // gridStock
            this.gridStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStock.Location = new System.Drawing.Point(20, 100);
            this.gridStock.Name = "gridStock";
            this.gridStock.ReadOnly = true;
            this.gridStock.Size = new System.Drawing.Size(840, 400);
            this.gridStock.TabIndex = 0;
            this.gridStock.SelectionChanged += new System.EventHandler(this.GridStock_SelectionChanged);

            // lblInsumoInfo
            this.lblInsumoInfo.AutoSize = true;
            this.lblInsumoInfo.Location = new System.Drawing.Point(20, 20);
            this.lblInsumoInfo.Name = "lblInsumoInfo";
            this.lblInsumoInfo.Size = new System.Drawing.Size(168, 16);
            this.lblInsumoInfo.TabIndex = 1;
            this.lblInsumoInfo.Text = "Seleccione un insumo";

            // numCantidad
            this.numCantidad.Location = new System.Drawing.Point(110, 52);
            this.numCantidad.Minimum = 1;
            this.numCantidad.Maximum = 10000;
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(100, 22);
            this.numCantidad.TabIndex = 2;
            this.numCantidad.Value = 1;

            // btnIngresar
            this.btnIngresar.Location = new System.Drawing.Point(220, 50);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(100, 33);
            this.btnIngresar.TabIndex = 3;
            this.btnIngresar.Text = "Ingresar";
            this.btnIngresar.UseVisualStyleBackColor = true;
            this.btnIngresar.Click += new System.EventHandler(this.BtnIngresar_Click);

            // btnDescontar
            this.btnDescontar.Location = new System.Drawing.Point(330, 50);
            this.btnDescontar.Name = "btnDescontar";
            this.btnDescontar.Size = new System.Drawing.Size(100, 33);
            this.btnDescontar.TabIndex = 4;
            this.btnDescontar.Text = "Descontar";
            this.btnDescontar.UseVisualStyleBackColor = true;
            this.btnDescontar.Click += new System.EventHandler(this.BtnDescontar_Click);

            // lblCantidad
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(20, 55);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(87, 16);
            this.lblCantidad.TabIndex = 5;
            this.lblCantidad.Text = "Cantidad:";

            // FormStock
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.btnDescontar);
            this.Controls.Add(this.btnIngresar);
            this.Controls.Add(this.numCantidad);
            this.Controls.Add(this.lblInsumoInfo);
            this.Controls.Add(this.gridStock);
            this.Name = "FormStock";
            this.Text = "Gestión de Stock";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            ((System.ComponentModel.ISupportInitialize)(this.gridStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView gridStock;
        private System.Windows.Forms.Label lblInsumoInfo;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.Button btnDescontar;
        private System.Windows.Forms.Label lblCantidad;
    }
}

