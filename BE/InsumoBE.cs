namespace BE
{
    public class InsumoBE
    {
        public InsumoBE() { }

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string UnidadMedida { get; set; }
        public float PrecioUnitario { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public string Estado { get; set; }
        public bool Activo { get; set; }
    }

    /// <summary>
    /// Clase que representa el consumo de un insumo en una receta, incluyendo la cantidad usada
    /// </summary>
    public class ConsumoInsumo
    {
        public ConsumoInsumo(InsumoBE insumo, int cantidad)
        {
            Insumo = insumo;
            Cantidad = cantidad;
        }

        public InsumoBE Insumo { get; }
        public int Cantidad { get; }
    }
}
