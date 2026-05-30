using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BE;
using BLL;

namespace UI
{
    public partial class FormMesas : FormUtils
    {
        private readonly UsuarioBE _usuario;
        private readonly MesaBLL _mesaBLL;

        private List<MesaBE> _mesas = new List<MesaBE>();
        private MesaBE _mesaSeleccionada;

        public FormMesas(UsuarioBE usuario)
        {
            _usuario = usuario;
            _mesaBLL = new MesaBLL();

            InitializeComponent();
            ConfigurarGrid();
            CargarMesas();
        }

        private void ConfigurarGrid()
        {
            gridMesas.AutoGenerateColumns = false;
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nro Mesa", DataPropertyName = "NroMesa", Width = 80 });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Capacidad", DataPropertyName = "Capacidad", Width = 80 });
            gridMesas.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Estado", Width = 100 });
        }

        private void CargarMesas()
        {
            _mesas = _mesaBLL.ObtenerTodas();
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

        private void SeleccionarMesa()
        {
            if (gridMesas.CurrentRow == null) return;
            var id = (int)gridMesas.CurrentRow.Cells[0].Value;
            _mesaSeleccionada = _mesas.FirstOrDefault(m => m.Id == id);
            if (_mesaSeleccionada == null) return;

            numNroMesa.Value = _mesaSeleccionada.NroMesa;
            numCapacidad.Value = _mesaSeleccionada.Capacidad;
            comboEstado.SelectedItem = _mesaSeleccionada.Estado;
        }

        private void RegistrarMesa()
        {
            try
            {
                var mesa = new MesaBE
                {
                    Id = _mesas.Any() ? _mesas.Max(m => m.Id) + 1 : 1,
                    NroMesa = (int)numNroMesa.Value,
                    Capacidad = (int)numCapacidad.Value,
                    Estado = "Libre"
                };

                _mesas.Add(mesa);
                MsgInfo("Éxito", "Mesa registrada exitosamente.");
                LimpiarCampos();
                CargarMesas();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void ModificarMesa()
        {
            if (_mesaSeleccionada == null)
            {
                MsgError("Selección", "Seleccione una mesa para modificar.");
                return;
            }

            try
            {
                _mesaSeleccionada.NroMesa = (int)numNroMesa.Value;
                _mesaSeleccionada.Capacidad = (int)numCapacidad.Value;
                _mesaSeleccionada.Estado = comboEstado.SelectedItem.ToString();

                MsgInfo("Éxito", "Mesa modificada exitosamente.");
                LimpiarCampos();
                CargarMesas();
            }
            catch (Exception ex)
            {
                MsgError("Error", ex.Message);
            }
        }

        private void OcuparMesa()
        {
            if (_mesaSeleccionada == null)
            {
                MsgError("Selección", "Seleccione una mesa para ocupar.");
                return;
            }

            if (_mesaSeleccionada.Estado == "Ocupada")
            {
                MsgError("Error", "La mesa ya está ocupada.");
                return;
            }

            _mesaBLL.ActualizarEstado(_mesaSeleccionada.Id, "Ocupada");
            _mesaSeleccionada.Estado = "Ocupada";
            MsgInfo("Éxito", "Mesa ocupada.");
            CargarMesas();
        }

        private void LiberarMesa()
        {
            if (_mesaSeleccionada == null)
            {
                MsgError("Selección", "Seleccione una mesa para liberar.");
                return;
            }

            _mesaBLL.ActualizarEstado(_mesaSeleccionada.Id, "Libre");
            _mesaSeleccionada.Estado = "Libre";
            MsgInfo("Éxito", "Mesa liberada.");
            CargarMesas();
        }

        private void BtnRegistrar_Click(object sender, EventArgs e) => RegistrarMesa();
        private void BtnModificar_Click(object sender, EventArgs e) => ModificarMesa();
        private void BtnOcupar_Click(object sender, EventArgs e) => OcuparMesa();
        private void BtnLiberar_Click(object sender, EventArgs e) => LiberarMesa();
        private void BtnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();
        private void GridMesas_SelectionChanged(object sender, EventArgs e) => SeleccionarMesa();
    }
}

