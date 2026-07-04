using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace Security
{
    public static class Encriptar
    {
        private static string Key { get { return "criptosegurarestflow"; } }

        public static string EncriptarClave(string clave)
        {
            try
            {
                byte[] keyArray;
                byte[] ArrayACifrar = UTF8Encoding.UTF8.GetBytes(clave);

                // Uso las clases de encriptación MD5
                using (MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider())
                {
                    // Obtengo 16 bytes de hash
                    byte[] hash = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(Key));

                    // Como TripleDES necesita 24 bytes, acá expando el hash MD5 (16 bytes)
                    // copiando los primeros 8 bytes al final para completar 24 bytes.
                    keyArray = new byte[24];
                    Buffer.BlockCopy(hash, 0, keyArray, 0, 16);
                    Buffer.BlockCopy(hash, 0, keyArray, 16, 8);
                }

                // Uso el algoritmo TripleDES
                using (TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider())
                {
                    tdes.Key = keyArray;
                    tdes.Mode = CipherMode.ECB;
                    tdes.Padding = PaddingMode.PKCS7;
                    ICryptoTransform cTransform = tdes.CreateEncryptor();
                    byte[] ArrayResultado = cTransform.TransformFinalBlock(ArrayACifrar, 0, ArrayACifrar.Length);

                    // Retorno el resultado como una cadena Base64
                    clave = Convert.ToBase64String(ArrayResultado, 0, ArrayResultado.Length);
                }
            }
            catch (Exception ex) { throw new Exception($"Ocurrió un error al intentar encriptar la clave. {ex.Message}"); }

            return clave;
        }

        public static string DesencriptarClave(string claveEnc)
        {
            try
            {
                byte[] keyArray;
                byte[] Array_a_Descifrar = Convert.FromBase64String(claveEnc);

                // Uso el algoritmo MD5
                using (MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider())
                {
                    byte[] hash = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(Key));

                    keyArray = new byte[24];
                    Buffer.BlockCopy(hash, 0, keyArray, 0, 16);
                    Buffer.BlockCopy(hash, 0, keyArray, 16, 8);
                }

                // Uso el algoritmo TripleDES
                using (TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider())
                {
                    tdes.Key = keyArray;
                    tdes.Mode = CipherMode.ECB;
                    tdes.Padding = PaddingMode.PKCS7;

                    ICryptoTransform cTransform = tdes.CreateDecryptor();
                    byte[] resultArray = cTransform.TransformFinalBlock(Array_a_Descifrar, 0, Array_a_Descifrar.Length);

                    claveEnc = UTF8Encoding.UTF8.GetString(resultArray);
                }
            }
            catch (Exception ex) { throw new Exception($"Ocurrió un error al intentar desencriptar la clave. {ex.Message}"); }

            return claveEnc;
        }
    }
}
