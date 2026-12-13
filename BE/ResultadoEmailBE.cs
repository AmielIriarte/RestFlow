namespace BE
{
    public class ResultadoEmailBE
    {
        public bool Enviado { get; set; }
        public string Mensaje { get; set; }

        public static ResultadoEmailBE Exito()
        {
            return new ResultadoEmailBE { Enviado = true, Mensaje = "Correo enviado correctamente." };
        }

        public static ResultadoEmailBE NoEnviado(string mensaje)
        {
            return new ResultadoEmailBE { Enviado = false, Mensaje = mensaje };
        }
    }
}
