using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;
using Services;

namespace UI
{
    public partial class UserControlMesas : RestFlowUserControl
    {
        private const string Todos = "Todos";
        private const string TextoHabilitada = "Habilitada";
        private const string TextoDeshabilitada = "Deshabilitada";

        public UserControlMesas()
        {
            InitializeComponent();
            ConfigurarControles();
        }

        private readonly CtrlMesas _controlador;

        private List<MesaBE> _mesas = new List<MesaBE>();
        private MesaBE _mesaSeleccionada;
        private bool _actualizandoGrid;
        private bool _configurandoControles;
        private Timer _timerEstados;

        public UserControlMesas(UsuarioBE usuario)
        {
            _controlador = new CtrlMesas(usuario);

            InitializeComponent();
            ConfigurarControles();
            ConfigurarGrid();
            CargarMesas();
            ConfigurarActualizacionEstados();
            AplicarPermisosVista();
        }

        private void ConfigurarControles()
        {
            _configurandoControles = true;
            try
            {
                comboHabilitacion.Items.Clear();
                comboHabilitacion.Items.AddRange(new object[] { TextoHabilitada, TextoDeshabilitada });
                comboHabilitacion.SelectedIndex = 0;

                comboFiltroEstado.Items.Clear();
                comboFiltroEstado.Items.AddRange(new object[]
                {
                    Todos,
                    MesaBE.EstadoLibre,
                    MesaBE.EstadoOcupada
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

        private void ConfigurarGrid()
        {
            comboHabilitacion.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFiltroHabilitacion.DropDownStyle = ComboBoxStyle.DropDownList;
            gridMesas.AutoGenerateColumns = false;
            gridMesas.Columns.Clear();
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", DataPropertyName = "Id", Visible = false });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNroMesa", HeaderText = "Nro Mesa", DataPropertyName = "NroMesa", Width = 90 });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCapacidad", HeaderText = "Capacidad", DataPropertyName = "Capacidad", Width = 90 });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEstado", HeaderText = "Estado operativo", DataPropertyName = "Estado", Width = 150 });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHabilitacion", HeaderText = "Habilitación", DataPropertyName = "Habilitacion", Width = 130 });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMozo", HeaderText = "Mozo asignado", DataPropertyName = "Mozo", Width = 180 });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colComentarios", HeaderText = "Comentarios", DataPropertyName = "Comentarios", Width = 320 });
        }

        private void CargarMesas(bool conservarSeleccion = false)
        {
            if (_controlador == null)
                return;

            var mesaSeleccionadaId = conservarSeleccion ? _mesaSeleccionada?.Id : null;
            _mesaSeleccionada = null;
            _mesas = _controlador.ObtenerTodas();
            AplicarFiltros();

            if (mesaSeleccionadaId.HasValue && !SeleccionarMesaEnGrid(mesaSeleccionadaId.Value))
                LimpiarCampos();
        }

        private void AplicarFiltros()
        {
            var estado = comboFiltroEstado.SelectedItem?.ToString() ?? Todos;
            var habilitacion = comboFiltroHabilitacion.SelectedItem?.ToString() ?? Todos;
            var mesasFiltradas = _mesas
                .Where(m => estado == Todos || string.Equals(m.Estado, estado, StringComparison.OrdinalIgnoreCase))
                .Where(m => habilitacion == Todos
                    || (habilitacion == TextoHabilitada && m.Habilitada)
                    || (habilitacion == TextoDeshabilitada && !m.Habilitada))
                .OrderBy(m => m.NroMesa)
                .ToList();

            _actualizandoGrid = true;
            try
            {
                gridMesas.DataSource = mesasFiltradas.Select(m => new
                {
                    m.Id,
                    m.NroMesa,
                    m.Capacidad,
                    m.Estado,
                    Habilitacion = m.Habilitada ? TextoHabilitada : TextoDeshabilitada,
                    Mozo = m.Mozo?.Nombre ?? "-",
                    m.Comentarios
                }).ToList();
                gridMesas.ClearSelection();
                gridMesas.CurrentCell = null;
                ReaplicarOrden(gridMesas);
            }
            finally
            {
                _actualizandoGrid = false;
            }
        }

        private bool SeleccionarMesaEnGrid(int mesaId)
        {
            foreach (DataGridViewRow fila in gridMesas.Rows)
            {
                if (Convert.ToInt32(fila.Cells["colId"].Value) != mesaId)
                    continue;

                var celdaVisible = fila.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                if (celdaVisible != null)
                    gridMesas.CurrentCell = celdaVisible;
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
            _mesaSeleccionada = null;
            gridMesas.ClearSelection();
            gridMesas.CurrentCell = null;
        }

        private void AplicarPermisosVista()
        {
            if (_controlador == null)
                return;

            var puedeRegistrar = _controlador.TienePermiso(PermisosSistema.RegistrarMesa);
            var puedeModificar = _controlador.TienePermiso(PermisosSistema.ModificarMesa);
            var puedeEditarDatos = puedeRegistrar || puedeModificar;

            AplicarPermisoEdicion(puedeEditarDatos, numCapacidad, comboHabilitacion, txtComentarios);
            AplicarPermisoAccion(puedeRegistrar, btnRegistrar);
            AplicarPermisoAccion(puedeModificar, btnModificar);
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
        {
            if (_actualizandoGrid || gridMesas.CurrentRow == null || gridMesas.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(gridMesas.CurrentRow.Cells["colId"].Value);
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

        private void Filtros_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_configurandoControles)
                return;

            LimpiarCampos();
            AplicarFiltros();
        }

        private void ConfigurarActualizacionEstados()
        {
            _timerEstados = new Timer { Interval = 30000 };
            _timerEstados.Tick += (sender, e) =>
            {
                if (Visible)
                    CargarMesas(true);
            };
            _timerEstados.Start();
            Disposed += (sender, e) => _timerEstados?.Dispose();
        }
    }
}

