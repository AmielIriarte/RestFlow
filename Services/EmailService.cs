using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;

namespace Services
{
    public class ResultadoEmail
    {
        public bool Enviado { get; set; }
        public string Mensaje { get; set; }

        public static ResultadoEmail Exito()
        {
            return new ResultadoEmail { Enviado = true, Mensaje = "Correo enviado correctamente." };
        }

        public static ResultadoEmail NoEnviado(string mensaje)
        {
            return new ResultadoEmail { Enviado = false, Mensaje = mensaje };
        }
    }

    public class EmailService
    {
        public ResultadoEmail Enviar(string destinatario, string asunto, string cuerpo)
        {
            if (!ObtenerConfig("CorreoHabilitado", false))
                return ResultadoEmail.NoEnviado("El envío de correo está deshabilitado en App.config.");

            var host = ConfigurationManager.AppSettings["SmtpHost"];
            var remitente = ConfigurationManager.AppSettings["CorreoRemitente"];
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(remitente))
                return ResultadoEmail.NoEnviado("Falta configurar SmtpHost o CorreoRemitente.");

            if (!EsDireccionValida(destinatario))
                return ResultadoEmail.NoEnviado("El destinatario no posee un correo válido.");

            try
            {
                using (var mensaje = new MailMessage())
                using (var cliente = CrearClienteSmtp(host))
                {
                    var nombre = ConfigurationManager.AppSettings["CorreoNombreRemitente"];
                    mensaje.From = string.IsNullOrWhiteSpace(nombre)
                        ? new MailAddress(remitente)
                        : new MailAddress(remitente, nombre);
                    mensaje.To.Add(new MailAddress(destinatario));
                    mensaje.Subject = asunto;
                    mensaje.Body = cuerpo;
                    mensaje.IsBodyHtml = false;

                    cliente.Send(mensaje);
                    return ResultadoEmail.Exito();
                }
            }
            catch (Exception ex)
            {
                return ResultadoEmail.NoEnviado($"No se pudo enviar el correo: {ex.Message}");
            }
        }

        private static SmtpClient CrearClienteSmtp(string host)
        {
            bool conversion = int.TryParse(ConfigurationManager.AppSettings["SmtpPuerto"], out int puerto);
            puerto = conversion ? puerto : 587;

            var usuario = ConfigurationManager.AppSettings["SmtpUsuario"];
            var clave = Environment.GetEnvironmentVariable("RESTFLOW_SMTP_PASSWORD");

            var cliente = new SmtpClient(host, puerto)
            {
                EnableSsl = ObtenerConfig("SmtpSsl", true),
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = string.IsNullOrWhiteSpace(usuario),
                Timeout = 15000
            };

            if (!string.IsNullOrWhiteSpace(usuario))
            {
                if (string.IsNullOrWhiteSpace(clave))
                    throw new InvalidOperationException(
                        "Falta configurar la variable de entorno RESTFLOW_SMTP_PASSWORD.");

                cliente.Credentials = new NetworkCredential(usuario, clave);
            }

            return cliente;
        }

        private static bool EsDireccionValida(string direccion)
        {
            if (string.IsNullOrWhiteSpace(direccion))
                return false;

            try
            {
                return new MailAddress(direccion).Address == direccion.Trim();
            }
            catch
            {
                return false;
            }
        }

        private static bool ObtenerConfig(string clave, bool valorPredeterminado)
        {
            bool conversion = bool.TryParse(ConfigurationManager.AppSettings[clave], out var valor);

            return conversion ? valor : valorPredeterminado;
        }
    }
}
