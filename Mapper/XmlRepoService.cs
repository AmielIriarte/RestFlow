using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Services;
using System.Xml.Serialization;

namespace Mapper
{
    /// <summary>
    /// Clase genérica para manejar persistencia en XML con operaciones CRUD.
    /// Implementación basada únicamente en System.Xml y System.Xml.Linq para leer/escribir XML.
    /// </summary>
    public class XmlRepoService<T> : IXmlRepoService<T> where T : class
    {
        // Defino una variable de sincronización para que los métodos sean "thread-safe" (múltiples hilos)
        private static readonly object SyncRoot = new object();

        // Defino el atributo XML para manejar elementos nulos
        private const string AtributoNulo = "esNull";

        // Variable que guarda la info de la propiedad "Id" del tipo genérico
        private static readonly PropertyInfo PropiedadId = ObtenerPropiedadId();

        private readonly IDirectoryManager _directoryManager = new DirectoryManagerService();
        private readonly string _rutaNombre = $"{typeof(T).Name}";
        private readonly string _rutaArchivo;

        public XmlRepoService()
        {   // Obtengo el repositorio raíz y lo creo si no existe
            string carpetaDatos = _directoryManager.ObtenerDirRepositorio();

            Directory.CreateDirectory(carpetaDatos);

            // Defino la ruta del archivo XML según el nombre del tipo genérico
            _rutaArchivo = Path.Combine(carpetaDatos, $"{_rutaNombre}.xml");
        }

        public List<T> ObtenerTodos()
        {
            lock (SyncRoot)
            {   // Si no existe el archivo, devuelvo lista vacía
                if (!File.Exists(_rutaArchivo))
                {
                    return new List<T>();
                }

                try
                {
                    XDocument documento = XDocument.Load(_rutaArchivo, LoadOptions.None);
                    if (documento.Root == null)
                    {
                        return new List<T>();
                    }
                    // Si el documento tiene elementos, retorno la lista de elementos deserializados
                    return documento.Root.Elements().Select(
                        elemento => DeserializarObjeto(elemento, typeof(T)) as T).Where(
                        objeto => objeto != null).ToList();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al leer la lista de {_rutaNombre}: {ex.Message}", ex);
                }
            }
        }

        public T ObtenerPorId(int id)
        {
            lock (SyncRoot)
            {
                if (!File.Exists(_rutaArchivo))
                {
                    return null;
                }

                try
                {
                    XDocument documento = XDocument.Load(_rutaArchivo, LoadOptions.None);
                    XElement elemento = documento.Root?.Elements().FirstOrDefault(
                        e => ObtenerIdDesdeElemento(e) == id);

                    if (elemento != null)
                    {
                        return DeserializarObjeto(elemento, typeof(T)) as T;
                    }
                    
                    return null;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al leer {_rutaNombre} con ID {id}: {ex.Message}", ex);
                }
            }
        }

        public void Alta(T objeto)
        {
            if (objeto == null)
            {
                throw new ArgumentNullException(nameof(objeto));
            }

            lock (SyncRoot)
            {   // Obtengo la lista de objetos
                List<T> lista = ObtenerTodos();

                // Hago que el objeto tenga un Id válido (si no tiene, le asigno uno incremental)
                if (ObtenerId(objeto) == 0)
                {
                    int idIncremental = 1;
                    if (lista.Any())
                    {
                        idIncremental = lista.Max(ObtenerId) + 1;
                    }
                    // Seteo el valor de la propiedad Id del objeto genérico usando reflexión
                    EscribirValorPropiedad(PropiedadId, objeto, idIncremental);
                }

                lista.Add(objeto);
                GuardarTodos(lista);
            }
        }

        public void Modificar(T objeto)
        {
            if (objeto == null)
            {
                throw new ArgumentNullException(nameof(objeto));
            }

            lock (SyncRoot)
            {
                List<T> lista = ObtenerTodos();
                int idObjeto = ObtenerId(objeto);

                // Busco el índice del objeto a modificar en la lista
                int indice = lista.FindIndex(x => ObtenerId(x) == idObjeto);
                if (indice == -1)
                {
                    throw new Exception($"No se encontro {_rutaNombre} con ID {idObjeto}");
                }

                lista[indice] = objeto;
                GuardarTodos(lista);
            }
        }

