namespace BE
{
    public class MesaBE
    {   // Estados posibles de una mesa
        public const string EstadoLibre = "Libre";
        public const string EstadoOcupada = "Ocupada";
        public MesaBE() { }

        public int Id { get; set; }
        public int NroMesa { get; set; }
        public int Capacidad { get; set; }
        public string Estado { get; set; }
        public UsuarioBE Mozo { get; set; }
        public string Comentarios { get; set; } = string.Empty;
        public bool Habilitada { get; set; } = true;
    }

    /// <summary>
    /// Representa la disponibilidad de una mesa en un horario específico
    /// </summary>
    public class DisponibilidadMesaBE
    {
        public MesaBE Mesa { get; set; }
        public string Estado { get; set; }
        public string Motivo { get; set; }
        public bool Disponible { get; set; }
    }
}
