using CTRL_UI;
using Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace UI
{
    public partial class FormBackup : Form
    {
        private readonly CtrlBackup _ctrlBackup = new CtrlBackup();
        private List<BackupInfo> _listaBackups = new List<BackupInfo>();

        public FormBackup()
        {
            InitializeComponent();
            ConfigurarDataGridView();
            CargarBackups();
            AsociarEventos();
        }

        // ==================== CARGA INICIAL ====================
        private void ConfigurarDataGridView()
        {
            try
            {
                dgvBackups.AutoGenerateColumns = false;
                dgvBackups.AllowUserToAddRows = false;
                dgvBackups.AllowUserToDeleteRows = false;
                dgvBackups.AllowUserToResizeRows = false;
                dgvBackups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvBackups.MultiSelect = false;
                dgvBackups.ReadOnly = true;

                // Limpiar columnas existentes
                dgvBackups.Columns.Clear();

                // Agregar columnas
                dgvBackups.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Nombre",
                    HeaderText = "Nombre del Backup",
                    DataPropertyName = "Nombre",
                    Width = 180,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                });

                dgvBackups.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "FechaCreacion",
                    HeaderText = "Fecha de Creación",
                    DataPropertyName = "FechaCreacion",
                    Width = 160,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm:ss" }
                });

                dgvBackups.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Descripcion",
                    HeaderText = "Descripción",
                    DataPropertyName = "Descripcion",
                    Width = 200,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                });

                dgvBackups.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "CantidadArchivos",
                    HeaderText = "Archivos",
                    DataPropertyName = "CantidadArchivos",
                    Width = 80,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                });

                dgvBackups.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "TamanoTotalFormatado",
                    HeaderText = "Tamaño",
                    DataPropertyName = "TamanoTotalFormatado",
                    Width = 100,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                });

                dgvBackups.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al configurar DataGridView: {ex.Message}");
            }
        }

        private void CargarBackups()
        {
            try
            {
                _listaBackups = _ctrlBackup.ObtenerListaBackups();
                dgvBackups.DataSource = _listaBackups;

                // Actualizar información
                ActualizarInformacion();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al cargar backups: {ex.Message}");
            }
        }

        private void ActualizarInformacion()
        {
            try
            {
                if (_listaBackups.Count == 0)
                {
                    labelTotalBackups.Text = "Total: 0 backups";
                    labelTamanoTotal.Text = "Tamaño total: 0 KB";
                    labelUltimoBackup.Text = "Último backup: No disponible";
                }
                else
                {
                    labelTotalBackups.Text = $"Total: {_listaBackups.Count} backup(s)";

                    long tamanoTotal = 0;
                    foreach (var backup in _listaBackups)
                    {
                        tamanoTotal += backup.TamanoTotal;
                    }

                    labelTamanoTotal.Text = $"Tamaño total: {_ctrlBackup.FormatearTamano(tamanoTotal)}";

                    var backupMasReciente = _listaBackups[0];
                    labelUltimoBackup.Text = $"Último backup: {backupMasReciente.FechaCreacion:dd/MM/yyyy HH:mm:ss}";
                }
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al actualizar información: {ex.Message}");
            }
        }

        private void AsociarEventos()
        {
            btnCrearBackup.Click += BtnCrearBackup_Click;
            btnRestaurar.Click += BtnRestaurar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnRecargar.Click += BtnRecargar_Click;
            btnVerArchivos.Click += BtnVerArchivos_Click;
            btnLimpiarAntiguos.Click += BtnLimpiarAntiguos_Click;
            dgvBackups.SelectionChanged += DgvBackups_SelectionChanged;
        }

        // ==================== CREAR BACKUP ====================
        private void BtnCrearBackup_Click(object sender, EventArgs e)
        {
            try
            {
                string descripcion = textBoxDescripcion.Text.Trim();

                if (string.IsNullOrWhiteSpace(descripcion))
                {
                    descripcion = $"Backup automático - {DateTime.Now:dd/MM/yyyy}";
                }

                var backupCreado = _ctrlBackup.CrearBackupNuevo(descripcion);

                Utils.MsgInfo("Éxito", $"Backup creado correctamente:\n{backupCreado.Nombre}");

                textBoxDescripcion.Clear();
                CargarBackups();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al crear backup: {ex.Message}");
            }
        }

        // ==================== RESTAURAR BACKUP ====================
        private void BtnRestaurar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBackups.SelectedRows.Count == 0)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un backup para restaurar");
                    return;
                }

                BackupInfo backupSeleccionado = (BackupInfo)dgvBackups.SelectedRows[0].DataBoundItem;

                DialogResult resultado = MessageBox.Show(
                    $"¿Está seguro de que desea restaurar el backup del {backupSeleccionado.FechaCreacion:dd/MM/yyyy HH:mm:ss}?\n\n" +
                    "Se creará un backup de los datos actuales antes de restaurar.",
                    "Confirmar restauración",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado != DialogResult.Yes)
                    return;

                _ctrlBackup.RestaurarBackupSeleccionado(backupSeleccionado.Nombre);

                Utils.MsgInfo("Éxito", "Backup restaurado correctamente");
                CargarBackups();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al restaurar backup: {ex.Message}");
            }
        }

        // ==================== ELIMINAR BACKUP ====================
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBackups.SelectedRows.Count == 0)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un backup para eliminar");
                    return;
                }

                BackupInfo backupSeleccionado = (BackupInfo)dgvBackups.SelectedRows[0].DataBoundItem;

                DialogResult resultado = MessageBox.Show(
                    $"¿Está seguro de que desea eliminar el backup '{backupSeleccionado.Nombre}'?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado != DialogResult.Yes)
                    return;

                _ctrlBackup.EliminarBackupSeleccionado(backupSeleccionado.Nombre);

                Utils.MsgInfo("Éxito", "Backup eliminado correctamente");
                CargarBackups();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al eliminar backup: {ex.Message}");
            }
        }

        // ==================== RECARGAR ====================
        private void BtnRecargar_Click(object sender, EventArgs e)
        {
            try
            {
                CargarBackups();
                Utils.MsgInfo("Información", "Lista de backups actualizada");
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al recargar: {ex.Message}");
            }
        }

        // ==================== VER ARCHIVOS DEL BACKUP ====================
        private void BtnVerArchivos_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBackups.SelectedRows.Count == 0)
                {
                    Utils.MsgError("Validación", "Debe seleccionar un backup");
                    return;
                }

                BackupInfo backupSeleccionado = (BackupInfo)dgvBackups.SelectedRows[0].DataBoundItem;
                var archivos = _ctrlBackup.ObtenerArchivosDelBackup(backupSeleccionado.Nombre);

                // Crear formulario para mostrar archivos
                FormBackupArchivos formArchivos = new FormBackupArchivos(archivos, backupSeleccionado);
                formArchivos.ShowDialog();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al mostrar archivos: {ex.Message}");
            }
        }

        // ==================== LIMPIAR BACKUPS ANTIGUOS ====================
        private void BtnLimpiarAntiguos_Click(object sender, EventArgs e)
        {
            try
            {
                // Diálogo para seleccionar días
                FormSeleccionarDias formDias = new FormSeleccionarDias();
                if (formDias.ShowDialog() != DialogResult.OK)
                    return;

                int diasRetencion = formDias.DiasSeleccionados;

                int backupsEliminados = _ctrlBackup.LimpiarBackupsAntiguos(diasRetencion);

                Utils.MsgInfo("Éxito", $"Se eliminaron {backupsEliminados} backup(s) más antiguo(s) de {diasRetencion} días");
                CargarBackups();
            }
            catch (Exception ex)
            {
                Utils.MsgError("Error", $"Error al limpiar backups antiguos: {ex.Message}");
            }
        }

        // ==================== SELECCIÓN EN DATAGRIDVIEW ====================
        private void DgvBackups_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvBackups.SelectedRows.Count > 0)
                {
                    BackupInfo backup = (BackupInfo)dgvBackups.SelectedRows[0].DataBoundItem;
                    labelInfoSeleccionado.Text = $"Seleccionado: {backup.Nombre} | " +
                                               $"Archivos: {backup.CantidadArchivos} | " +
                                               $"Tamaño: {backup.TamanoTotalFormatado}";

                    btnRestaurar.Enabled = true;
                    btnEliminar.Enabled = true;
                    btnVerArchivos.Enabled = true;
                }
                else
                {
                    labelInfoSeleccionado.Text = "Seleccione un backup para ver más detalles";
                    btnRestaurar.Enabled = false;
                    btnEliminar.Enabled = false;
                    btnVerArchivos.Enabled = false;
                }
            }
            catch { }
        }
    }
}
