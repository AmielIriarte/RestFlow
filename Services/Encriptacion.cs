using System;
using System.Security.Cryptography;
using System.Text;

namespace Services
{
    /// <summary>
    /// Gestiona la encriptacion reversible de credenciales.
    /// Usa TripleDES con un prefijo propio para identificar el formato almacenado.
    /// </summary>
    public static class Encriptacion
    {
        private const string PrefijoFormatoActual = "RF3:";
        private const string ClaveTripleDesBase = "criptosegurarestflow";

        private static readonly byte[] ClaveTripleDes = DerivarClaveTripleDes();

        public static string Encriptar(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return string.Empty;

            try
            {
                var datos = Encoding.UTF8.GetBytes(texto);
                var cifrado = ConvertirTripleDes(datos, true);
                return PrefijoFormatoActual + Convert.ToBase64String(cifrado);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al encriptar el texto.", ex);
            }
        }

        public static string Desencriptar(string textoEncriptado)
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

        public static bool TieneFormatoTripleDes(string textoEncriptado)
        {
            return !string.IsNullOrEmpty(textoEncriptado)
                && textoEncriptado.StartsWith(PrefijoFormatoActual, StringComparison.Ordinal);
        }

        private static string DesencriptarTripleDes(string contenidoBase64)
        {
            var datos = Convert.FromBase64String(contenidoBase64);
            var texto = ConvertirTripleDes(datos, false);
            return Encoding.UTF8.GetString(texto);
        }

        /// <summary>
        /// Aplica la transformación de TripleDES a los datos, para encriptar/desencriptar.
        /// </summary>
        /// <param name="datos"></param>
        /// <param name="encriptar"></param>
        /// <returns></returns>
        private static byte[] ConvertirTripleDes(byte[] datos, bool encriptar)
        {
            using (var tripleDes = TripleDES.Create())
            {
                tripleDes.Key = ClaveTripleDes;
                tripleDes.Mode = CipherMode.ECB;
                tripleDes.Padding = PaddingMode.PKCS7;

                // Si encriptar = true, devuelvo un transformador de encriptación; caso contrario, de desencriptación.
                using (var transformador = encriptar
                    ? tripleDes.CreateEncryptor()
                    : tripleDes.CreateDecryptor())
                {
                    // Transformo los datos y devuelvo el resultado.
                    return transformador.TransformFinalBlock(datos, 0, datos.Length);
                }
            }
        }

        /// <summary>
        /// Deriva una clave de 24 bytes a partir de la constante ClaveTripleDesBase usando MD5.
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
