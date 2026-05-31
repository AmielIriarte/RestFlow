namespace UI
{
    partial class FormCocina
    {
        private System.ComponentModel.IContainer components;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.gridPedidos = new System.Windows.Forms.DataGridView();
            this.lblPedido = new System.Windows.Forms.Label();
            this.gridDetalle = new System.Windows.Forms.DataGridView();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnPreparacion = new System.Windows.Forms.Button();
            this.btnListo = new System.Windows.Forms.Button();
            this.btnCompletar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
            this.SuspendLayout();

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 18);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(212, 29);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestion de Cocina";

            this.gridPedidos.AllowUserToAddRows = false;
            this.gridPedidos.AllowUserToDeleteRows = false;
            this.gridPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPedidos.Location = new System.Drawing.Point(20, 65);
            this.gridPedidos.MultiSelect = false;
            this.gridPedidos.Name = "gridPedidos";
            this.gridPedidos.ReadOnly = true;
            this.gridPedidos.RowHeadersWidth = 51;
            this.gridPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPedidos.Size = new System.Drawing.Size(720, 250);
            this.gridPedidos.TabIndex = 1;
            this.gridPedidos.SelectionChanged += new System.EventHandler(this.GridPedidos_SelectionChanged);

            this.lblPedido.AutoSize = true;
            this.lblPedido.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblPedido.Location = new System.Drawing.Point(20, 335);
            this.lblPedido.Name = "lblPedido";
            this.lblPedido.Size = new System.Drawing.Size(251, 20);
            this.lblPedido.TabIndex = 2;
            this.lblPedido.Text = "Pedido seleccionado: ninguno";

            this.gridDetalle.AllowUserToAddRows = false;
            this.gridDetalle.AllowUserToDeleteRows = false;
            this.gridDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDetalle.Location = new System.Drawing.Point(20, 370);
            this.gridDetalle.MultiSelect = false;
            this.gridDetalle.Name = "gridDetalle";
            this.gridDetalle.ReadOnly = true;
            this.gridDetalle.RowHeadersWidth = 51;
            this.gridDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetalle.Size = new System.Drawing.Size(720, 180);
            this.gridDetalle.TabIndex = 3;

            this.btnActualizar.Location = new System.Drawing.Point(765, 65);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(130, 35);
            this.btnActualizar.TabIndex = 4;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.BtnActualizar_Click);

            this.btnPreparacion.Location = new System.Drawing.Point(765, 120);
            this.btnPreparacion.Name = "btnPreparacion";
            this.btnPreparacion.Size = new System.Drawing.Size(130, 35);
            this.btnPreparacion.TabIndex = 5;
            this.btnPreparacion.Text = "Preparar";
            this.btnPreparacion.UseVisualStyleBackColor = true;
            this.btnPreparacion.Click += new System.EventHandler(this.BtnPreparacion_Click);

            this.btnListo.Location = new System.Drawing.Point(765, 175);
            this.btnListo.Name = "btnListo";
            this.btnListo.Size = new System.Drawing.Size(130, 35);
            this.btnListo.TabIndex = 6;
            this.btnListo.Text = "Marcar listo";
            this.btnListo.UseVisualStyleBackColor = true;
            this.btnListo.Click += new System.EventHandler(this.BtnListo_Click);

            this.btnCompletar.Location = new System.Drawing.Point(765, 230);
            this.btnCompletar.Name = "btnCompletar";
            this.btnCompletar.Size = new System.Drawing.Size(130, 35);
            this.btnCompletar.TabIndex = 7;
            this.btnCompletar.Text = "Completar";
            this.btnCompletar.UseVisualStyleBackColor = true;
            this.btnCompletar.Click += new System.EventHandler(this.BtnCompletar_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(925, 580);
            this.Controls.Add(this.btnCompletar);
            this.Controls.Add(this.btnListo);
            this.Controls.Add(this.btnPreparacion);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.gridDetalle);
            this.Controls.Add(this.lblPedido);
            this.Controls.Add(this.gridPedidos);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormCocina";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gestion de Cocina";
            ((System.ComponentModel.ISupportInitialize)(this.gridPedidos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.DataGridView gridPedidos;
        private System.Windows.Forms.Label lblPedido;
        private System.Windows.Forms.DataGridView gridDetalle;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnPreparacion;
        private System.Windows.Forms.Button btnListo;
        private System.Windows.Forms.Button btnCompletar;
    }
}
