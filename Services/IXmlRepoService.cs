using System.Collections.Generic;

namespace Services
{
    public interface IXmlRepoService<T> where T : class, new()
    {
        public List<T> ObtenerTodos();
        public List<T> ObtenerDesdeArchivo(string rutaArchivo);
        public T ObtenerPorId(int id);
        public void Alta(T objeto);
        public void Modificacion(T objeto);
        public void Baja(int id);
        public void GuardarTodos(List<T> lista);
    }
}
