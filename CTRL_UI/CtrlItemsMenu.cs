using System;
using System.Collections.Generic;
using BE;
using BLL;

namespace CTRL_UI
{
    public class CtrlItemsMenu
    {
        private readonly ItemMenuBLL _itemMenuBLL;

        public CtrlItemsMenu()
        {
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
            _itemMenuBLL.CrearItem(item);
        }

        public void ActualizarItem(ItemMenuBE item)
        {
            _itemMenuBLL.ActualizarItem(item);
        }

        public void EliminarItem(int itemId)
        {
            _itemMenuBLL.EliminarItem(itemId);
        }
    }
}
