using System;

namespace BE
{
    /// <summary>
    /// Clase que representa un item del menú, incluyendo su nombre, descripción, tipo, precio, tiempo de preparación y descuento relacionado
    /// </summary>
    public class ItemMenuBE
    {
        public ItemMenuBE() { }

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public float Precio { get; set; }
        public int TiempoPreparacion { get; set; }
        public bool Activo { get; set; }
        public DescuentoBE Descuento { get; set; }

    }

    /// <summary>
    /// Clase que representa un descuento aplicado a un item del menú, incluyendo su valor y las fechas de vigencia
    /// </summary>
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
