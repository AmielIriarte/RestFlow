using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ItemMenuMPP
    {
        private readonly XmlManager<ItemMenuBE> _repository;

        public ItemMenuMPP()
        {
            _repository = new XmlManager<ItemMenuBE>();
        }

        public void Crear(ItemMenuBE item)
        {
            _repository.Alta(item);
        }

        public ItemMenuBE ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public List<ItemMenuBE> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }

        public void Actualizar(ItemMenuBE item)
        {
            _repository.Modificacion(item);
        }

        public void Eliminar(int id)
        {
            _repository.Baja(id);
        }
    }
}
