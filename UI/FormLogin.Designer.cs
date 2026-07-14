using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new MaterialSkin.Controls.MaterialLabel();
            this.label2 = new MaterialSkin.Controls.MaterialLabel();
            this.textBoxUsuario = new MaterialSkin.Controls.MaterialTextBox2();
            this.textBoxClave = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnIngresar = new MaterialSkin.Controls.MaterialButton();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label1.Depth = 0;
            this.label1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(209, 102);
            this.label1.MouseState = MaterialSkin.MouseState.HOVER;
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Usuario";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label2.Depth = 0;
            this.label2.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(209, 158);
            this.label2.MouseState = MaterialSkin.MouseState.HOVER;
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Contraseña";
            // 
            // textBoxUsuario
            // 
            this.textBoxUsuario.AnimateReadOnly = false;
            this.textBoxUsuario.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.textBoxUsuario.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.textBoxUsuario.Depth = 0;
            this.textBoxUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxUsuario.HideSelection = true;
            this.textBoxUsuario.Hint = "";
            this.textBoxUsuario.LeadingIcon = null;
            this.textBoxUsuario.Location = new System.Drawing.Point(209, 123);
            this.textBoxUsuario.MaxLength = 32767;
            this.textBoxUsuario.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxUsuario.Name = "textBoxUsuario";
            this.textBoxUsuario.PasswordChar = '\0';
            this.textBoxUsuario.PrefixSuffixText = null;
            this.textBoxUsuario.ReadOnly = false;
            this.textBoxUsuario.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBoxUsuario.SelectedText = "";
            this.textBoxUsuario.SelectionLength = 0;
            this.textBoxUsuario.SelectionStart = 0;
            this.textBoxUsuario.ShortcutsEnabled = true;
            this.textBoxUsuario.Size = new System.Drawing.Size(220, 48);
            this.textBoxUsuario.TabIndex = 2;
            this.textBoxUsuario.TabStop = true;
            this.textBoxUsuario.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.textBoxUsuario.TrailingIcon = null;
            this.textBoxUsuario.UseSystemPasswordChar = false;
            // 
            // textBoxClave
            // 
            this.textBoxClave.AnimateReadOnly = false;
            this.textBoxClave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.textBoxClave.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.textBoxClave.Depth = 0;
            this.textBoxClave.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.textBoxClave.HideSelection = true;
            this.textBoxClave.Hint = "";
            this.textBoxClave.LeadingIcon = null;
            this.textBoxClave.Location = new System.Drawing.Point(209, 179);
            this.textBoxClave.MaxLength = 32767;
            this.textBoxClave.MouseState = MaterialSkin.MouseState.OUT;
            this.textBoxClave.Name = "textBoxClave";
            this.textBoxClave.PasswordChar = '\0';
            this.textBoxClave.PrefixSuffixText = null;
            this.textBoxClave.ReadOnly = false;
            this.textBoxClave.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.textBoxClave.SelectedText = "";
            this.textBoxClave.SelectionLength = 0;
            this.textBoxClave.SelectionStart = 0;
            this.textBoxClave.ShortcutsEnabled = true;
            this.textBoxClave.Size = new System.Drawing.Size(220, 48);
            this.textBoxClave.TabIndex = 3;
            this.textBoxClave.TabStop = true;
            this.textBoxClave.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.textBoxClave.TrailingIcon = null;
            this.textBoxClave.UseSystemPasswordChar = true;
            // 
            // btnIngresar
            // 
            this.btnIngresar.AutoSize = false;
            this.btnIngresar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnIngresar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnIngresar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnIngresar.Depth = 0;
            this.btnIngresar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIngresar.HighEmphasis = true;
            this.btnIngresar.Icon = null;
            this.btnIngresar.Location = new System.Drawing.Point(153, 246);
            this.btnIngresar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnIngresar.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnIngresar.Size = new System.Drawing.Size(334, 34);
            this.btnIngresar.TabIndex = 4;
            this.btnIngresar.Text = "Ingresar";
            this.btnIngresar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnIngresar.UseAccentColor = false;
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(646, 336);
            this.Controls.Add(this.btnIngresar);
            this.Controls.Add(this.textBoxClave);
            this.Controls.Add(this.textBoxUsuario);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormLogin";
            this.Padding = new System.Windows.Forms.Padding(3, 51, 3, 2);
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialLabel label1;
        private MaterialSkin.Controls.MaterialLabel label2;
        private MaterialSkin.Controls.MaterialTextBox2 textBoxUsuario;
        private MaterialSkin.Controls.MaterialTextBox2 textBoxClave;
        private MaterialSkin.Controls.MaterialButton btnIngresar;
    }
}
