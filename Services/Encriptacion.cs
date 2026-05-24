using System;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Services
{
    /// <summary>
    /// Gestor de encriptación reversible para contraseñas y datos sensibles.
    /// Utiliza UTF-16 (Unicode).
    /// </summary>
    public static class Encriptacion
    {
        /// <summary>
        /// Encripta una cadena de texto usando UTF-16.
        /// </summary>
        /// <param name="texto">Texto a encriptar</param>
        /// <returns>Texto encriptado en Base64</returns>
        public static string Encriptar(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return string.Empty;

            try
            {
                byte[] encrypted = Encoding.Unicode.GetBytes(texto);
                string result = Convert.ToBase64String(encrypted);
                return result;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al encriptar el texto.", ex);
            }
        }

        /// <summary>
        /// Desencripta una cadena de texto previamente encriptada con UTF-16.
        /// </summary>
        /// <param name="textoEncriptado">Texto encriptado en Base64</param>
        /// <returns>Texto desencriptado en texto plano</returns>
        public static string Desencriptar(string textoEncriptado)
        {
            if (string.IsNullOrEmpty(textoEncriptado))
                return string.Empty;

            try
            {
                using (TripleDESCryptoServiceProvider tripleDesProvider = new TripleDESCryptoServiceProvider())
                {
                    byte[] decrypted = Convert.FromBase64String(textoEncriptado);
                    string result = Encoding.Unicode.GetString(decrypted);
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al desencriptar el texto.", ex);
            }
        }
    }
}
