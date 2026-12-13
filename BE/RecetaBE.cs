using System.Collections.Generic;

namespace BE
{
    /// <summary>
    /// Clase que representa una receta de un item del menú, incluyendo los detalles de los insumos necesarios y sus cantidades
    /// </summary>
    public class RecetaBE
    {
        public int Id { get; set; }
        public ItemMenuBE ItemMenu { get; set; }
        public string NombreItem { get; set; }
        public List<DetalleRecetaBE> Detalles { get; set; } = new List<DetalleRecetaBE>();
        public bool Activo { get; set; }
    }

    /// <summary>
    /// Clase que representa el detalle de una receta, incluyendo el insumo y la cantidad necesaria
    /// </summary>
    public class DetalleRecetaBE
    {
        public int Id { get; set; }
        public InsumoBE Insumo { get; set; }
        public int Cantidad { get; set; }
    }
}
