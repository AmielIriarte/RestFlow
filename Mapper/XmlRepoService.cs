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
        private static readonly object SyncRoot = new object();
        private static readonly XNamespace XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";
        private static readonly XNamespace XsdNamespace = "http://www.w3.org/2001/XMLSchema";
        private static readonly PropertyInfo PropiedadId = ObtenerPropiedadId();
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
        {
            var dataFolder = DirectoryManager.ObtenerDirRepositorio();

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            _rutaArchivo = Path.Combine(dataFolder, $"{_rutaNombre}.xml");
        }

        public List<T> ObtenerTodos()
        {
            lock (SyncRoot)
            {
                if (!File.Exists(_rutaArchivo))
                    return new List<T>();

                try
                {
                    var documento = XDocument.Load(_rutaArchivo, LoadOptions.None);
                    return documento.Root == null
                        ? new List<T>()
                        : documento.Root.Elements()
                            .Select(elemento => DeserializarObjeto(elemento, typeof(T)) as T)
                            .Where(objeto => objeto != null)
                            .ToList();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al leer la lista de {_rutaNombre}: {ex.Message}", ex);
                }
            }
        }

        public List<T> ObtenerDesdeArchivo(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
                throw new ArgumentException("La ruta del archivo XML es requerida.", nameof(rutaArchivo));

            lock (SyncRoot)
            {
                if (!File.Exists(rutaArchivo))
                    return new List<T>();

                try
                {
                    var documento = XDocument.Load(rutaArchivo, LoadOptions.None);
                    return documento.Root == null
                        ? new List<T>()
                        : documento.Root.Elements()
                            .Select(elemento => DeserializarObjeto(elemento, typeof(T)) as T)
                            .Where(objeto => objeto != null)
                            .ToList();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al leer el archivo {Path.GetFileName(rutaArchivo)}: {ex.Message}", ex);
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
            {
                var lista = ObtenerTodos();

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
                var elemento = lista.FirstOrDefault(x => ObtenerId(x) == id);

                if (elemento == null)
                    throw new Exception($"No se encontró {_rutaNombre} con ID {id}");

                lista.RemoveAll(x => ObtenerId(x) == id);
                GuardarTodos(lista);
            }
        }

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
                throw new InvalidOperationException($"El tipo {typeof(T).Name} debe tener una propiedad publica Id de tipo int.");

            return propiedad;
        }

        private static int ObtenerId(T objeto)
        {
            return (int)(PropiedadId.GetValue(objeto) ?? 0);
        }

        private static int ObtenerIdDesdeElemento(XElement elemento)
        {
            var elementoId = elemento?.Element("Id");
            if (elementoId == null || string.IsNullOrWhiteSpace(elementoId.Value))
                return 0;

            return int.TryParse(elementoId.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
                ? id
                : 0;
        }

        private static void AsignarId(T objeto, int id)
        {
            PropiedadId.SetValue(objeto, id);
        }

        private static XElement SerializarObjeto(object objeto, string nombreElemento, ISet<object> rutaObjetos)
        {
            if (objeto == null)
                return CrearElementoNulo(nombreElemento);

            var tipo = objeto.GetType();
            if (EsTipoSimple(tipo))
                return new XElement(nombreElemento, ConvertirSimpleATexto(objeto));

            if (rutaObjetos.Contains(objeto))
                return CrearElementoNulo(nombreElemento);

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

        private static XElement SerializarPropiedad(PropertyInfo propiedad, object valor, ISet<object> rutaObjetos)
        {
            var nombreElemento = ObtenerNombreElementoPropiedad(propiedad, valor);

            if (valor == null)
                return CrearElementoNulo(nombreElemento);

            if (EsColeccion(propiedad.PropertyType))
            {
                var contenedor = new XElement(propiedad.Name);
                foreach (var item in (IEnumerable)valor)
                {
                    if (item == null)
                        continue;

                    contenedor.Add(SerializarObjeto(
                        item,
                        ObtenerNombreElemento(item.GetType()),
                        rutaObjetos));
                }

                return contenedor;
            }

            return EsTipoSimple(propiedad.PropertyType)
                ? new XElement(nombreElemento, ConvertirSimpleATexto(valor))
                : SerializarObjeto(valor, nombreElemento, rutaObjetos);
        }

        private static object DeserializarObjeto(XElement elemento, Type tipoEsperado)
        {
            if (EsElementoNulo(elemento))
                return ObtenerValorNulo(tipoEsperado);

            var tipoReal = ResolverTipoElemento(elemento.Name.LocalName, tipoEsperado) ?? tipoEsperado;
            if (EsTipoSimple(tipoReal))
                return ConvertirTextoASimple(elemento.Value, tipoReal);

            if (tipoReal.IsAbstract || tipoReal.IsInterface)
                throw new InvalidOperationException($"No se puede instanciar el tipo abstracto o interfaz {tipoReal.Name}.");

            var objeto = Activator.CreateInstance(tipoReal, true);
            foreach (var propiedad in ObtenerPropiedadesPersistibles(tipoReal))
            {
                var elementoPropiedad = BuscarElementoPropiedad(elemento, propiedad);
                if (elementoPropiedad == null)
                    continue;

                var valor = DeserializarPropiedad(elementoPropiedad, propiedad.PropertyType);
                propiedad.SetValue(objeto, valor);
            }

            return objeto;
        }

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

        private static IEnumerable<PropertyInfo> ObtenerPropiedadesPersistibles(Type tipo)
        {
            return tipo.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanRead
                    && p.CanWrite
                    && p.GetIndexParameters().Length == 0
                    && !TieneXmlIgnore(p));
        }

        private static bool TieneXmlIgnore(PropertyInfo propiedad)
        {
            return propiedad.GetCustomAttributes(false)
                .Any(a => a.GetType().FullName == "System.Xml.Serialization.XmlIgnoreAttribute");
        }

        private static string ObtenerNombreElementoPropiedad(PropertyInfo propiedad, object valor)
        {
            if (valor == null)
                return propiedad.Name;

            var tipoValor = valor.GetType();
            return propiedad.PropertyType.IsAbstract || propiedad.PropertyType.IsInterface
                ? ObtenerNombreElemento(tipoValor)
                : propiedad.Name;
        }

        private static string ObtenerNombreElemento(Type tipo)
        {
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
        {
            var nombreTipo = AliasTipoPorElemento.TryGetValue(nombreElemento, out var alias)
                ? alias
                : nombreElemento;

            if (tipoEsperado.Name == nombreTipo)
                return tipoEsperado;

            var tipo = BuscarTipoCargado(nombreTipo, tipoEsperado);
            return tipo != null && tipoEsperado.IsAssignableFrom(tipo)
                ? tipo
                : null;
        }

        private static Type BuscarTipoCargado(string nombreTipo, Type tipoEsperado)
        {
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

                var tipo = tipos.FirstOrDefault(t =>
                    string.Equals(t.Name, nombreTipo, StringComparison.Ordinal)
                    && tipoEsperado.IsAssignableFrom(t));

                if (tipo != null)
                    return tipo;
            }

            return null;
        }

        private static bool EsColeccion(Type tipo)
        {
            return tipo != typeof(string) && typeof(IEnumerable).IsAssignableFrom(tipo);
        }

        private static Type ObtenerTipoItemColeccion(Type tipoColeccion)
        {
            if (tipoColeccion.IsArray)
                return tipoColeccion.GetElementType();

            return tipoColeccion.GetGenericArguments().FirstOrDefault() ?? typeof(object);
        }

        private static IList CrearLista(Type tipoColeccion, Type tipoItem)
        {
            if (tipoColeccion.IsInterface || tipoColeccion.IsAbstract)
                return (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(tipoItem));

            return (IList)Activator.CreateInstance(tipoColeccion);
        }

        private static bool EsTipoSimple(Type tipo)
        {
            var tipoBase = Nullable.GetUnderlyingType(tipo) ?? tipo;
            return tipoBase.IsPrimitive
                || tipoBase.IsEnum
                || tipoBase == typeof(string)
                || tipoBase == typeof(decimal)
                || tipoBase == typeof(DateTime)
                || tipoBase == typeof(Guid);
        }

        private static string ConvertirSimpleATexto(object valor)
        {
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
        {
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
        {
            return new XElement(nombreElemento, new XAttribute(XsiNamespace + "nil", "true"));
        }

        private static bool EsElementoNulo(XElement elemento)
        {
            return string.Equals((string)elemento.Attribute(XsiNamespace + "nil"), "true", StringComparison.OrdinalIgnoreCase);
        }

        private static object ObtenerValorNulo(Type tipo)
        {
            return !tipo.IsValueType || Nullable.GetUnderlyingType(tipo) != null
                ? null
                : Activator.CreateInstance(tipo);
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

        private sealed class ReferenciaComparer : IEqualityComparer<object>
        {
            public static readonly ReferenciaComparer Instancia = new ReferenciaComparer();

            private ReferenciaComparer()
            {
            }

            public new bool Equals(object x, object y)
            {
                return ReferenceEquals(x, y);
            }

            public int GetHashCode(object obj)
            {
                return RuntimeHelpers.GetHashCode(obj);
            }
        }
    }

    /*
    CÓDIGO ANTERIOR CON XmlSerializer, dejado comentado para comparación:

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Xml.Serialization;

    namespace Services
    {
        /// <summary>
        /// Clase genérica para manejar persistencia en XML con operaciones CRUD
        /// </summary>
        public class XmlManager<T> where T : class, new()
        {
            // Variable de sincronización para acceso concurrente a los métodos
            private static readonly object SyncRoot = new object();
            private readonly string _rutaNombre = $"{typeof(T).Name}";
            private readonly string _rutaArchivo;

            // XmlSerializer para serializar y deserializar listas de objetos genéricos
            private readonly XmlSerializer _serializerList = new XmlSerializer(typeof(List<T>),
                new XmlRootAttribute($"{typeof(T).Name}s"));

            public XmlManager()
            {
                string dataFolder = DirectoryManager.getDataDirectory();

                if (!Directory.Exists(dataFolder))
                {
                    Directory.CreateDirectory(dataFolder);
                }

                _rutaArchivo = Path.Combine(dataFolder, $"{_rutaNombre}.xml");
            }

            public List<T> ObtenerTodos()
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

            public T ObtenerPorId(int id)
            {
                return this.ObtenerTodos().FirstOrDefault(x => x.Id == id);
            }

            public void Alta(T objeto)
            {
                if (objeto == null) throw new ArgumentNullException(nameof(objeto));

                lock (SyncRoot)
                {
                    var lista = this.ObtenerTodos();

                    if (objeto.Id == 0)
                    {
                        objeto.Id = lista.Any() ? lista.Max(x => x.Id) + 1 : 1;
                    }

                    lista.Add(objeto);
                    this.GuardarTodos(lista);
                }
            }

            public void Modificacion(T objeto)
            {
                if (objeto == null) throw new ArgumentNullException(nameof(objeto));

                lock (SyncRoot)
                {
                    var lista = ObtenerTodos();
                    var indice = lista.FindIndex(x => x.Id == objeto.Id);

                    if (indice == -1)
                        throw new Exception($"No se encontró {_rutaNombre} con ID {objeto.Id}");

                    lista[indice] = objeto;
                    GuardarTodos(lista);
                }
            }

            public void Baja(int id)
            {
                lock (SyncRoot)
                {
                    var lista = ObtenerTodos();
                    var elemento = lista.FirstOrDefault(x => x.Id == id);

                    if (elemento == null)
                        throw new Exception($"No se encontró {_rutaNombre} con ID {id}");

                    lista.RemoveAll(x => x.Id == elemento.Id);
                    GuardarTodos(lista);
                }
            }

            public void GuardarTodos(List<T> lista)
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
        }
    }
    */
}
