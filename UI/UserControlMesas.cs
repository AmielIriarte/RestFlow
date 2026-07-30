using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlMesas : RestFlowUserControl
    {   // Textos para mostrar
        private const string Todos = "Todos";
        private const string TextoHabilitada = "Habilitada";
        private const string TextoDeshabilitada = "Deshabilitada";

        private readonly CtrlMesas _controlador;
        private List<MesaBE> _mesas = new List<MesaBE>();
        private MesaBE _mesaSeleccionada;
        private bool _actualizandoGrid;
        private bool _configurandoControles;

        public UserControlMesas()
        {
            InitializeComponent();
            _controlador = new CtrlMesas();

            ConfigurarControles();
            CargarMesas();
        }

        /// <summary>
        /// Configura los controles del UserControl, incluyendo los ComboBox para habilitación y filtros
        /// </summary>
        private void ConfigurarControles()
        {
            _configurandoControles = true;
            try
            {
                comboHabilitacion.Items.Clear();
                comboHabilitacion.Items.AddRange(new object[] { TextoHabilitada, TextoDeshabilitada });
                comboHabilitacion.SelectedIndex = 0;

                comboFiltroEstado.Items.Clear();
                comboFiltroEstado.Items.AddRange(new object[] {
                    Todos, MesaBE.EstadoLibre, MesaBE.EstadoOcupada 
                });
                comboFiltroEstado.SelectedIndex = 0;

                comboFiltroHabilitacion.Items.Clear();
                comboFiltroHabilitacion.Items.AddRange(new object[] { Todos, TextoHabilitada, TextoDeshabilitada });
                comboFiltroHabilitacion.SelectedIndex = 0;
            }
            finally
            {
                _configurandoControles = false;
            }
        }

        private void CargarMesas(bool conservarSeleccion = false)
        {
            if (_controlador == null)
                return;

            // Guardar el Id de la mesa seleccionada antes de recargar
            int? mesaSeleccionadaId;
            if (conservarSeleccion)
            {
                mesaSeleccionadaId = _mesaSeleccionada?.Id;
            } else
            {
                mesaSeleccionadaId = null;
            }

            //var mesaSeleccionadaId = conservarSeleccion ? _mesaSeleccionada?.Id : null;
            _mesaSeleccionada = null;
            _mesas = _controlador.ObtenerTodas();
            AplicarFiltros();

            // Si se conservó la selección, intentar seleccionar la misma mesa en el DGV
            if (mesaSeleccionadaId.HasValue && !SeleccionarMesaEnDGV(mesaSeleccionadaId.Value))
                LimpiarCampos();
        }

        private void AplicarFiltros()
        {
            var estado = comboFiltroEstado.SelectedItem?.ToString() ?? Todos;
            var habilitacion = comboFiltroHabilitacion.SelectedItem?.ToString() ?? Todos;
            var mesasFiltradas = _mesas.Where(
                m => estado == Todos || string.Equals(m.Estado, estado, StringComparison.OrdinalIgnoreCase))
                .Where(m => habilitacion == Todos || (habilitacion == TextoHabilitada && m.Habilitada) 
                || (habilitacion == TextoDeshabilitada && !m.Habilitada)).OrderBy(m => m.NroMesa).ToList();

            _actualizandoGrid = true;
            try
            {
                DGVMesas.DataSource = mesasFiltradas.Select(m => new
                {
                    m.Id,
                    m.NroMesa,
                    m.Capacidad,
                    m.Estado,
                    Habilitacion = m.Habilitada ? TextoHabilitada : TextoDeshabilitada,
                    Mozo = m.Mozo?.Nombre ?? "-",
                    m.Comentarios
                }).ToList();
                DGVMesas.Columns["Mozo"].HeaderText = "Mozo asignado";
                DGVMesas.ClearSelection();
                DGVMesas.CurrentCell = null;
                ReaplicarOrden(DGVMesas);
            }
            finally
            {
                _actualizandoGrid = false;
            }
        }

        private bool SeleccionarMesaEnDGV(int mesaId)
        {   // Intenta seleccionar la fila correspondiente a la mesa con el Id dado en el DGV
            foreach (DataGridViewRow fila in DGVMesas.Rows)
            {
                if (Convert.ToInt32(fila.Cells["Id"].Value) != mesaId)
                    continue;

                var celdaVisible = fila.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                if (celdaVisible != null)
                    DGVMesas.CurrentCell = celdaVisible;
                fila.Selected = true;
                return true;
            }

            return false;
        }

        private void LimpiarCampos()
        {
            numCapacidad.Value = 2;
            comboHabilitacion.SelectedIndex = 0;
            txtComentarios.Clear();
            DGVMesas.ClearSelection();
            DGVMesas.CurrentCell = null;
            _mesaSeleccionada = null;
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                var mesa = new MesaBE
                {
                    Id = 0,
                    Capacidad = (int)numCapacidad.Value,
                    Estado = MesaBE.EstadoLibre,
                    Habilitada = comboHabilitacion.SelectedItem?.ToString() != TextoDeshabilitada,
                    Comentarios = txtComentarios.Text
                };

                _controlador.CrearMesa(mesa);
                CargarMesas();
                LimpiarCampos();
                MsgInfo("Éxito", $"Mesa Nro {mesa.NroMesa} registrada.");
            }
            catch (Exception ex)
            {
                _mesaSeleccionada = null;
                CargarMesas();
                LimpiarCampos();
                MsgError("Error", ex.Message);
            }
        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (_mesaSeleccionada == null)
            {
                MsgError("Selección", "Seleccione una mesa.");
                return;
            }
            try
            {
                _mesaSeleccionada.Capacidad = (int)numCapacidad.Value;
                _mesaSeleccionada.Habilitada = comboHabilitacion.SelectedItem?.ToString() != TextoDeshabilitada;
                _mesaSeleccionada.Comentarios = txtComentarios.Text;

                _controlador.ActualizarMesa(_mesaSeleccionada);
                CargarMesas();
                LimpiarCampos();
                MsgInfo("Éxito", "Mesa modificada.");
            }
            catch (Exception ex)
            {
                _mesaSeleccionada = null;
                CargarMesas();
                LimpiarCampos();
                MsgError("Error", ex.Message);
            }
        }

        private void GridMesas_SelectionChanged(object sender, EventArgs e)
        {   // Actualizo los campos del formulario con los datos de la mesa seleccionada en el DGV
            if (_actualizandoGrid || DGVMesas.CurrentRow == null || DGVMesas.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(DGVMesas.CurrentRow.Cells["Id"].Value);
            _mesaSeleccionada = _mesas.FirstOrDefault(m => m.Id == id);
            if (_mesaSeleccionada == null)
                return;

            numCapacidad.Value = _mesaSeleccionada.Capacidad;
            comboHabilitacion.SelectedItem = _mesaSeleccionada.Habilitada ? TextoHabilitada : TextoDeshabilitada;
            txtComentarios.Text = _mesaSeleccionada.Comentarios ?? string.Empty;
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // Funcón para manejar el evento de selección en los combobox
        private void AplicarFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_configurandoControles)
                return;

            LimpiarCampos();
            AplicarFiltros();
        }
        private void comboFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarFiltro_SelectedIndexChanged(sender, e);
        }

        private void comboFiltroHabilitacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarFiltro_SelectedIndexChanged(sender, e);
        }
    }
}

