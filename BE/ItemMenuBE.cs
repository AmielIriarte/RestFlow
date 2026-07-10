using System;
using Services;

namespace BE
{
    public class ItemMenuBE : IIdentificable
    {
        public ItemMenuBE() { }

        public ItemMenuBE(int pId, string pNombre, string pDesc, string pTipo, float pPrecio, int pTiempo)
        {
            Id = pId;
            Nombre = pNombre;
            Descripcion = pDesc;
            Tipo = pTipo;
            Precio = pPrecio;
            TiempoPreparacion = pTiempo;
        }

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Tipo { get; set; }
        public float Precio { get; set; }
        public int TiempoPreparacion { get; set; }
        public DescuentoBE Descuento { get; set; }

        public override string ToString() => Nombre;
    }

    public class DescuentoBE
    {
        public DescuentoBE() { }

        public DescuentoBE(int pId, bool pCondicion, float pValor)
        {
            Id = pId;
            Condicion = pCondicion;
            Valor = pValor;
        }

        public int Id { get; set; }
        public bool Condicion { get; set; }
        public float Valor { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }

        public bool EstaVigente(DateTime fecha)
        {
            return Condicion
                && Valor > 0
                && (!FechaDesde.HasValue || FechaDesde.Value.Date <= fecha.Date)
                && (!FechaHasta.HasValue || FechaHasta.Value.Date >= fecha.Date);
        }
    }
}
