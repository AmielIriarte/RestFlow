using System.Collections.Generic;
using BE;
using Services;

namespace Mapper
{
    public class MesaMPP
    {
        private readonly IXmlRepoService<MesaBE> _repo;

        public MesaMPP()
        {
            _repo = new XmlRepoService<MesaBE>();
        }

        public void Crear(MesaBE mesa)
        {
            _repo.Alta(mesa);
        }
        public void Actualizar(MesaBE mesa)
        {
            _repo.Modificacion(mesa);
        }
        public void Eliminar(int id)
        {
            _repo.Baja(id);
        }
        public MesaBE ObtenerPorId(int id)
        {
            return _repo.ObtenerPorId(id);
        }
        public List<MesaBE> ObtenerTodos()
        {
            return _repo.ObtenerTodos();
        }
    }
}
