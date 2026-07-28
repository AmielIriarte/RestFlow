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

        public ItemMenuBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }

        public List<ItemMenuBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }

        public void Actualizar(ItemMenuBE item)
        {
            _repo.Modificacion(item);
        }

        public void Eliminar(int id)
        {
            _repo.Baja(id);
        }
    }
}