        /// <summary>
        /// Guarda una lista de objetos genéricos en el archivo XML correspondiente, reemplándolo de forma segura
        /// </summary>
        /// <param name="lista"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="Exception"></exception>
        public void GuardarTodos(List<T> lista)
        {
            if (lista == null)
            {
                throw new ArgumentNullException(nameof(lista));
            }

            lock (SyncRoot)
            {
                string rutaTemporal = Path.Combine(
                    Path.GetDirectoryName(_rutaArchivo) ?? string.Empty,
                    $".{Path.GetFileName(_rutaArchivo)}.{Guid.NewGuid():N}.tmp");

                try
                {
                    XElement raiz = new XElement($"{typeof(T).Name}s");

                    foreach (T objeto in lista)
                    {
                        if (objeto != null)
                        {
                            raiz.Add(SerializarObjeto(objeto,
                                objeto.GetType().Name,
                                new Stack<object>()));
                        }
                    }

                    var documento = new XDocument(new XDeclaration("1.0", "utf-8", null), raiz);
                    var configuracion = new XmlWriterSettings { Indent = true, OmitXmlDeclaration = false };

                    using (XmlWriter escritor = XmlWriter.Create(rutaTemporal, configuracion))
                    {
                        documento.Save(escritor);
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
                    {
                        File.Delete(rutaTemporal);
                    }
                }
            }
        }

        /// <summary>
        /// Valido que el tipo genérico tenga una propiedad públic "Id" de tipo Int (legible y escribible)
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private static PropertyInfo ObtenerPropiedadId()
        {
            PropertyInfo propiedad = typeof(T).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public);

            if (propiedad == null || !propiedad.CanRead || !propiedad.CanWrite || propiedad.PropertyType != typeof(int))
            {
                throw new InvalidOperationException($"El tipo {typeof(T).Name} debe tener una propiedad pública Id de tipo int.");
            }

            return propiedad;
        }

        private static int ObtenerId(T objeto)
        {   // Obtengo el valor de la propiedad Id del objeto genérico usando reflexión (si no lo encuentro, devuelvo 0)
            return (int)LeerValorPropiedad(PropiedadId, objeto);
        }

        private static int ObtenerIdDesdeElemento(XElement elemento)
        {
            XElement elementoId = elemento?.Element("Id");
            if (elementoId == null || string.IsNullOrWhiteSpace(elementoId.Value))
            {
                return 0;
            }

            return int.TryParse(elementoId.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id)
                ? id : 0;
        }

        /// <summary>
        /// Serializa un objeto genérico a un elemento XML, manejando tipos simples, colecciones y referencias circulares
        /// </summary>
        /// <param name="objeto"></param>
        /// <param name="nombreElemento"></param>
        /// <param name="rutaObjetos"></param>
        /// <returns></returns>
        private static XElement SerializarObjeto(object objeto, string nombreElemento, Stack<object> rutaObjetos)
        {
            if (objeto == null)
            {
                return CrearElementoNulo(nombreElemento);
            }

            Type tipo = objeto.GetType();
            if (EsTipoSimple(tipo))
            {
                return new XElement(nombreElemento, ConvertirSimpleATexto(objeto));
            }

            if (rutaObjetos.Any(anterior => ReferenceEquals(anterior, objeto)))
            {
                return CrearElementoNulo(nombreElemento);
            }

            rutaObjetos.Push(objeto);

            XElement elemento = new XElement(nombreElemento);
            object valor;
            foreach (PropertyInfo propiedad in ObtenerPropiedadesPersistibles(tipo))
            {
                valor = LeerValorPropiedad(propiedad, objeto);
                elemento.Add(SerializarPropiedad(propiedad, valor, rutaObjetos));
            }

            rutaObjetos.Pop();
            return elemento;
        }

        /// <summary>
        /// Serializa una propiedad de un objeto a un elemento XML, manejando tipos simples, colecciones y referencias circulares
        /// </summary>
        /// <param name="propiedad"></param>
        /// <param name="valor"></param>
        /// <param name="rutaObjetos"></param>
        /// <returns></returns>
        private static XElement SerializarPropiedad(PropertyInfo propiedad, object valor, Stack<object> rutaObjetos)
        {
            string nombreElemento = propiedad.Name;

            if (valor != null && EsLista(propiedad.PropertyType))
            {
                XElement contenedor = new XElement(nombreElemento);

                foreach (object item in (IEnumerable)valor)
                {
                    if (item != null)
                    {
                        contenedor.Add(SerializarObjeto(item, item.GetType().Name, rutaObjetos));
                    }
                }
                return contenedor;
            }
            return SerializarObjeto(valor, nombreElemento, rutaObjetos);
        }

