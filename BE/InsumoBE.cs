using Services;

namespace BE
{
    public class InsumoBE : IIdentificable
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string UnidadMedida { get; set; }
        public float PrecioUnitario { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public string Estado { get; set; }

        public InsumoBE() { }
        public InsumoBE(int id, string nombre, string unidad, float precio, int stock, int minimo, string estado)
        {
            Id = id; Nombre = nombre; UnidadMedida = unidad; PrecioUnitario = precio;
            StockActual = stock; StockMinimo = minimo; Estado = estado;
        }
    }
}
