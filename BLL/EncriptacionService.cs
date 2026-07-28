using System;
using System.Security.Cryptography;
using System.Text;
using Services;

namespace BLL
{
    /// <summary>
    /// Gestiona la encriptacion reversible de credenciales.
    /// Usa TripleDES con un prefijo propio para identificar el formato almacenado.
    /// </summary>
    public class EncriptacionService : IEncriptacionService
    {
        private const string PrefijoFormatoActual = "RF3:";
        private const string ClaveTripleDesBase = "criptosegurarestflow";
        // Derivo la clave de TripleDES para usar en el cifrado y descifrado
        private static readonly byte[] ClaveTripleDes = DerivarClaveTripleDes();

        public EncriptacionService() { }

        string IEncriptacionService.Encriptar(string texto)
        {
            return Encriptar(texto);
        }

        string IEncriptacionService.Desencriptar(string textoEncriptado)
        {
            return Desencriptar(textoEncriptado);
        }

        bool IEncriptacionService.TieneFormatoTripleDes(string textoEncriptado)
        {
            return TieneFormatoTripleDes(textoEncriptado);
        }

        private string Encriptar(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return string.Empty;

            try
            {
                // Convierto el texto a bytes usando UTF-8
                var datos = Encoding.UTF8.GetBytes(texto);
                // Encripto los datos usando TripleDES
                var cifrado = ConvertirTripleDes(datos, true);
                // Retorno el resultado en Base64 con el prefijo de formato
                return PrefijoFormatoActual + Convert.ToBase64String(cifrado);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al encriptar el texto.", ex);
            }
        }

        private string Desencriptar(string textoEncriptado)
        {
            if (string.IsNullOrEmpty(textoEncriptado))
                return string.Empty;

            try
            {
                var contenidoBase64 = TieneFormatoTripleDes(textoEncriptado)
                    ? textoEncriptado.Substring(PrefijoFormatoActual.Length)
                    : textoEncriptado;

                return DesencriptarTripleDes(contenidoBase64);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al desencriptar el texto.", ex);
            }
        }

        /// <summary>
        /// Valida si el texto encriptado tiene el formato con el prefijo para TripleDES.
        /// </summary>
        /// <param name="textoEncriptado"></param>
        /// <returns></returns>
        private bool TieneFormatoTripleDes(string textoEncriptado)
        {
            return !string.IsNullOrEmpty(textoEncriptado) && textoEncriptado.StartsWith(PrefijoFormatoActual, StringComparison.Ordinal);
        }

        private string DesencriptarTripleDes(string contenidoBase64)
        {
            // Convierto el contenido Base64 a bytes
            var datos = Convert.FromBase64String(contenidoBase64);
            // Desencripto los datos usando TripleDES
            var texto = ConvertirTripleDes(datos, false);
            // Retorno el resultado como string UTF-8
            return Encoding.UTF8.GetString(texto);
        }

        private byte[] ConvertirTripleDes(byte[] datos, bool encriptar)
        {
            // Configuro TripleDES con la clave derivada, modo ECB y padding PKCS7
            using (var tripleDes = TripleDES.Create())
            {
                tripleDes.Key = ClaveTripleDes;
                tripleDes.Mode = CipherMode.ECB;
                tripleDes.Padding = PaddingMode.PKCS7;

                // Creo el transformador de encriptación o desencriptación según corresponda
                using (var transformador = encriptar
                    ? tripleDes.CreateEncryptor()
                    : tripleDes.CreateDecryptor())
                {   // Transformo los datos y devuelvo el resultado
                    return transformador.TransformFinalBlock(datos, 0, datos.Length);
                }
            }
        }

        /// <summary>
        /// Deriva la clave de TripleDES a partir de una base usando MD5 y ajusta a 24 bytes.
        /// </summary>
        /// <returns></returns>
        private static byte[] DerivarClaveTripleDes()
        {
            using (var md5 = MD5.Create())
            {
                var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(ClaveTripleDesBase));
                var clave = new byte[24];
                Buffer.BlockCopy(hash, 0, clave, 0, 16);
                Buffer.BlockCopy(hash, 0, clave, 16, 8);
                return clave;
            }
        }
    }
}
