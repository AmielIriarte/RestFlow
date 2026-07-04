using System;
using Services;

namespace BE
{
    public class ItemMenuBE : IIdentificable
    {
        public ItemMenuBE() { }

        public ItemMenuBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            Nombre = pO[1].ToString();
            Descripcion = pO[2].ToString();
            Tipo = pO[3].ToString();
            Precio = float.Parse(pO[4].ToString());
            TiempoPreparacion = int.Parse(pO[5].ToString());
        }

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

        public DescuentoBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            Condicion = bool.Parse(pO[1].ToString());
            Valor = float.Parse(pO[2].ToString());
        }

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
