using BE;
using CTRL_UI;
using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class UserControlBackup : RestFlowUserControl
    {
        private readonly CtrlBackup _ctrlBackup = new CtrlBackup();

        private List<BackupBE> _listaBackupsFiltrada = new List<BackupBE>();
        private List<BackupBE> _listaBackupsCompleta = new List<BackupBE>();
        private bool _filtroInicializado;

        public UserControlBackup()
        {
            InitializeComponent();
            if (EnModoDisenio)
                return;

            CargarBackups();
        }

        //protected override void OnLoad(EventArgs e)
        //{
        //    base.OnLoad(e);
        //}

        private void CargarBackups()
        {
            try
            {
                _listaBackupsCompleta = _ctrlBackup.ObtenerListaBackups();

                // Si el filtro no está inicializado, lo seteo con las fechas de los backups existentes
                if (!_filtroInicializado)
                    InicializarFechaPicker();

                AplicarFiltroRango();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al cargar backups: {ex.Message}");
            }
        }

        /// <summary>
        /// Inicializa los DateTimePickers de filtro con las fechas mínimas y máximas de los backups existentes.
        /// </summary>
        private void InicializarFechaPicker()
        {
            _filtroInicializado = true;

            // Si no hay backups, seteo ambos DateTimePickers a la fecha de hoy
            if (_listaBackupsCompleta.Count == 0)
            {
                dtpFiltroDesde.Value = DateTime.Today;
                dtpFiltroHasta.Value = DateTime.Today;
                return;
            }

            // Seteo "Desde" a la menor fecha de creación de los backups y el "Hasta" a la fecha actual
            dtpFiltroDesde.Value = _listaBackupsCompleta.Min(b => b.FechaCreacion).Date;
            dtpFiltroHasta.Value = DateTime.Now.Date;
        }

        private void AplicarFiltroRango()
        {
            // Obtengo las fechas seleccionadas en los DateTimePickers
            var desde = dtpFiltroDesde.Value.Date;
            var hasta = dtpFiltroHasta.Value.Date;
            // Obtengo la lista de backups filtrada por el rango de fechas
            _listaBackupsFiltrada = _ctrlBackup.ObtenerBackupsFiltroFecha(desde, hasta);

            if (_listaBackupsFiltrada.Count == 0)
            {
                labelInfoSeleccionado.Text = "No hay backups dentro del rango seleccionado";
                return;
            }

            // Actualizo el DataGridView con la lista filtrada
            dgvBackups.DataSource = null;
            dgvBackups.DataSource = _listaBackupsFiltrada;
            dgvBackups.ClearSelection();
            dgvBackups.CurrentCell = null;
            dgvBackups.Columns["TamanioTotal"].HeaderText = "Tamaño";

            // Actualizo la información de los labels
            ActualizarInformacion();
        }

        private void ActualizarInformacion()
        {
            try
            {
                labelInfoSeleccionado.Text = "Seleccione un backup para ver mas detalles";

                if (_listaBackupsCompleta.Count == 0)
                {
                    labelTotalBackups.Text = "Total: 0 backups";
                    labelTamanioTotal.Text = "Tamano total: 0 KB";
                    labelUltimoBackup.Text = "Ultimo backup: No disponible";
                    return;
                }

                labelTotalBackups.Text = _ctrlBackup.ArmarLabelTotalBackups(_listaBackupsFiltrada, _listaBackupsCompleta);

                long tamanioTotal = _ctrlBackup.ObtenerTamanioTotalBackups(_listaBackupsFiltrada);

                labelTamanioTotal.Text = $"Tamano listado: {BackupBE.FormatearTamanio(tamanioTotal)}";

                if (_listaBackupsFiltrada.Count == 0)
                {
                    labelUltimoBackup.Text = "Ultimo backup: No disponible en el rango";
                    return;
                }

                var backupMasReciente = _listaBackupsFiltrada[0];
                labelUltimoBackup.Text = $"Ultimo backup: {backupMasReciente.FechaCreacion:dd/MM/yyyy HH:mm:ss}";
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al actualizar informacion: {ex.Message}");
            }
        }

        private void btnCrearBackup_Click(object sender, EventArgs e)
        {
            try
            {
                var descripcion = textBoxDescripcion.Text.Trim();
                var backupCreado = _ctrlBackup.CrearBackupNuevo(descripcion);

                MsgInfo("Exito", $"Backup creado correctamente:\n{backupCreado.Nombre}");

                textBoxDescripcion.Clear();
                CargarBackups();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al crear backup: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtengo el backup seleccionado en el DataGridView.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private BackupBE ObtenerBackupSeleccionado()
        {
            if (dgvBackups.SelectedRows.Count == 0)
            {
                throw new InvalidOperationException("Debe seleccionar un backup para eliminar");
            }

            return (BackupBE)dgvBackups.SelectedRows[0].DataBoundItem;
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            try
            {
                BackupBE backupSeleccionado = this.ObtenerBackupSeleccionado();

                var resultado = MessageBox.Show(
                    $"Esta seguro de que desea restaurar el backup del {backupSeleccionado.FechaCreacion:dd/MM/yyyy HH:mm:ss}?\n\n",
                    "Confirmar restauracion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado != DialogResult.Yes)
                    return;

                _ctrlBackup.RestaurarBackupSeleccionado(backupSeleccionado.Nombre);

                MsgInfo("Exito", "Backup restaurado correctamente");
                CargarBackups();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al restaurar backup: {ex.Message}");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                BackupBE backupSeleccionado = this.ObtenerBackupSeleccionado();

                var resultado = MessageBox.Show(
                    $"Esta seguro de que desea eliminar el backup '{backupSeleccionado.Nombre}'?",
                    "Confirmar eliminacion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado != DialogResult.Yes)
                    return;

                _ctrlBackup.EliminarBackupSeleccionado(backupSeleccionado.Nombre);

                MsgInfo("Exito", "Backup eliminado correctamente");
                CargarBackups();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al eliminar backup: {ex.Message}");
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                AplicarFiltroRango();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al aplicar filtro: {ex.Message}");
            }
        }

        private void BtnLimpiarFiltro_Click(object sender, EventArgs e)
        {
            try
            {
                // Limpio los filtros y vuelvo a cargar todos los backups
                InicializarFechaPicker();
                AplicarFiltroRango();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al limpiar filtro: {ex.Message}");
            }
        }

        private void btnRestaurarDatosPrueba_Click(object sender, EventArgs e)
        {
            var resultado = MessageBox.Show(
                "Se reemplazaran los XML actuales por los datos de sample_data. Se intentara crear un backup automatico antes de restaurar.\n\nDesea continuar?",
                "Restaurar datos de prueba",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado != DialogResult.Yes)
                return;

            try
            {
                _ctrlBackup.RestaurarDatosDePrueba();
                MsgInfo("Exito", "Datos de prueba restaurados correctamente.");
                CargarBackups();
            }
            catch (Exception ex)
            {
                MsgError("Error", $"Error al restaurar datos de prueba: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza la información de labelInfoSeleccionado cuando cambia la selección en el DGV.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvBackups_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvBackups.SelectedRows.Count > 0)
                {
                    var backup = (BackupBE)dgvBackups.SelectedRows[0].DataBoundItem;
                    labelInfoSeleccionado.Text = $"Seleccionado: {backup.Nombre}";
                }
                else if (_listaBackupsFiltrada.Count > 0)
                {
                    labelInfoSeleccionado.Text = "Seleccione un backup para ver mas detalles";
                }
            }
            catch (Exception) { }
        }
    }
}
