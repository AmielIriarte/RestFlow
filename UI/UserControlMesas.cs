using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using CTRL_UI;

namespace UI
{
    public partial class UserControlMesas : RestFlowUserControl
    {
        public UserControlMesas()
        {
            InitializeComponent();
            ConfigurarEstados();
        }

        private readonly CtrlMesas _controlador;

        private List<MesaBE> _mesas = new List<MesaBE>();
        private MesaBE _mesaSeleccionada;

        public UserControlMesas(UsuarioBE usuario)
        {
            _controlador = new CtrlMesas(usuario);

            InitializeComponent();
            ConfigurarEstados();
            ConfigurarGrid();
            CargarMesas();
        }

        private void ConfigurarEstados()
        {
            comboEstado.Items.Clear();
            comboEstado.Items.AddRange(new object[]
            {
                MesaBE.EstadoLibre,
                MesaBE.EstadoOcupada,
                MesaBE.EstadoReservada
            });
            comboEstado.SelectedIndex = 0;
        }

        private void ConfigurarGrid()
        {
            comboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            gridMesas.AutoGenerateColumns = false;
            gridMesas.Columns.Clear();
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNroMesa", HeaderText = "Nro Mesa", DataPropertyName = "NroMesa", Width = 90 });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCapacidad", HeaderText = "Capacidad", DataPropertyName = "Capacidad", Width = 90 });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEstado", HeaderText = "Estado", DataPropertyName = "Estado", Width = 120 });
        }

        private void CargarMesas()
        {
            _mesas = _controlador.ObtenerTodas();
            gridMesas.DataSource = _mesas.Select(m => new
            {
                m.Id,
                m.NroMesa,
                m.Capacidad,
                m.Estado
            }).ToList();
        }

        private void LimpiarCampos()
        {
            numNroMesa.Value = 1;
            numCapacidad.Value = 2;
            comboEstado.SelectedIndex = 0;
            _mesaSeleccionada = null;
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                var mesa = new MesaBE
                {
                    Id = 0,
                    NroMesa = (int)numNroMesa.Value,
                    Capacidad = (int)numCapacidad.Value,
                    Estado = comboEstado.SelectedItem?.ToString() ?? MesaBE.EstadoLibre
                };

                _controlador.CrearMesa(mesa);
                MsgInfo("Exito", "Mesa registrada.");
                LimpiarCampos();
                CargarMesas();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }
        private void BtnModificar_Click(object sender, EventArgs e)
        {
            if (_mesaSeleccionada == null)
            {
                MsgError("Seleccion", "Seleccione una mesa.");
                return;
            }

            try
            {
                _mesaSeleccionada.NroMesa = (int)numNroMesa.Value;
                _mesaSeleccionada.Capacidad = (int)numCapacidad.Value;
                _mesaSeleccionada.Estado = comboEstado.SelectedItem?.ToString() ?? MesaBE.EstadoLibre;

                _controlador.ActualizarMesa(_mesaSeleccionada);
                MsgInfo("Exito", "Mesa modificada.");
                LimpiarCampos();
                CargarMesas();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }
        private void BtnOcupar_Click(object sender, EventArgs e)
        {
            if (_mesaSeleccionada == null)
            {
                MsgError("Seleccion", "Seleccione una mesa.");
                return;
            }

            if (_mesaSeleccionada.Estado == MesaBE.EstadoOcupada)
            {
                MsgError("Error", "La mesa ya esta ocupada.");
                return;
            }

            _controlador.OcuparMesa(_mesaSeleccionada.Id);
            MsgInfo("Exito", "Mesa ocupada.");
            CargarMesas();
        }

        private void BtnLiberar_Click(object sender, EventArgs e)
        {
            if (_mesaSeleccionada == null)
            {
                MsgError("Seleccion", "Seleccione una mesa.");
                return;
            }

            _controlador.LiberarMesa(_mesaSeleccionada.Id);
            MsgInfo("Exito", "Mesa liberada.");
            CargarMesas();
        }

        /// <summary>
        /// Al seleccionar una fila, se carga la info de la mesa en los campos para su modificación o para ocupar/liberar la misma.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GridMesas_SelectionChanged(object sender, EventArgs e)
        {
            if (gridMesas.CurrentRow == null || gridMesas.CurrentRow.IsNewRow)
                return;

            var id = Convert.ToInt32(gridMesas.CurrentRow.Cells["colId"].Value);
            _mesaSeleccionada = _mesas.FirstOrDefault(m => m.Id == id);
            if (_mesaSeleccionada == null)
                return;

            numNroMesa.Value = _mesaSeleccionada.NroMesa;
            numCapacidad.Value = _mesaSeleccionada.Capacidad;
            comboEstado.SelectedItem = _mesaSeleccionada.Estado;
        }

        private void BtnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();
    }
}

