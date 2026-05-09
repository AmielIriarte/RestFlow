using Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace UI
{
    public partial class FormBackupArchivos : Form
    {
        private List<BackupFileInfo> _archivos;
        private BackupInfo _backupInfo;

        public FormBackupArchivos(List<BackupFileInfo> archivos, BackupInfo backupInfo)
        {
            InitializeComponent();
            _archivos = archivos;
            _backupInfo = backupInfo;
            ConfigurarDataGridView();
            CargarArchivos();
        }

        private void ConfigurarDataGridView()
        {
            try
            {
                dgvArchivos.AutoGenerateColumns = false;
                dgvArchivos.AllowUserToAddRows = false;
                dgvArchivos.AllowUserToDeleteRows = false;
                dgvArchivos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvArchivos.ReadOnly = true;

                dgvArchivos.Columns.Clear();

                dgvArchivos.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Nombre",
                    HeaderText = "Nombre del Archivo",
                    DataPropertyName = "Nombre",
                    Width = 250,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                });

                dgvArchivos.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "TamanoFormateado",
                    HeaderText = "Tamaño",
                    DataPropertyName = "TamanoFormateado",
                    Width = 100,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                });

                dgvArchivos.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "FechaModificacion",
                    HeaderText = "Fecha de Modificación",
                    DataPropertyName = "FechaModificacion",
                    Width = 160,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm:ss" }
                });
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al configurar DataGridView: {ex.Message}");
            }
        }

        private void CargarArchivos()
        {
            try
            {
                dgvArchivos.DataSource = _archivos;

                // Actualizar información
                labelTotalArchivos.Text = $"Total de archivos: {_archivos.Count}";
                labelBackupNombre.Text = $"Backup: {_backupInfo.Nombre}";
                labelFechaBackup.Text = $"Fecha: {_backupInfo.FechaCreacion:dd/MM/yyyy HH:mm:ss}";

                long tamanioTotal = 0;
                foreach (var archivo in _archivos)
                {
                    tamanioTotal += archivo.Tamanio;
                }

                labelTamanioTotal.Text = $"Tamaño total: {FormatearTamano(tamanioTotal)}";
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al cargar archivos: {ex.Message}");
            }
        }

        private string FormatearTamano(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
