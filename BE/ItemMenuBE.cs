using System;

namespace BE
{
    public class ItemMenuBE
    {
        public ItemMenuBE() { }

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Tipo { get; set; }
        public float Precio { get; set; }
        public int TiempoPreparacion { get; set; }
        public DescuentoBE Descuento { get; set; }

    }

    public class DescuentoBE
    {
        public DescuentoBE() { }

        public int Id { get; set; }
        public bool Condicion { get; set; }
        public float Valor { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }

    }
}
