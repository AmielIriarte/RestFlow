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
        public InsumoBE(object[] o)
        {
            Id = int.Parse(o[0].ToString());
            Nombre = o[1]?.ToString();
            UnidadMedida = o[2]?.ToString();
            PrecioUnitario = float.Parse(o[3].ToString());
            StockActual = int.Parse(o[4].ToString());
            StockMinimo = int.Parse(o[5].ToString());
            Estado = o[6]?.ToString();
        }
        public InsumoBE(int id, string nombre, string unidad, float precio, int stock, int minimo, string estado)
        {
            Id = id; Nombre = nombre; UnidadMedida = unidad; PrecioUnitario = precio;
            StockActual = stock; StockMinimo = minimo; Estado = estado;
        }
    }
}
