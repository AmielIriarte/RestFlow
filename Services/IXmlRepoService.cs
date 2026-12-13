using System.Collections.Generic;

namespace Services
{
    public interface IXmlRepoService<T> where T : class
    {
        public List<T> ObtenerTodos();
        public T ObtenerPorId(int id);
        public void Alta(T objeto);
        public void Modificar(T objeto);
        public void GuardarTodos(List<T> lista);
    }
}
