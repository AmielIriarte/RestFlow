using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using System.Collections.ObjectModel;
using Services;

namespace Mapper
{
    /// <summary>
    /// Clase genérica para manejar persistencia en XML con operaciones CRUD.
    /// Implementación basada únicamente en System.Xml y System.Xml.Linq para leer/escribir XML.
    /// </summary>
    public class XmlRepoService<T> : IXmlRepoService<T> where T : class, new()
    {
        // Defino una variable de sincronización para que los métodos sean "thread-safe" (múltiples hilos)
        private static readonly object SyncRoot = new object();
        
        // Defino los espacios de nombres XML para manejar elementos nulos y esquemas
        private static readonly XNamespace XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";
        private static readonly XNamespace XsdNamespace = "http://www.w3.org/2001/XMLSchema";

        // Variable que guarda la info de la propiedad "Id" del tipo genérico
        private static readonly PropertyInfo PropiedadId = ObtenerPropiedadId();

        // Dictionary para mapear nombres de elementos XML a tipos de objetos, ya que algunos no coinciden exactamente con los nombres de las clases
        private static readonly IReadOnlyDictionary<string, string> AliasTipoPorElemento =
            new ReadOnlyDictionary<string, string>(
                new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["Permiso"] = "PermisoSimpleBE",
                    ["PermisoSimple"] = "PermisoSimpleBE",
                    ["PermisoSimpleBE"] = "PermisoSimpleBE",
                    ["Rol"] = "RolBE",
                    ["RolBE"] = "RolBE",
                    ["Efectivo"] = "PagoEfectivoBE",
                    ["Tarjeta"] = "PagoTarjetaBE",
                    ["Transferencia"] = "PagoTransferenciaBE"
                });

        private readonly string _rutaNombre = $"{typeof(T).Name}";
        private readonly string _rutaArchivo;

        public XmlRepoService()
        {   // Obtengo el repositorio raíz y lo creo si no existe
            var dataFolder = DirectoryManager.ObtenerDirRepositorio();

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            // Defino la ruta del archivo XML según el nombre del tipo genérico
            _rutaArchivo = Path.Combine(dataFolder, $"{_rutaNombre}.xml");
        }

