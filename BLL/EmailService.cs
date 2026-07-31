using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using BE;
using Services;

namespace BLL
{
    public class EmailService : IEmailService
    {
        /// <summary>
        /// Envía un correo electrónico al destinatario especificado con el asunto y cuerpo proporcionados
        /// </summary>
        /// <param name="destinatario"></param>
        /// <param name="asunto"></param>
        /// <param name="cuerpo"></param>
        /// <returns></returns>
        public ResultadoEmailBE Enviar(string destinatario, string asunto, string cuerpo)
        {
            if (!ObtenerConfig("CorreoHabilitado", false))
            {
                return ResultadoEmailBE.NoEnviado("El envio de correo esta deshabilitado en App.config.");
            }

            var host = ConfigurationManager.AppSettings["SmtpHost"];
            var remitente = ConfigurationManager.AppSettings["CorreoRemitente"];
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(remitente))
            {
                return ResultadoEmailBE.NoEnviado("Falta configurar SmtpHost o CorreoRemitente.");
            }

            if (!EsDireccionValida(destinatario))
            {
                return ResultadoEmailBE.NoEnviado("El destinatario no posee un correo valido.");
            }

            try
            {   // Crear el mensaje de correo electrónico y el cliente SMTP
                using (var mensaje = new MailMessage())
                using (var cliente = CrearClienteSmtp(host))
                {   // Configurar el remitente, destinatario, asunto y cuerpo del mensaje
                    var nombre = ConfigurationManager.AppSettings["CorreoNombreRemitente"];
                    mensaje.From = string.IsNullOrWhiteSpace(nombre)
                        ? new MailAddress(remitente)
                        : new MailAddress(remitente, nombre);
                    mensaje.To.Add(new MailAddress(destinatario));
                    mensaje.Subject = asunto;
                    mensaje.Body = cuerpo;
                    mensaje.IsBodyHtml = false;
                    // Enviar el correo electrónico
                    cliente.Send(mensaje);
                    return ResultadoEmailBE.Exito();
                }
            }
            catch (Exception ex)
            {
                return ResultadoEmailBE.NoEnviado($"No se pudo enviar el correo: {ex.Message}");
            }
        }

        /// <summary>
        /// Crea un cliente SMTP configurado con los parámetros especificados en App.config y la variable de entorno RESTFLOW_SMTP_PASSWORD
        /// </summary>
        /// <param name="host"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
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
                {
                    throw new InvalidOperationException(
                        "Falta configurar la variable de entorno RESTFLOW_SMTP_PASSWORD.");
                }

                cliente.Credentials = new NetworkCredential(usuario, clave);
            }

            return cliente;
        }

        /// <summary>
        /// Valida si la dirección de correo electrónico proporcionada es válida
        /// </summary>
        /// <param name="direccion"></param>
        /// <returns></returns>
        private static bool EsDireccionValida(string direccion)
        {
            if (string.IsNullOrWhiteSpace(direccion))
            {
                return false;
            }

            try
            {
                return new MailAddress(direccion).Address == direccion.Trim();
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene un valor booleano de la configuración de la aplicación, devolviendo un valor predeterminado si la clave no existe o no se puede convertir a booleano
        /// </summary>
        /// <param name="clave"></param>
        /// <param name="valorPredeterminado"></param>
        /// <returns></returns>
        private static bool ObtenerConfig(string clave, bool valorPredeterminado)
        {
            bool conversion = bool.TryParse(ConfigurationManager.AppSettings[clave], out var valor);
            return conversion ? valor : valorPredeterminado;
        }
    }
}
