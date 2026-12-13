using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ItemMenuMPP
    {
        private readonly IXmlRepoService<ItemMenuBE> _repo;

        public ItemMenuMPP()
        {
            _repo = new XmlRepoService<ItemMenuBE>();
        }

        public void Crear(ItemMenuBE item)
        {
            _repo.Alta(item);
        }

        public void Actualizar(ItemMenuBE item)
        {
            _repo.Modificar(item);
        }

        public void Eliminar(int id)
        {
            ItemMenuBE itemMenu = _repo.ObtenerPorId(id);
            if (itemMenu != null && itemMenu.Activo)
            {
                itemMenu.Activo = false;
                _repo.Modificar(itemMenu);
            }
        }

        public List<ItemMenuBE> ObtenerActivos()
        {
            return _repo.ObtenerTodos().FindAll(c => c.Activo);
        }
    }
}
