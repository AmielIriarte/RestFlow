using Services;

namespace BE
{
    public class MesaBE : IIdentificable
    {
        public const string EstadoLibre = "Libre";
        public const string EstadoOcupada = "Ocupada";

        public MesaBE() { }
        public MesaBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            NroMesa = int.Parse(pO[1].ToString());
            Capacidad = int.Parse(pO[2].ToString());
            Estado = pO[3].ToString();
            Comentarios = pO.Length > 4 ? pO[4]?.ToString() : string.Empty;
            Habilitada = pO.Length <= 5 || !bool.TryParse(pO[5]?.ToString(), out var habilitada) || habilitada;
        }
        public MesaBE(int pId, int pNro, int pCapacidad, string pEstado, MozoBE pMozo, string pComentarios = null, bool pHabilitada = true)
        {
            Id = pId;
            NroMesa = pNro;
            Capacidad = pCapacidad;
            Estado = pEstado;
            Mozo = pMozo;
            Comentarios = pComentarios ?? string.Empty;
            Habilitada = pHabilitada;
        }
        public int Id { get; set; }
        public int NroMesa { get; set; }
        public int Capacidad { get; set; }
        public string Estado { get; set; }
        public MozoBE Mozo { get; set; }
        public string Comentarios { get; set; } = string.Empty;
        public bool Habilitada { get; set; } = true;
    }
}
