
namespace Services
{
    // Creo una clase abstracta de ABMC para los objetos que la deban implementar
    public abstract class Ambc<T> : XmlManager<T> where T : class, new()
    {
        //private Type? ObtenerTipoXmlManager(T objeto)
        //{
        //    Type? tipo = objeto.GetType();

        //    while (tipo != null)
        //    {
        //        if (tipo.IsGenericType &&
        //            tipo.GetGenericTypeDefinition() == typeof(XmlManager<>))
        //        {
        //            // Retorno el tipo del parámetro genérico, por ej, 'Cliente'
        //            return tipo.GetGenericArguments()[0];
        //        }
        //        // Continuo iterando con el siguiente tipo en la jerarquìa
        //        tipo = tipo.BaseType;
        //    }
        //    // Si no es el tipo genèrico XmlManager, retorno null
        //    return null;
        //}

        public virtual void Alta(T objeto)
        {
            this.Validar(objeto);
            this.GuardarXml();
        }

        private void GuardarXml()
        {
            // Generame un metodo para guardar un solo objeto generico en xml

        }

        public virtual void Baja(T objeto)
        {
            this.Validar(objeto);
            //this.();
        }
        public abstract void Modificar(T objeto);
        public virtual void Validar(T objeto) { return; } // Método opcional por si la entidad tiene validaciones sobre sus datos
        public virtual void CargaMasiva(List<T> lista)
        {
            foreach (T objeto in lista)
            {
                Validar(objeto);
                Alta(objeto);
            }
        }
        public virtual void EliminarMasivo(List<T> lista)
        {
            foreach (var objeto in lista)
            {
                Validar(objeto);
                Baja(objeto);
            }
        }
        public abstract T ConsultarPorId(int id);
        public abstract int ObtenerUltimoId();
        public abstract List<T> ConsultaRango(T desde, T hasta);
        public abstract List<T> ConsultaTodos();
    }

    // Clase abstracta que define los métodos de ABMC que van a usar las entidades
    // Permito que cada método pueda ser sobrescrito en caso de ser necesario
    //public abstract class AbmcBase<T> : Ambc<T> where T : class, new()
    //{
    //    protected string RutaArchivo { get; }

    //    protected AbmcBase(string rutaArchivo)
    //    {
    //        RutaArchivo = rutaArchivo;
    //    }

    //    public virtual void Alta(T objeto)
    //    {
    //        var lista = ConsultaTodos();
    //        lista.Add(objeto);
    //        GuardarXml(lista);
    //    }

    //    public virtual void Baja(T objeto)
    //    {
    //        var lista = ConsultaTodos();
    //        lista.Remove(objeto);
    //        GuardarXml(lista);
    //    }

    //    public virtual override void Modificar(T objeto)
    //    {
    //        // Modifico al objeto según su Id
    //        var lista = ConsultaTodos();
    //        int indice = lista.FindIndex(x => ObtenerId(x) == ObtenerId(objeto));
    //        if (indice != -1)
    //        {
    //            lista[indice] = objeto;
    //            GuardarXml(lista);
    //        }
    //    }

    //    public virtual T ConsultarPorId(int id)
    //    {
    //        var lista = ConsultaTodos();
    //        return lista.Find(x => ObtenerId(x) == id);
    //    }

    //    public int ObtenerUltimoId()
    //    {
    //        var lista = ConsultaTodos();
    //        int idMin = lista.FindLast(x => x.get);
    //        return lista.Find(x => x == lista.Min());
    //    }

    //    public virtual List<T> ConsultaRango(T desde, T hasta)
    //    {
    //        // Método genérico, podría ser redefinido en clases hijas
    //        return new List<T>(ConsultaTodos());
    //    }

    //    public virtual List<T> ConsultaTodos()
    //    {
    //        // Si el archivo no existe, creo una nueva lista
    //        if (!File.Exists(RutaArchivo))
    //            return new List<T>();

    //        // Deserializo la cadena de texto del xml en la entidad
    //        XmlSerializer serializador = new XmlSerializer(typeof(List<T>));
    //        using (FileStream fs = new FileStream(RutaArchivo, FileMode.Open))
    //        {
    //            using (XmlReader xr = XmlReader.Create(fs))
    //            {
    //                xr.Read();
    //            }
    //            return (List<T>)serializador.Deserialize(fs);
    //        }
    //    }

    //    // 🔸 Métodos protegidos y abstractos
    //    protected abstract int ObtenerId(T objeto);

    //    protected void GuardarXml(List<T> lista)
    //    {
    //        XmlSerializer serializer = new XmlSerializer(typeof(List<T>));
    //        using (FileStream fs = new FileStream(RutaArchivo, FileMode.Create))
    //        {
    //            serializer.Serialize(fs, lista);
    //        }
    //    }
    //}


}
