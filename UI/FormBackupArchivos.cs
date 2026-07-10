using CTRL_UI;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public partial class FormBackupArchivos : MaterialForm
    {
        private readonly CtrlBackup _ctrlBackup = new CtrlBackup();
        private readonly List<BackupArchivoDTO> _archivos;
        private readonly BackupVistaDTO _backupInfo;

        public FormBackupArchivos(List<BackupArchivoDTO> archivos, BackupVistaDTO backupInfo)
        {
            InitializeComponent();
            RestFlowUserControl.ConfigurarFormulario(this);
            _archivos = archivos ?? new List<BackupArchivoDTO>();
            _backupInfo = backupInfo ?? new BackupVistaDTO();
            ConfigurarDataGridView();
            CargarArchivos();
            AjustarLayout();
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

                labelTotalArchivos.Text = $"Total de archivos: {_archivos.Count}";
                labelBackupNombre.Text = $"Backup: {_backupInfo.Nombre}";
                labelFechaBackup.Text = $"Fecha: {_backupInfo.FechaCreacion:dd/MM/yyyy HH:mm:ss}";

                long tamanioTotal = 0;
                foreach (var archivo in _archivos)
                    tamanioTotal += archivo.Tamanio;

                labelTamanioTotal.Text = $"Tamaño total: {_ctrlBackup.FormatearTamanio(tamanioTotal)}";
                AjustarLayout();
            }
            catch (Exception ex)
            {
                RestFlowUserControl.MsgError("Error", $"Error al cargar archivos: {ex.Message}");
            }
        }

        private void AjustarLayout()
        {
            const int margen = 14;
            const int separacion = 12;

            if (!IsHandleCreated && !Visible)
                return;

            groupBoxInfo.SetBounds(
                margen,
                groupBoxInfo.Top,
                Math.Max(300, ClientSize.Width - (margen * 2)),
                groupBoxInfo.Height);

            var anchoLabels = Math.Max(180, groupBoxInfo.ClientSize.Width - 28);
            var topLabel = 24;

            foreach (var label in new[] { labelBackupNombre, labelFechaBackup, labelTotalArchivos, labelTamanioTotal })
            {
                label.MaximumSize = new Size(anchoLabels, 0);
                label.Location = new Point(14, topLabel);
                topLabel += 25;
            }

            var topGrid = groupBoxInfo.Bottom + separacion;
            dgvArchivos.SetBounds(
                margen,
                topGrid,
                Math.Max(300, ClientSize.Width - (margen * 2)),
                Math.Max(180, ClientSize.Height - topGrid - btnCerrar.Height - (separacion * 3)));

            btnCerrar.Location = new Point(
                Math.Max(margen, ClientSize.Width - btnCerrar.Width - 24),
                Math.Max(topGrid + 40, ClientSize.Height - btnCerrar.Height - 16));
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RestFlowUserControl.AplicarEstilosFormulario(this);
            AjustarLayout();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AjustarLayout();
        }
    }
}
