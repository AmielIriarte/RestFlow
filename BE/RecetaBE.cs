using System.Collections.Generic;
using Services;

namespace BE
{
    public class RecetaBE : IIdentificable
    {
        public int Id { get; set; }
        public ItemMenuBE ItemMenu { get; set; }
        public string NombreItem { get; set; }
        public List<DetalleRecetaBE> Detalles { get; set; } = new List<DetalleRecetaBE>();
    }

    public class DetalleRecetaBE
    {
        public int Id { get; set; }
        public InsumoBE Insumo { get; set; }
        public int Cantidad { get; set; }
    }
}
