using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlRecetas
    {
        private readonly RecetaBLL _recetaBLL;
        private readonly InsumoBLL _insumoBLL;
        private readonly ItemMenuBLL _itemMenuBLL;
        private readonly UsuarioBE _usuario;

        public CtrlRecetas()
            : this(SesionUsuario.UsuarioActual)
        {
        }

        public CtrlRecetas(UsuarioBE usuario)
        {
            _usuario = usuario ?? throw new ArgumentNullException(nameof(usuario));
            _recetaBLL = new RecetaBLL();
            _insumoBLL = new InsumoBLL();
            _itemMenuBLL = new ItemMenuBLL();
        }

        public List<RecetaBE> ObtenerRecetas()
        {
            return _recetaBLL.ObtenerTodas();
        }

        public List<InsumoBE> ObtenerInsumos()
        {
            return _insumoBLL.ObtenerTodos();
        }

        public List<ItemMenuBE> ObtenerItemsMenu()
        {
            return _itemMenuBLL.ObtenerTodos();
        }

        public void CrearReceta(RecetaBE receta)
        {
            _recetaBLL.CrearReceta(receta, _usuario.Id);
        }

        public void ActualizarReceta(RecetaBE receta)
        {
            _recetaBLL.ActualizarReceta(receta, _usuario.Id);
        }

        public void EliminarReceta(int recetaId)
        {
            _recetaBLL.EliminarReceta(recetaId, _usuario.Id);
        }
    }
}
