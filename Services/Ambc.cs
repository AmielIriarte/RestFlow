
//namespace Services
//{
//    // Creo una clase abstracta de ABMC para los objetos que la deban implementar ()
//    public abstract class Ambc<T> where T : class, IIdentificable, new()
//    {
//        public virtual void Alta(T objeto)
//        {
//            this.Validar(objeto);
//            //XmlManager<T>.Guardar(objeto);
//        }

//        public virtual void Baja(T objeto)
//        {
//            this.Validar(objeto);
//            //this.();
//        }
//        public abstract void Modificar(T objeto);
//        // Método opcional por si la entidad tiene validaciones sobre sus datos
//        public virtual void Validar(T objeto) { return; }
//        public virtual void CargaMasiva(List<T> lista)
//        {
//            foreach (T objeto in lista)
//            {
//                Validar(objeto);
//                Alta(objeto);
//            }
//        }
//        public virtual void EliminarMasivo(List<T> lista)
//        {
//            foreach (var objeto in lista)
//            {
//                Validar(objeto);
//                Baja(objeto);
//            }
//        }
//        public virtual T? ConsultarPorId(int id)
//        {
//            var _lista = XmlManager<T>.LeerLista();
//            return _lista.Find(x => x.Id == id);
//        }
//        public virtual int ObtenerUltimoId()
//        {
//            var _lista = XmlManager<T>.LeerLista();
//            return _lista.Count > 0 ? _lista.Max(x => x.Id) : 0;

//        }
//        //public abstract List<T> ConsultaRango(T desde, T hasta);
//        public virtual List<T> ConsultaTodos()
//        {
//            return XmlManager<T>.LeerLista();
//        }
//    }
//}

