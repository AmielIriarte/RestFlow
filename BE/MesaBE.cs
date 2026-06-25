using Services;

namespace BE
{
    public class MesaBE : IIdentificable
    {
        public const string EstadoLibre = "Libre";
        public const string EstadoOcupada = "Ocupada";
        public const string EstadoReservada = "Reservada";

        public MesaBE() { }
        public MesaBE(object[] pO)
        {
            Id = int.Parse(pO[0].ToString());
            NroMesa = int.Parse(pO[1].ToString());
            Capacidad = int.Parse(pO[2].ToString());
            Estado = pO[3].ToString();
        }
        public MesaBE(int pId, int pNro, int pCapacidad, string pEstado, BEMozo pMozo)
        {
            Id = pId;
            NroMesa = pNro;
            Capacidad = pCapacidad;
            Estado = pEstado;
            Mozo = pMozo;
        }
        public int Id { get; set; }
        public int NroMesa { get; set; }
        public int Capacidad { get; set; }
        public string Estado { get; set; }
        public BEMozo Mozo { get; set; }
    }
}
