using BE;

namespace Services
{
    public interface IEmailService
    {
        public ResultadoEmailBE Enviar(string destinatario, string asunto, string cuerpo);
    }
}
