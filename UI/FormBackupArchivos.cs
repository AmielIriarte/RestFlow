using CTRL_UI;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace UI
{
    public partial class FormBackupArchivos : MaterialForm
    {
        private readonly CtrlBackup _ctrlBackup = new CtrlBackup();
        private List<BackupArchivoDTO> _archivos;
        private BackupVistaDTO _backupInfo;

        public FormBackupArchivos(List<BackupArchivoDTO> archivos, BackupVistaDTO backupInfo)
        {
            InitializeComponent();
            RestFlowUserControl.ConfigurarFormulario(this);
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
                    Name = "TamanioFormateado",
                    HeaderText = "Tamaño",
                    DataPropertyName = "TamanioFormateado",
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
                RestFlowUserControl.MsgError("Error", $"Error al configurar DataGridView: {ex.Message}");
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

                labelTamanioTotal.Text = $"Tamaño total: {_ctrlBackup.FormatearTamanio(tamanioTotal)}";
            }
            catch (Exception ex)
            {
                RestFlowUserControl.MsgError("Error", $"Error al cargar archivos: {ex.Message}");
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RestFlowUserControl.AplicarEstilosFormulario(this);
        }
    }
}

