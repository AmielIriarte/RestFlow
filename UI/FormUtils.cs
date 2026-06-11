using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public class FormUtils : MaterialForm
    {
        private readonly MaterialSkinManager skinManager;

        public FormUtils() : base()
        {
            // Inicializamos el gestor de temas de MaterialSkin
            skinManager = MaterialSkinManager.Instance;
            skinManager.AddFormToManage(this);

            // Configuramos el esquema de colores global de la aplicación
            skinManager.Theme = MaterialSkinManager.Themes.LIGHT; // O Themes.DARK
            skinManager.ColorScheme = new ColorScheme(
                Primary.Cyan800,
                Primary.Cyan900,
                Primary.Cyan500,
                Accent.LightBlue200,
                TextShade.WHITE
            );
        }

        /// <summary>
        /// Al cargar el formulario, configuro todas las grillas para que tengan las mismas características
        /// </summary>
        /// <param name="e"></param>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ConfigurarTodasLasGrillas(this.Controls);
        }

        private void ConfigurarTodasLasGrillas(Control.ControlCollection controles)
        {
            // Configuro todas las grillas para tener los mismos parámetros
            foreach (Control c in controles)
            {
                // Si el control es un DataGridView, lo configuro
                if (c is DataGridView dgv)
                {
                    // Configuración
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgv.MultiSelect = false;
                    //dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv.RowHeadersVisible = false;
                    dgv.AllowUserToResizeRows = false;
                    dgv.AllowUserToResizeColumns = false;

                    // Paleta Material para la Grilla
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.BackgroundColor = Color.White;
                    dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(63, 81, 181);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Roboto", 10, FontStyle.Bold);
                    dgv.ColumnHeadersHeight = 40;
                    dgv.DefaultCellStyle.Font = new Font("Roboto", 9, FontStyle.Regular);
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 230, 245);
                    dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 33, 33);
                    dgv.GridColor = Color.FromArgb(230, 230, 230);
                    dgv.RowTemplate.Height = 35;
                }
                // Si el control tiene subcontroles (por ej: un groupbox), llamamos a la función otra vez
                if (c.HasChildren)
                {
                    ConfigurarTodasLasGrillas(c.Controls);
                }
            }
        }

        public void MsgError(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void MsgInfo(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void MsgWarning(string titulo, string msj)
        {
            MessageBox.Show(msj, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
