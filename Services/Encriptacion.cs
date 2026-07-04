using System;
using System.Security.Cryptography;
using System.Text;

namespace Services
{
    /// <summary>
    /// Gestor de encriptación reversible para contraseñas y datos sensibles.
    /// Utiliza AES con IV aleatorio y HMAC para validar integridad.
    /// </summary>
    public static class Encriptacion
    {
        private const string PrefijoFormatoActual = "RF2:";
        private const int TamanioIv = 16;
        private const int TamanioHash = 32;
        private static readonly byte[] ClaveCifrado = DerivarClave("RestFlow|Cifrado|2026");
        private static readonly byte[] ClaveIntegridad = DerivarClave("RestFlow|Integridad|2026");

        /// <summary>
        /// Encripta una cadena de texto usando AES.
        /// </summary>
        /// <param name="texto">Texto a encriptar</param>
        /// <returns>Texto encriptado en Base64</returns>
        public static string Encriptar(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return string.Empty;

            try
            {
                using (var aes = Aes.Create())
                {
                    aes.Key = ClaveCifrado;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;
                    aes.GenerateIV();

                    byte[] cifrado;
                    using (var encriptador = aes.CreateEncryptor())
                    {
                        var datos = Encoding.UTF8.GetBytes(texto);
                        cifrado = encriptador.TransformFinalBlock(datos, 0, datos.Length);
                    }

                    var contenido = Combinar(aes.IV, cifrado);
                    var hash = CalcularHash(contenido);
                    return PrefijoFormatoActual + Convert.ToBase64String(Combinar(contenido, hash));
                }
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
                if (!EsFormatoActual(textoEncriptado))
                    return DesencriptarFormatoAnterior(textoEncriptado);

                var contenidoCompleto = Convert.FromBase64String(
                    textoEncriptado.Substring(PrefijoFormatoActual.Length));

                if (contenidoCompleto.Length <= TamanioIv + TamanioHash)
                    throw new CryptographicException("El contenido cifrado es inválido.");

                var contenido = Extraer(contenidoCompleto, 0, contenidoCompleto.Length - TamanioHash);
                var hashGuardado = Extraer(contenidoCompleto, contenido.Length, TamanioHash);
                var hashCalculado = CalcularHash(contenido);

                if (!SonIguales(hashGuardado, hashCalculado))
                    throw new CryptographicException("La integridad del contenido cifrado no es válida.");

                var iv = Extraer(contenido, 0, TamanioIv);
                var cifrado = Extraer(contenido, TamanioIv, contenido.Length - TamanioIv);

                using (var aes = Aes.Create())
                {
                    aes.Key = ClaveCifrado;
                    aes.IV = iv;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (var desencriptador = aes.CreateDecryptor())
                    {
                        var datos = desencriptador.TransformFinalBlock(cifrado, 0, cifrado.Length);
                        return Encoding.UTF8.GetString(datos);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al desencriptar el texto.", ex);
            }
        }

        public static bool EsFormatoActual(string textoEncriptado)
        {
            return !string.IsNullOrEmpty(textoEncriptado)
                && textoEncriptado.StartsWith(PrefijoFormatoActual, StringComparison.Ordinal);
        }

        private static string DesencriptarFormatoAnterior(string textoEncriptado)
        {
            var datos = Convert.FromBase64String(textoEncriptado);
            return Encoding.Unicode.GetString(datos);
        }

        private static byte[] DerivarClave(string valor)
        {
            using (var sha256 = SHA256.Create())
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(valor));
        }

        private static byte[] CalcularHash(byte[] contenido)
        {
            using (var hmac = new HMACSHA256(ClaveIntegridad))
                return hmac.ComputeHash(contenido);
        }

        private static byte[] Combinar(byte[] primero, byte[] segundo)
        {
            var resultado = new byte[primero.Length + segundo.Length];
            Buffer.BlockCopy(primero, 0, resultado, 0, primero.Length);
            Buffer.BlockCopy(segundo, 0, resultado, primero.Length, segundo.Length);
            return resultado;
        }

        private static byte[] Extraer(byte[] origen, int inicio, int cantidad)
        {
            var resultado = new byte[cantidad];
            Buffer.BlockCopy(origen, inicio, resultado, 0, cantidad);
            return resultado;
        }

        private static bool SonIguales(byte[] primero, byte[] segundo)
        {
            var diferencia = primero.Length ^ segundo.Length;
            var cantidad = Math.Min(primero.Length, segundo.Length);

            for (var i = 0; i < cantidad; i++)
                diferencia |= primero[i] ^ segundo[i];

            return diferencia == 0;
        }
    }
}

