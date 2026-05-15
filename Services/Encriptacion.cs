using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Services
{
    /// <summary>
    /// Gestor de encriptación reversible para contraseñas y datos sensibles.
    /// Utiliza Triple DES (3DES) con una clave fija para encriptación y desencriptación.
    /// </summary>
    public static class Encriptacion
    {
        // Clave de encriptación (24 bytes para Triple DES)
        // En producción, esta debería venir de un archivo de configuración
        private static readonly byte[] Clave = Encoding.UTF8.GetBytes("RestFlow2026SecureKeyForTripleDES12");

        // Vector de inicialización (8 bytes para Triple DES)
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("RestFlowIV");

        /// <summary>
        /// Encripta una cadena de texto usando Triple DES.
        /// </summary>
        /// <param name="textoPlano">Texto a encriptar</param>
        /// <returns>Texto encriptado en Base64</returns>
        public static string Encriptar(string textoPlano)
        {
            if (string.IsNullOrEmpty(textoPlano))
                return string.Empty;

            try
            {
                using (TripleDESCryptoServiceProvider tripleDesProvider = new TripleDESCryptoServiceProvider())
                {
                    tripleDesProvider.Mode = CipherMode.CBC;
                    tripleDesProvider.Padding = PaddingMode.PKCS7;

                    using (ICryptoTransform encryptor = tripleDesProvider.CreateEncryptor(Clave, IV))
                    {
                        byte[] textoBytes = Encoding.UTF8.GetBytes(textoPlano);
                        byte[] textoEncriptado = encryptor.TransformFinalBlock(textoBytes, 0, textoBytes.Length);
                        return Convert.ToBase64String(textoEncriptado);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al encriptar el texto.", ex);
            }
        }

        /// <summary>
        /// Desencripta una cadena de texto previamente encriptada con Triple DES.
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
                    tripleDesProvider.Mode = CipherMode.CBC;
                    tripleDesProvider.Padding = PaddingMode.PKCS7;

                    using (ICryptoTransform decryptor = tripleDesProvider.CreateDecryptor(Clave, IV))
                    {
                        byte[] textoEncriptadoBytes = Convert.FromBase64String(textoEncriptado);
                        byte[] textoDesencriptado = decryptor.TransformFinalBlock(textoEncriptadoBytes, 0, textoEncriptadoBytes.Length);
                        return Encoding.UTF8.GetString(textoDesencriptado);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al desencriptar el texto.", ex);
            }
        }
    }
}
