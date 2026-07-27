namespace BE
{
    public class MesaBE
    {
        public const string EstadoLibre = "Libre";
        public const string EstadoOcupada = "Ocupada";

        public int Id { get; set; }
        public int NroMesa { get; set; }
        public int Capacidad { get; set; }
        public string Estado { get; set; }
        public UsuarioBE Mozo { get; set; }
        public string Comentarios { get; set; } = string.Empty;
        public bool Habilitada { get; set; } = true;
        public MesaBE() { }
    }
}
