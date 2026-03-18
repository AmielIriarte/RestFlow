using System.Xml.Serialization;

namespace Services
{
    public abstract class XmlManager<T> where T : class, new()
    {
        protected readonly string rutaArchivo =
            Path.Combine( // TODO : Quitar hardcodeo
                "C:\\Users\\amiel\\OneDrive\\Escritorio\\Trabajos UAI\\3er año\\TRABAJO FINAL\\CODIGO",
                "data", $"{typeof(T).Name}.xml"
            );

        // Objetos para serializar/deserializar los elementos o listas de elementos
        private XmlSerializer Serializer => new XmlSerializer(typeof(T));
        private XmlSerializer SerializerList => new XmlSerializer(typeof(List<T>));

        protected XmlManager()
        {
            if (!File.Exists(rutaArchivo))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(rutaArchivo)!);
                using var fs = new FileStream(rutaArchivo, FileMode.Create);
                SerializerList.Serialize(fs, new List<T>());
            }
        }

        public virtual T? LeerXml()
        {
            using var fs = new FileStream(rutaArchivo, FileMode.Open);
            return Serializer.Deserialize(fs) as T;
        }

        public virtual List<T> LeerXmlLista()
        {
            using var fs = new FileStream(rutaArchivo, FileMode.Open);
            return (List<T>)SerializerList.Deserialize(fs)!;
        }

        public virtual void GuardarXmlLista(List<T> lista)
        {
            using var fs = new FileStream(rutaArchivo, FileMode.Create);
            SerializerList.Serialize(fs, lista);
        }
    }
}
