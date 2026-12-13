using System;
using System.Xml.Serialization;

namespace BE
{
    /// <summary>
    /// Clase que representa a los clientes del restaurante
    /// </summary>
    public class ClienteBE : PersonaBE
    {
        public ClienteBE() { }

        public string Email { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public HistorialClienteBE Historial { get; set; } = new HistorialClienteBE();

        // Clase con la información de las preferencias, particularidades e interacciones que tuvo cada cliente en el restaurante
        public class HistorialClienteBE
        {
            public HistorialClienteBE() { }

            public string Preferencias { get; set; }
            public string Comentarios { get; set; }
            public int FrecuenciaVisitas { get; set; }
            public int ReservasRegistradas { get; set; }
            public int ReservasCanceladas { get; set; }
            public int PedidosRealizados { get; set; }
            public int FacturasEmitidas { get; set; }
            public string MesaFavorita { get; set; }
            public string PlatoMasConsumido { get; set; }
            public DateTime? UltimaVisita { get; set; }
        }

        // Atributo de solo lectura (usado para visualizar esta información directamente)
        [XmlIgnore]
        public string NombreEmail
        { 
            get {
                string leyenda;
                if (string.IsNullOrWhiteSpace(this.Email))
                {
                    leyenda = Nombre;
                }
                else
                {
                    leyenda = $"{Nombre} | {Email}";
                }
                return leyenda;
            }
        }
    }
}
