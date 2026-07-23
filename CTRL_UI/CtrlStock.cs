using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlStock
    {
        private readonly InsumoBLL _insumoBLL;
        private readonly UsuarioBE _usuarioAdmin;

        public CtrlStock()
            : this(SesionUsuario.UsuarioActual)
        {
        }

        public CtrlStock(UsuarioBE usuarioAdmin)
        {
            _insumoBLL = new InsumoBLL();
            _usuarioAdmin = usuarioAdmin ?? throw new ArgumentNullException(nameof(usuarioAdmin));
        }

        public void CrearInsumo(InsumoBE insumo)
        {
            _insumoBLL.CrearInsumo(insumo, _usuarioAdmin.Id);
        }

        public InsumoBE ObtenerPorId(int insumoId)
        {
            return _insumoBLL.ObtenerPorId(insumoId);
        }

        public List<InsumoBE> ObtenerTodos()
        {
            return _insumoBLL.ObtenerTodos();
        }

        public void ActualizarInsumo(InsumoBE insumo)
        {
            _insumoBLL.ActualizarInsumo(insumo, _usuarioAdmin.Id);
        }

        public void EliminarInsumo(int insumoId)
        {
            _insumoBLL.EliminarInsumo(insumoId, _usuarioAdmin.Id);
        }

        public List<InsumoBE> ObtenerBajoStock(int minimo = 10)
        {
            return _insumoBLL.ObtenerBajoStock(minimo);
        }

        public void AgregarStock(int insumoId, int cantidad)
        {
            _insumoBLL.AgregarStock(insumoId, cantidad, _usuarioAdmin.Id);
        }

        public void ReducirStock(int insumoId, int cantidad)
        {
            _insumoBLL.ReducirStock(insumoId, cantidad, _usuarioAdmin.Id);
        }

        public void ActualizarPrecio(int insumoId, decimal nuevoPrecio)
        {
            _insumoBLL.ActualizarPrecio(insumoId, nuevoPrecio, _usuarioAdmin.Id);
        }
    }
}
