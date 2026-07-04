using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml.Serialization;

namespace Services
{
    /// <summary>
    /// Repositorio genérico para manejar persistencia en XML con operaciones CRUD
    /// </summary>
    public class XmlRepository<T> where T : class, IIdentificable, new()
    {
        private static readonly object SyncRoot = new object();
        private readonly string _rutaNombre = $"{typeof(T).Name}";
        private readonly string _rutaArchivo;
        //private readonly XmlSerializer _serializer = new XmlSerializer(typeof(T));
        private readonly XmlSerializer _serializerList = new XmlSerializer(typeof(List<T>),
            new XmlRootAttribute($"{typeof(T).Name}s"));

        public XmlRepository()
        {
            MigradorDatosXml.NormalizarNombresEntidades();
            string dataFolder = DirectoryManager.getDataDirectory();

            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }

            _rutaArchivo = Path.Combine(dataFolder, $"{_rutaNombre}.xml");
        }

        /// <summary>
        /// Obtiene todos los elementos del archivo XML
        /// </summary>
        public List<T> GetAll()
        {
            lock (SyncRoot)
            {
                if (!File.Exists(_rutaArchivo)) return new List<T>();

                try
                {
                    using (var fs = new StreamReader(_rutaArchivo))
                    {
                        var resultado = (List<T>)_serializerList.Deserialize(fs)!;
                        return resultado ?? new List<T>();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al leer la lista de {_rutaNombre}: {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// Obtiene un elemento por ID
        /// </summary>
        public T GetById(int id)
        {
            return GetAll().FirstOrDefault(x => x.Id == id);
        }

        /// <summary>
        /// Agrega un nuevo elemento a la lista
        /// </summary>
        public void Add(T objeto)
        {
            if (objeto == null) throw new ArgumentNullException(nameof(objeto));

            lock (SyncRoot)
            {
                var lista = GetAll();

                // Asignar ID automáticamente si es 0
                if (objeto.Id == 0)
                {
                    objeto.Id = lista.Any() ? lista.Max(x => x.Id) + 1 : 1;
                }

                lista.Add(objeto);
                SaveAll(lista);
            }
        }

        /// <summary>
        /// Actualiza un elemento existente
        /// </summary>
        public void Update(T objeto)
        {
            if (objeto == null) throw new ArgumentNullException(nameof(objeto));

            lock (SyncRoot)
            {
                var lista = GetAll();
                var indice = lista.FindIndex(x => x.Id == objeto.Id);

                if (indice == -1)
                    throw new Exception($"No se encontró {_rutaNombre} con ID {objeto.Id}");

                lista[indice] = objeto;
                SaveAll(lista);
            }
        }

        /// <summary>
        /// Elimina un elemento por ID
        /// </summary>
        public void Delete(int id)
        {
            lock (SyncRoot)
            {
                var lista = GetAll();
                var elemento = lista.FirstOrDefault(x => x.Id == id);

                if (elemento == null)
                    throw new Exception($"No se encontró {_rutaNombre} con ID {id}");

                lista.RemoveAll(x => x.Id == elemento.Id);
                SaveAll(lista);
            }
        }

        /// <summary>
        /// Guarda la lista completa (sobrescribe el archivo)
        /// </summary>
        public void SaveAll(List<T> lista)
        {
            if (lista == null) throw new ArgumentNullException(nameof(lista));

            lock (SyncRoot)
            {
                var rutaTemporal = Path.Combine(
                    Path.GetDirectoryName(_rutaArchivo) ?? string.Empty,
                    $".{Path.GetFileName(_rutaArchivo)}.{Guid.NewGuid():N}.tmp");

                try
                {
                    using (var fs = new StreamWriter(rutaTemporal))
                    {
                        _serializerList.Serialize(fs, lista);
                    }

                    ReemplazarArchivoConReintentos(rutaTemporal);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al guardar la lista de {_rutaNombre}: {ex.Message}", ex);
                }
                finally
                {
                    if (File.Exists(rutaTemporal))
                        File.Delete(rutaTemporal);
                }
            }
        }

        private void ReemplazarArchivoConReintentos(string rutaTemporal)
        {
            const int intentos = 4;
            for (var intento = 1; intento <= intentos; intento++)
            {
                try
                {
                    if (File.Exists(_rutaArchivo))
                        File.Replace(rutaTemporal, _rutaArchivo, null, true);
                    else
                        File.Move(rutaTemporal, _rutaArchivo);

                    return;
                }
                catch (IOException) when (intento < intentos)
                {
                    Thread.Sleep(75 * intento);
                }
            }
        }

        /// <summary>
        /// Verifica si existe un elemento con el ID especificado
        /// </summary>
        public bool Exists(int id)
        {
            return GetAll().Any(x => x.Id == id);
        }

        /// <summary>
        /// Cuenta cuántos elementos hay
        /// </summary>
        public int Count()
        {
            return GetAll().Count;
        }
    }
}

