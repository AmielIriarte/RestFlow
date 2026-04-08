using System.Xml.Serialization;

namespace Services
{
    // Creo una clase estatica para manejar los XML de las entidades (con restricciones de implemetacion)
    public static class XmlManager<T> where T : class, IIdentificable, new()
    {
        private static readonly string rutaNombre = $"{typeof(T).Name}";
        private static readonly string rutaArchivo =
            Path.Combine( // TODO : Quitar hardcodeo
                "C:\\Users\\amiel\\Visual Studio Proyects\\RestFlow",
                "data", $"{rutaNombre}.xml"
            );
        // Objetos para serializar/deserializar los elementos o listas de elementos
        private static XmlSerializer Serializer = new XmlSerializer(typeof(T));
        private static XmlSerializer SerializerList = new XmlSerializer(typeof(List<T>),
                new XmlRootAttribute($"{rutaNombre}s"));

        public static T? Leer()
        {
            using (var fs = new StreamReader(rutaArchivo))
            {
                return Serializer.Deserialize(fs) as T;
            }
        }

        public static List<T> LeerLista()
        {
            if (!File.Exists(rutaArchivo)) return new List<T>();
            using (var fs = new StreamReader(rutaArchivo))
            {
                return (List<T>)SerializerList.Deserialize(fs)!;
            }
        }
        public static void Guardar(T objeto)
        {
            using (var fs = new StreamWriter(rutaArchivo))
            {
                Serializer.Serialize(fs, objeto);
            }
        }
        public static void GuardarLista(List<T> lista)
        {
            using (var fs = new StreamWriter(rutaArchivo))
            {
                SerializerList.Serialize(fs, lista);
            }
        }
    }
}