        /// <summary>
        /// Deserializa un elemento XML a un objeto genérico, manejando tipos simples, colecciones y referencias circulares
        /// </summary>
        /// <param name="elemento"></param>
        /// <param name="tipoEsperado"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private static object DeserializarObjeto(XElement elemento, Type tipoEsperado)
        {
            if (EsElementoNulo(elemento))
            {
                return ObtenerValorNulo(tipoEsperado);
            }

            Type tipoReal = ResolverTipoElemento(elemento.Name.LocalName, tipoEsperado) ?? tipoEsperado;
            if (EsTipoSimple(tipoReal))
            {
                return ConvertirTextoASimple(elemento.Value, tipoReal);
            }

            if (tipoReal.IsAbstract || tipoReal.IsInterface)
            {
                throw new InvalidOperationException($"No se puede instanciar el tipo abstracto o interfaz {tipoReal.Name}.");
            }

            object objeto = Activator.CreateInstance(tipoReal, true);
            object valor;
            foreach (var propiedad in ObtenerPropiedadesPersistibles(tipoReal))
            {
                XElement elementoPropiedad = elemento.Elements().FirstOrDefault(
                    e => string.Equals(e.Name.LocalName, propiedad.Name, StringComparison.Ordinal));
                if (elementoPropiedad != null)
                {
                    valor = DeserializarPropiedad(elementoPropiedad, propiedad.PropertyType);
                    EscribirValorPropiedad(propiedad, objeto, valor);
                }
            }

            return objeto;
        }

        private static object LeerValorPropiedad(PropertyInfo propiedad, object instancia)
        {
            MethodInfo getter = propiedad.GetGetMethod(true);
            return getter == null ? null : getter.Invoke(instancia, null);
        }

        private static void EscribirValorPropiedad(PropertyInfo propiedad, object instancia, object valor)
        {
            MethodInfo setter = propiedad.GetSetMethod(true);
            setter?.Invoke(instancia, new[] { valor });
        }

        /// <summary>
        /// Deserializa un elemento XML a una propiedad de un objeto, manejando tipos simples, colecciones y referencias circulares
        /// </summary>
        /// <param name="elemento"></param>
        /// <param name="tipoPropiedad"></param>
        /// <returns></returns>
        private static object DeserializarPropiedad(XElement elemento, Type tipoPropiedad)
        {
            if (EsElementoNulo(elemento))
            {
                return ObtenerValorNulo(tipoPropiedad);
            }

            if (EsLista(tipoPropiedad))
            {
                Type tipoItem = tipoPropiedad.GetGenericArguments()[0];
                IList lista = (IList)Activator.CreateInstance(tipoPropiedad);

                foreach (XElement itemElemento in elemento.Elements())
                {
                    lista.Add(DeserializarObjeto(itemElemento, tipoItem));
                }

                return lista;
            }

            return EsTipoSimple(tipoPropiedad)
                ? ConvertirTextoASimple(elemento.Value, tipoPropiedad)
                : DeserializarObjeto(elemento, tipoPropiedad);
        }

        /// <summary>
        /// Obtiene las propiedades de un tipo que son persistibles en XML, es decir, públicas, legibles, escribibles y no marcadas con XmlIgnore
        /// </summary>
        /// <param name="tipo"></param>
        /// <returns></returns>
        private static IEnumerable<PropertyInfo> ObtenerPropiedadesPersistibles(Type tipo)
        {
            return tipo.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where(
                p => p.CanRead && p.CanWrite &&
                p.GetIndexParameters().Length == 0
                && !p.IsDefined(typeof(XmlIgnoreAttribute), false)
                && (EsPublica(p) 
                || p.GetCustomAttributes(false).Any(a => a is XmlArrayAttribute)));
        }

        private static bool EsPublica(PropertyInfo propiedad)
        {
            MethodInfo getter = propiedad.GetGetMethod(true);
            MethodInfo setter = propiedad.GetSetMethod(true);

            return (getter?.IsPublic ?? false) || (setter?.IsPublic ?? false);
        }

        private static Type ResolverTipoElemento(string nombreElemento, Type tipoEsperado)
        {   // Resuelvo el tipo de un elemento XML a un tipo de objeto, considerando alias y tipos esperados
            if (tipoEsperado.Name == nombreElemento)
            {
                return tipoEsperado;
            }

            Type tipo = tipoEsperado.Assembly.GetType($"{tipoEsperado.Namespace}.{nombreElemento}");

            return tipo != null && tipoEsperado.IsAssignableFrom(tipo) ? tipo : null;
        }

        private static bool EsLista(Type tipo)
        {   // Verifico si el tipo es una colección, es decir, una lista genérica
            return tipo.IsGenericType && tipo.GetGenericTypeDefinition() == typeof(List<>);
        }

