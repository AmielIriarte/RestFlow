using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlItemsMenu
    {
        private readonly ItemMenuBLL _itemMenuBLL;
        private readonly UsuarioBE _usuario;

        public CtrlItemsMenu()
            : this(SesionUsuario.UsuarioActual)
        {
        }

        public CtrlItemsMenu(UsuarioBE usuario)
        {
            _usuario = usuario ?? throw new ArgumentNullException(nameof(usuario));
            _itemMenuBLL = new ItemMenuBLL();
        }

        public List<ItemMenuBE> ObtenerTodos()
        {
            return _itemMenuBLL.ObtenerTodos();
        }

        public bool EsDescuentoVigente(DescuentoBE descuento, DateTime fecha)
        {
            return ItemMenuBLL.EsDescuentoVigente(descuento, fecha);
        }

        public void CrearItem(ItemMenuBE item)
        {
            _itemMenuBLL.CrearItem(item, _usuario.Id);
        }

        public void ActualizarItem(ItemMenuBE item)
        {
            _itemMenuBLL.ActualizarItem(item, _usuario.Id);
        }

        public void EliminarItem(int itemId)
        {
            _itemMenuBLL.EliminarItem(itemId, _usuario.Id);
        }
    }
}