        public List<T> ObtenerTodos()
        {
            lock (SyncRoot)
            {   // Si no existe el archivo, devuelvo lista vacía
                if (!File.Exists(_rutaArchivo))
                    return new List<T>();

                try
                {
                    var documento = XDocument.Load(_rutaArchivo, LoadOptions.None);
                    if (documento.Root == null)
                        return new List<T>();
                    else
                    {
                        // Si el documento tiene elementos, retorno la lista de elementos deserializados
                        return documento.Root.Elements().Select(
                            elemento => DeserializarObjeto(elemento, typeof(T)) as T).Where(
                            objeto => objeto != null).ToList();
                    }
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
                    return null;

                try
                {
                    var documento = XDocument.Load(_rutaArchivo, LoadOptions.None);
                    var elemento = documento.Root?.Elements()
                        .FirstOrDefault(e => ObtenerIdDesdeElemento(e) == id);

                    return elemento == null
                        ? null
                        : DeserializarObjeto(elemento, typeof(T)) as T;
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
                throw new ArgumentNullException(nameof(objeto));

            lock (SyncRoot)
            {   // Obtengo la lista de objetos
                var lista = ObtenerTodos();

                // Hago que el objeto tenga un Id válido (si no tiene, le asigno uno incremental)
                if (ObtenerId(objeto) == 0)
                    AsignarId(objeto, lista.Any() ? lista.Max(ObtenerId) + 1 : 1);

                lista.Add(objeto);
                GuardarTodos(lista);
            }
        }

        public void Modificacion(T objeto)
        {
            if (objeto == null)
                throw new ArgumentNullException(nameof(objeto));

            lock (SyncRoot)
            {
                var lista = ObtenerTodos();
                var idObjeto = ObtenerId(objeto);

                // Busco el índice del objeto a modificar en la lista
                var indice = lista.FindIndex(x => ObtenerId(x) == idObjeto);
                if (indice == -1)
                    throw new Exception($"No se encontro {_rutaNombre} con ID {idObjeto}");

                lista[indice] = objeto;
                GuardarTodos(lista);
            }
        }

        public void Baja(int id)
        {
            lock (SyncRoot)
            {
                var lista = ObtenerTodos();

                // Busco el objeto a eliminar por su Id
                var elemento = lista.FirstOrDefault(x => ObtenerId(x) == id);
                if (elemento == null)
                    throw new Exception($"No se encontró {_rutaNombre} con ID {id}");

                lista.RemoveAll(x => ObtenerId(x) == id);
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
                throw new ArgumentNullException(nameof(lista));

            lock (SyncRoot)
            {
                var rutaTemporal = Path.Combine(
                    Path.GetDirectoryName(_rutaArchivo) ?? string.Empty,
                    $".{Path.GetFileName(_rutaArchivo)}.{Guid.NewGuid():N}.tmp");

                try
                {
                    var raiz = new XElement(
                        $"{typeof(T).Name}s",
                        new XAttribute(XNamespace.Xmlns + "xsd", XsdNamespace),
                        new XAttribute(XNamespace.Xmlns + "xsi", XsiNamespace));

                    foreach (var objeto in lista)
                    {
                        if (objeto == null)
                            continue;

                        raiz.Add(SerializarObjeto(
                            objeto,
                            ObtenerNombreElemento(objeto.GetType()),
                            new HashSet<object>(ReferenciaComparer.Instancia)));
                    }

                    var documento = new XDocument(new XDeclaration("1.0", "utf-8", null), raiz);
                    var configuracion = new XmlWriterSettings
                    {
                        Indent = true,
                        OmitXmlDeclaration = false
                    };

                    using (var escritor = XmlWriter.Create(rutaTemporal, configuracion))
                        documento.Save(escritor);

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

        /// <summary>
        /// Valido que el tipo genérico tenga una propiedad públic "Id" de tipo Int (legible y escribible)
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private static PropertyInfo ObtenerPropiedadId()
        {
            var propiedad = typeof(T).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public);

            if (propiedad == null || !propiedad.CanRead || !propiedad.CanWrite || propiedad.PropertyType != typeof(int))
            {
                throw new InvalidOperationException($"El tipo {typeof(T).Name} debe tener una propiedad publica Id de tipo int.");
            }

            return propiedad;
        }

        private static int ObtenerId(T objeto)
        {   // Obtengo el valor de la propiedad Id del objeto genérico usando reflexión (si no lo encuentro, devuelvo 0)
            return (int)(PropiedadId.GetValue(objeto) ?? 0);
        }

        private static int ObtenerIdDesdeElemento(XElement elemento)
        {
            var elementoId = elemento?.Element("Id");
            if (elementoId == null || string.IsNullOrWhiteSpace(elementoId.Value))
            {
                return 0;
            }

            return int.TryParse(elementoId.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
                ? id : 0;
        }

        private static void AsignarId(T objeto, int id)
        {   // Seteo el valor de la propiedad Id del objeto genérico usando reflexión
            PropiedadId.SetValue(objeto, id);
        }

        /// <summary>
        /// Serializa un objeto genérico a un elemento XML, manejando tipos simples, colecciones y referencias circulares
        /// </summary>
        /// <param name="objeto"></param>
        /// <param name="nombreElemento"></param>
        /// <param name="rutaObjetos"></param>
        /// <returns></returns>
        private static XElement SerializarObjeto(object objeto, string nombreElemento, ISet<object> rutaObjetos)
        {
            if (objeto == null)
            {
                return CrearElementoNulo(nombreElemento);
            }

            var tipo = objeto.GetType();
            if (EsTipoSimple(tipo))
            {
                return new XElement(nombreElemento, ConvertirSimpleATexto(objeto));
            }

            if (rutaObjetos.Contains(objeto))
            {
                return CrearElementoNulo(nombreElemento);
            }

            rutaObjetos.Add(objeto);

            var elemento = new XElement(nombreElemento);
            foreach (var propiedad in ObtenerPropiedadesPersistibles(tipo))
            {
                var valor = propiedad.GetValue(objeto);
                elemento.Add(SerializarPropiedad(propiedad, valor, rutaObjetos));
            }

            rutaObjetos.Remove(objeto);
            return elemento;
        }

        /// <summary>
        /// Serializa una propiedad de un objeto a un elemento XML, manejando tipos simples, colecciones y referencias circulares
        /// </summary>
        /// <param name="propiedad"></param>
        /// <param name="valor"></param>
        /// <param name="rutaObjetos"></param>
        /// <returns></returns>
        private static XElement SerializarPropiedad(PropertyInfo propiedad, object valor, ISet<object> rutaObjetos)
        {
            var nombreElemento = ObtenerNombreElementoPropiedad(propiedad, valor);

            if (valor == null) return CrearElementoNulo(nombreElemento);

            if (EsColeccion(propiedad.PropertyType))
            {
                var contenedor = new XElement(propiedad.Name);
                foreach (var item in (IEnumerable)valor)
                {
                    if (item == null) continue;

                    contenedor.Add(SerializarObjeto(
                        item,
                        ObtenerNombreElemento(item.GetType()),
                        rutaObjetos));
                }
                return contenedor;
            }

            // Manejo de tipos simples y objetos complejos
            if (EsTipoSimple(propiedad.PropertyType))
            {
                return new XElement(nombreElemento, ConvertirSimpleATexto(valor));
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

            var tipoReal = ResolverTipoElemento(elemento.Name.LocalName, tipoEsperado) ?? tipoEsperado;
            if (EsTipoSimple(tipoReal))
            {
                return ConvertirTextoASimple(elemento.Value, tipoReal);
            }

            if (tipoReal.IsAbstract || tipoReal.IsInterface)
            {
                throw new InvalidOperationException($"No se puede instanciar el tipo abstracto o interfaz {tipoReal.Name}.");
            }

            var objeto = Activator.CreateInstance(tipoReal, true);
            foreach (var propiedad in ObtenerPropiedadesPersistibles(tipoReal))
            {
                var elementoPropiedad = BuscarElementoPropiedad(elemento, propiedad);
                if (elementoPropiedad == null) continue;

                var valor = DeserializarPropiedad(elementoPropiedad, propiedad.PropertyType);
                propiedad.SetValue(objeto, valor);
            }

            return objeto;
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
                return ObtenerValorNulo(tipoPropiedad);

            if (EsColeccion(tipoPropiedad))
            {
                var tipoItem = ObtenerTipoItemColeccion(tipoPropiedad);
                var lista = CrearLista(tipoPropiedad, tipoItem);

                foreach (var itemElemento in elemento.Elements())
                    lista.Add(DeserializarObjeto(itemElemento, tipoItem));

                return lista;
            }

            return EsTipoSimple(tipoPropiedad)
                ? ConvertirTextoASimple(elemento.Value, tipoPropiedad)
                : DeserializarObjeto(elemento, tipoPropiedad);
        }

        /// <summary>
        /// Busca un elemento XML correspondiente a una propiedad de un objeto, considerando nombres de elementos y tipos esperados
        /// </summary>
        /// <param name="elementoPadre"></param>
        /// <param name="propiedad"></param>
        /// <returns></returns>
        private static XElement BuscarElementoPropiedad(XElement elementoPadre, PropertyInfo propiedad)
        {
            var elemento = elementoPadre.Elements()
                .FirstOrDefault(e => string.Equals(e.Name.LocalName, propiedad.Name, StringComparison.Ordinal));

            if (elemento != null)
                return elemento;

            if (!propiedad.PropertyType.IsAbstract && !propiedad.PropertyType.IsInterface)
                return null;

            return elementoPadre.Elements()
                .FirstOrDefault(e =>
                {
                    var tipoElemento = ResolverTipoElemento(e.Name.LocalName, propiedad.PropertyType);
                    return tipoElemento != null && propiedad.PropertyType.IsAssignableFrom(tipoElemento);
                });
        }

        /// <summary>
        /// Obtiene las propiedades de un tipo que son persistibles en XML, es decir, públicas, legibles, escribibles y no marcadas con XmlIgnore
        /// </summary>
        /// <param name="tipo"></param>
        /// <returns></returns>
        private static IEnumerable<PropertyInfo> ObtenerPropiedadesPersistibles(Type tipo)
        {
            return tipo.GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(
                p => p.CanRead && p.CanWrite && p.GetIndexParameters().Length == 0 && !TieneXmlIgnore(p));
        }

        private static bool TieneXmlIgnore(PropertyInfo propiedad)
        {   // Verifico si la propiedad tiene el atributo XmlIgnore para excluirla de la serialización
            return propiedad.GetCustomAttributes(false).Any(
                a => a.GetType().FullName == "System.Xml.Serialization.XmlIgnoreAttribute");
        }

        private static string ObtenerNombreElementoPropiedad(PropertyInfo propiedad, object valor)
        {   // Obtengo el nombre del elemento XML correspondiente a una propiedad, considerando el valor y el tipo de la propiedad
            if (valor == null)
                return propiedad.Name;

            var tipoValor = valor.GetType();
            return propiedad.PropertyType.IsAbstract || propiedad.PropertyType.IsInterface
                ? ObtenerNombreElemento(tipoValor) : propiedad.Name;
        }

        private static string ObtenerNombreElemento(Type tipo)
        {   // Obtengo el nombre del elemento XML correspondiente a un tipo, considerando alias y convenciones de nombres
            if (tipo.Name == "PermisoSimple" || tipo.Name == "PermisoSimpleBE")
                return "Permiso";
            if (tipo.Name == "Rol" || tipo.Name == "RolBE")
                return "Rol";

            switch (tipo.Name)
            {
                case "PagoEfectivoBE":
                    return "Efectivo";
                case "PagoTarjetaBE":
                    return "Tarjeta";
                case "PagoTransferenciaBE":
                    return "Transferencia";
                default:
                    return tipo.Name;
            }
        }

        private static Type ResolverTipoElemento(string nombreElemento, Type tipoEsperado)
        {   // Resuelvo el tipo de un elemento XML a un tipo de objeto, considerando alias y tipos esperados
            var nombreTipo = AliasTipoPorElemento.TryGetValue(nombreElemento, out var alias)
                ? alias
                : nombreElemento;

            if (tipoEsperado.Name == nombreTipo)
                return tipoEsperado;

            var tipo = BuscarTipoCargado(nombreTipo, tipoEsperado);
            return tipo != null && tipoEsperado.IsAssignableFrom(tipo) ? tipo : null;
        }

        private static Type BuscarTipoCargado(string nombreTipo, Type tipoEsperado)
        {   // Busco el tipo en los ensamblados cargados en el dominio de la aplicación, considerando el nombre y el tipo esperado
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] tipos;
                try
                {
                    tipos = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    tipos = ex.Types.Where(t => t != null).ToArray();
                }

                var tipo = tipos.FirstOrDefault(
                    t => string.Equals(t.Name, nombreTipo, StringComparison.Ordinal)
                    && tipoEsperado.IsAssignableFrom(t));

                if (tipo != null) return tipo;
            }

            return null;
        }

        private static bool EsColeccion(Type tipo)
        {   // Verifico si el tipo es una colección, es decir, implementa IEnumerable y no es string
            return tipo != typeof(string) && typeof(IEnumerable).IsAssignableFrom(tipo);
        }

        private static Type ObtenerTipoItemColeccion(Type tipoColeccion)
        {   // Obtengo el tipo de los elementos de una colección, ya sea un array o un tipo genérico
            if (tipoColeccion.IsArray) return tipoColeccion.GetElementType();

            return tipoColeccion.GetGenericArguments().FirstOrDefault() ?? typeof(object);
        }

        private static IList CrearLista(Type tipoColeccion, Type tipoItem)
        {   // Creo una instancia de lista para una colección, ya sea una lista genérica o un tipo concreto
            if (tipoColeccion.IsInterface || tipoColeccion.IsAbstract)
                return (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(tipoItem));

            return (IList)Activator.CreateInstance(tipoColeccion);
        }

        private static bool EsTipoSimple(Type tipo)
        {   // Verifico si el tipo es un tipo simple, es decir, primitivo, enum, string, decimal, DateTime o Guid
            var tipoBase = Nullable.GetUnderlyingType(tipo) ?? tipo;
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
            var tipoBase = Nullable.GetUnderlyingType(tipoDestino) ?? tipoDestino;

            if (string.IsNullOrWhiteSpace(texto) && Nullable.GetUnderlyingType(tipoDestino) != null)
                return null;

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
        {   // Creo un elemento XML que representa un valor nulo, usando el atributo xsi:nil="true"
            return new XElement(nombreElemento, new XAttribute(XsiNamespace + "nil", "true"));
        }

        private static bool EsElementoNulo(XElement elemento)
        {   // Verifico si un elemento XML representa un valor nulo, comprobando el atributo xsi:nil="true"
            return string.Equals((string)elemento.Attribute(XsiNamespace + "nil"), "true", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Obtiene el valor nulo correspondiente a un tipo; null para tipos de referencia o Nullable,
        /// o una instancia por defecto para tipos de valor.
        /// </summary>
        /// <param name="tipo"></param>
        /// <returns></returns>
        private static object ObtenerValorNulo(Type tipo)
        {
            return !tipo.IsValueType || Nullable.GetUnderlyingType(tipo) != null ? null : Activator.CreateInstance(tipo);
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
                        File.Replace(rutaTemporal, _rutaArchivo, null, true);
                    else
                        File.Move(rutaTemporal, _rutaArchivo);

                    return;
                }
                catch (IOException) when (intento < intentos)
                {   // Espero un tiempo si ocurre algún error de IO
                    Thread.Sleep(60 * intento);
                }
            }
        }

        /// <summary>
        /// Clase "IEqualityComparer" de referencias para evitar serializar objetos duplicados o circulares.
        /// </summary>
        private sealed class ReferenciaComparer : IEqualityComparer<object>
        {
            public static readonly ReferenciaComparer Instancia = new ReferenciaComparer();

            private ReferenciaComparer() { }

            /// <summary>
            /// Compara dos objetos por referencia, devolviendo true si son la misma instancia.
            /// </summary>
            /// <param name="x"></param>
            /// <param name="y"></param>
            /// <returns></returns>
            public new bool Equals(object x, object y)
            {
                return ReferenceEquals(x, y);
            }

            /// <summary>
            /// Obtiene un código hash basado en la referencia del objeto, usando "RuntimeHelpers.GetHashCode"
            /// </summary>
            /// <param name="obj"></param>
            /// <returns></returns>
            public int GetHashCode(object obj)
            {
                return RuntimeHelpers.GetHashCode(obj);
            }
        }
    }
}
