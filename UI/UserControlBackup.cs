using CTRL_UI;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace UI
{
    public partial class UserControlBackup : RestFlowUserControl
    {
        private readonly CtrlBackup _ctrlBackup = new CtrlBackup();
        private List<BackupVistaDTO> _listaBackups = new List<BackupVistaDTO>();

        public UserControlBackup()
        {
            InitializeComponent();
            if (EnModoDisenio)
                return;

            AjustarLayoutResponsive();
            ConfigurarDataGridView();
            CargarBackups();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AjustarLayoutResponsive();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AjustarLayoutResponsive();
        }

        private void AjustarLayoutResponsive()
        {
            if (EnModoDisenio || groupBoxNuevoBackup == null || dgvBackups == null)
                return;

            groupBoxNuevoBackup.SetBounds(18, 72, 451, 130);
            groupBoxOpciones.SetBounds(475, 72, Math.Max(520, Width - 493), 130);
            groupBoxInformacion.SetBounds(18, 219, Math.Max(600, Width - 40), 53);
            labelInfoSeleccionado.Location = new System.Drawing.Point(18, 280);
            dgvBackups.SetBounds(18, 305, Math.Max(600, Width - 40), Math.Max(260, Height - 325));
        }

        // ==================== CARGA INICIAL ====================
        private void ConfigurarDataGridView()
        {
            try
            {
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
                    Name = "TamanioTotalFormateado",
                    HeaderText = "Tamaño",
                    DataPropertyName = "TamanioTotalFormateado",
                    Width = 100,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                });
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al configurar DataGridView: {ex.Message}");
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
                MsgError("Error", $"Error al cargar backups: {ex.Message}");
            }
        }

        private void ActualizarInformacion()
        {
            try
            {
                if (_listaBackups.Count == 0)
                {
                    labelTotalBackups.Text = "Total: 0 backups";
                    labelTamanioTotal.Text = "Tamaño total: 0 KB";
                    labelUltimoBackup.Text = "Último backup: No disponible";
                }
                else
                {
                    labelTotalBackups.Text = $"Total: {_listaBackups.Count} backup(s)";

                    long tamanioTotal = 0;
                    foreach (var backup in _listaBackups)
                    {
                        tamanioTotal += backup.TamanioTotal;
                    }

                    labelTamanioTotal.Text = $"Tamaño total: {_ctrlBackup.FormatearTamanio(tamanioTotal)}";

                    var backupMasReciente = _listaBackups[0];
                    labelUltimoBackup.Text = $"Último backup: {backupMasReciente.FechaCreacion:dd/MM/yyyy HH:mm:ss}";
                }
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al actualizar información: {ex.Message}");
            }
        }

        // ==================== CREAR BACKUP ====================
        private void btnCrearBackup_Click(object sender, EventArgs e)
        {
            try
            {
                string descripcion = textBoxDescripcion.Text.Trim();

                if (string.IsNullOrWhiteSpace(descripcion))
                {
                    descripcion = $"Backup automático - {DateTime.Now:dd/MM/yyyy}";
                }

                var backupCreado = _ctrlBackup.CrearBackupNuevo(descripcion);

                MsgInfo("Éxito", $"Backup creado correctamente:\n{backupCreado.Nombre}");

                textBoxDescripcion.Clear();
                CargarBackups();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al crear backup: {ex.Message}");
            }
        }

        // ==================== RESTAURAR BACKUP ====================
        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBackups.SelectedRows.Count == 0)
                {
                    MsgError("Validación", "Debe seleccionar un backup para restaurar");
                    return;
                }

                BackupVistaDTO backupSeleccionado = (BackupVistaDTO)dgvBackups.SelectedRows[0].DataBoundItem;

                DialogResult resultado = MessageBox.Show(
                    $"¿Está seguro de que desea restaurar el backup del {backupSeleccionado.FechaCreacion:dd/MM/yyyy HH:mm:ss}?\n\n" +
                    "Se creará un backup de los datos actuales antes de restaurar.",
                    "Confirmar restauración",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado != DialogResult.Yes)
                    return;

                _ctrlBackup.RestaurarBackupSeleccionado(backupSeleccionado.Nombre);

                MsgInfo("Éxito", "Backup restaurado correctamente");
                CargarBackups();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al restaurar backup: {ex.Message}");
            }
        }

        // ==================== ELIMINAR BACKUP ====================
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBackups.SelectedRows.Count == 0)
                {
                    MsgError("Validación", "Debe seleccionar un backup para eliminar");
                    return;
                }

                BackupVistaDTO backupSeleccionado = (BackupVistaDTO)dgvBackups.SelectedRows[0].DataBoundItem;

                DialogResult resultado = MessageBox.Show(
                    $"¿Está seguro de que desea eliminar el backup '{backupSeleccionado.Nombre}'?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado != DialogResult.Yes)
                    return;

                _ctrlBackup.EliminarBackupSeleccionado(backupSeleccionado.Nombre);

                MsgInfo("Éxito", "Backup eliminado correctamente");
                CargarBackups();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al eliminar backup: {ex.Message}");
            }
        }

        // ==================== RECARGAR ====================
        private void btnRecargar_Click(object sender, EventArgs e)
        {
            try
            {
                CargarBackups();
                MsgInfo("Información", "Lista de backups actualizada");
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al recargar: {ex.Message}");
            }
        }

        // ==================== VER ARCHIVOS DEL BACKUP ====================
        private void btnVerArchivos_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBackups.SelectedRows.Count == 0)
                {
                    MsgError("Validación", "Debe seleccionar un backup");
                    return;
                }

                BackupVistaDTO backupSeleccionado = (BackupVistaDTO)dgvBackups.SelectedRows[0].DataBoundItem;
                var archivos = _ctrlBackup.ObtenerArchivosDelBackup(backupSeleccionado.Nombre);

                // Crear formulario para mostrar archivos
                FormBackupArchivos formArchivos = new FormBackupArchivos(archivos, backupSeleccionado);
                formArchivos.ShowDialog();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al mostrar archivos: {ex.Message}");
            }
        }

        // ==================== LIMPIAR BACKUPS ANTIGUOS ====================
        private void btnLimpiarAntiguos_Click(object sender, EventArgs e)
        {
            try
            {
                // Diálogo para seleccionar días
                FormSeleccionarDias formDias = new FormSeleccionarDias();
                if (formDias.ShowDialog() != DialogResult.OK)
                    return;

                int diasRetencion = formDias.DiasSeleccionados;
                int backupsEliminados = _ctrlBackup.LimpiarBackupsAntiguos(diasRetencion);

                MsgInfo("Éxito", $"Se eliminaron {backupsEliminados} backup(s) más antiguo(s) de {diasRetencion} días");
                CargarBackups();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al limpiar backups antiguos: {ex.Message}");
            }
        }

        private void btnRestaurarDatosPrueba_Click(object sender, EventArgs e)
        {
            var resultado = MessageBox.Show(
                "Se reemplazarán los XML actuales por los datos de sample_data. Se intentará crear un backup automático antes de restaurar.\n\n¿Desea continuar?",
                "Restaurar datos de prueba",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado != DialogResult.Yes)
                return;

            try
            {
                _ctrlBackup.RestaurarDatosDePrueba();
                MsgInfo("Éxito", "Datos de prueba restaurados correctamente.");
                CargarBackups();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al restaurar datos de prueba: {ex.Message}");
            }
        }

        // ==================== SELECCIÓN EN DATAGRIDVIEW ====================
        private void DgvBackups_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvBackups.SelectedRows.Count > 0)
                {
                    BackupVistaDTO backup = (BackupVistaDTO)dgvBackups.SelectedRows[0].DataBoundItem;
                    labelInfoSeleccionado.Text = $"Seleccionado: {backup.Nombre}";
                }
                else
                {
                    labelInfoSeleccionado.Text = "Seleccione un backup para ver más detalles";
                }
            }
            catch (Exception) { }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            CerrarVista();
        }
    }
}

