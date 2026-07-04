using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class ItemMenuMPP
    {
        private readonly XmlRepository<ItemMenuBE> _repository;

        public ItemMenuMPP()
        {
            _repository = new XmlRepository<ItemMenuBE>();
        }

        public void Crear(ItemMenuBE item)
        {
            _repository.Add(item);
        }

        public ItemMenuBE ObtenerPorId(int id)
        {
            return _repository.GetById(id);
        }

        public List<ItemMenuBE> ObtenerTodos()
        {
            return _repository.GetAll();
        }

        public void Actualizar(ItemMenuBE item)
        {
            _repository.Update(item);
        }

        public void Eliminar(int id)
        {
            _repository.Delete(id);
        }
    }
}
