// Services/XmlRepository.cs
using System.Xml.Serialization;

namespace Services
{
    public class XmlRepository<T> where T : class, new()
    {
        private readonly string _rutaArchivo;

        public XmlRepository()
        {
            // Ruta relativa al proyecto // TODO : se copia al bin en Build
            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            _rutaArchivo = Path.Combine(basePath, "data", $"{typeof(T).Name}s.xml");

            if (!Directory.Exists(Path.GetDirectoryName(_rutaArchivo)))
                Directory.CreateDirectory(Path.GetDirectoryName(_rutaArchivo)!);
        }

        public List<T> GetAll()
        {
            if (!File.Exists(_rutaArchivo)) return new List<T>();

            var serializer = new XmlSerializer(typeof(List<T>));
            using var fs = new FileStream(_rutaArchivo, FileMode.Open);
            return (List<T>)serializer.Deserialize(fs)!;
        }

        public void SaveAll(List<T> lista)
        {
            var serializer = new XmlSerializer(typeof(List<T>));
            using var fs = new FileStream(_rutaArchivo, FileMode.Create);
            serializer.Serialize(fs, lista);
        }

        public void Add(T entidad)
        {
            List<T> _entidades = this.GetAll();
            SaveAll(_entidades.Append(entidad).ToList());
        }
        public void Update(T entidad) { /* implementar con Id */ }
        public void Delete(T entidad) { /* implementar con Id */ }
    }
}