        private static bool EsTipoSimple(Type tipo)
        {   // Verifico si el tipo es un tipo simple, es decir, primitivo, enum, string, decimal, DateTime o Guid
            Type tipoBase = Nullable.GetUnderlyingType(tipo) ?? tipo;
            return tipoBase.IsPrimitive || tipoBase.IsEnum || tipoBase == typeof(string)
                || tipoBase == typeof(decimal) || tipoBase == typeof(DateTime) || tipoBase == typeof(Guid);
        }

        private static string ConvertirSimpleATexto(object valor)
        {   // Convierto un valor simple a su representación en texto para XML, usando XmlConvert y formatos estándar
            switch (valor)
            {
                case bool booleano:
                    return XmlConvert.ToString(booleano);
                case byte numero:
                    return XmlConvert.ToString(numero);
                case short numero:
                    return XmlConvert.ToString(numero);
                case int numero:
                    return XmlConvert.ToString(numero);
                case long numero:
                    return XmlConvert.ToString(numero);
                case float numero:
                    return XmlConvert.ToString(numero);
                case double numero:
                    return XmlConvert.ToString(numero);
                case decimal numero:
                    return XmlConvert.ToString(numero);
                case DateTime fecha:
                    return XmlConvert.ToString(fecha, XmlDateTimeSerializationMode.RoundtripKind);
                case Guid guid:
                    return guid.ToString("D");
                case IFormattable formateable:
                    return formateable.ToString(null, CultureInfo.InvariantCulture);
                default:
                    return valor.ToString();
            }
        }

        private static object ConvertirTextoASimple(string texto, Type tipoDestino)
        {   // Convierto un texto a un valor simple de un tipo destino, usando XmlConvert y formatos estándar
            Type tipoBase = Nullable.GetUnderlyingType(tipoDestino) ?? tipoDestino;

            if (string.IsNullOrWhiteSpace(texto) && Nullable.GetUnderlyingType(tipoDestino) != null)
            {
                return null;
            }

            if (tipoBase == typeof(string))
                return texto;
            if (tipoBase == typeof(bool))
                return XmlConvert.ToBoolean(texto);
            if (tipoBase == typeof(byte))
                return XmlConvert.ToByte(texto);
            if (tipoBase == typeof(short))
                return XmlConvert.ToInt16(texto);
            if (tipoBase == typeof(int))
                return XmlConvert.ToInt32(texto);
            if (tipoBase == typeof(long))
                return XmlConvert.ToInt64(texto);
            if (tipoBase == typeof(float))
                return XmlConvert.ToSingle(texto);
            if (tipoBase == typeof(double))
                return XmlConvert.ToDouble(texto);
            if (tipoBase == typeof(decimal))
                return XmlConvert.ToDecimal(texto);
            if (tipoBase == typeof(DateTime))
                return XmlConvert.ToDateTime(texto, XmlDateTimeSerializationMode.RoundtripKind);
            if (tipoBase == typeof(Guid))
                return Guid.Parse(texto);
            if (tipoBase.IsEnum)
                return Enum.Parse(tipoBase, texto);

            return Convert.ChangeType(texto, tipoBase, CultureInfo.InvariantCulture);
        }

        private static XElement CrearElementoNulo(string nombreElemento)
        {
            return new XElement(nombreElemento, new XAttribute(AtributoNulo, "true"));
        }

        private static bool EsElementoNulo(XElement elemento)
        {
            return string.Equals(
                (string)elemento.Attribute(AtributoNulo),
                "true",
                StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Obtiene el valor nulo correspondiente a un tipo; null para tipos de referencia o Nullable,
        /// o una instancia por defecto para tipos de valor.
        /// </summary>
        /// <param name="tipo"></param>
        /// <returns></returns>
        private static object ObtenerValorNulo(Type tipo)
        {
            if (!tipo.IsValueType || Nullable.GetUnderlyingType(tipo) != null)
            {
                return null;
            }
            return Activator.CreateInstance(tipo);
        }

        /// <summary>
        /// Intenta reemplazar el archivo XML original con el temporal, manejando posibles bloqueos de archivo con reintentos.
        /// </summary>
        /// <param name="rutaTemporal"></param>
        private void ReemplazarArchivoConReintentos(string rutaTemporal)
        {
            const int intentos = 3;
            for (var intento = 1; intento <= intentos; intento++)
            {
                try
                {
                    if (File.Exists(_rutaArchivo))
                    {
                        File.Replace(rutaTemporal, _rutaArchivo, null, true);
                    }
                    else
                    {
                        File.Move(rutaTemporal, _rutaArchivo);
                    }

                    intento = intentos;
                }
                catch (IOException) when (intento < intentos)
                {   // Espero un tiempo si ocurre algún error de IO
                    Thread.Sleep(60 * intento);
                }
            }
        }
    }
}
