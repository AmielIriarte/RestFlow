using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlStock
    {
        private readonly InsumoBLL _insumoBLL;

        public CtrlStock()
        {
            _insumoBLL = new InsumoBLL();
        }

        public void CrearInsumo(InsumoBE insumo)
        {
            _insumoBLL.CrearInsumo(insumo);
        }

        public List<InsumoBE> ObtenerTodos()
        {
            return _insumoBLL.ObtenerTodos();
        }

        public void ActualizarInsumo(InsumoBE insumo)
        {
            _insumoBLL.ActualizarInsumo(insumo);
        }

        public void EliminarInsumo(int insumoId)
        {
            _insumoBLL.EliminarInsumo(insumoId);
        }

        public void AgregarStock(int insumoId, int cantidad)
        {
            _insumoBLL.AgregarStock(insumoId, cantidad);
        }

        public void ReducirStock(int insumoId, int cantidad)
        {
            _insumoBLL.ReducirStock(insumoId, cantidad);
        }
    }
}
