using System;
using System.Security.Cryptography;
using System.Text;

namespace Services
{
    /// <summary>
    /// Gestiona la encriptacion reversible de credenciales.
    /// El formato actual usa TripleDES con un prefijo propio para permitir migracion transparente.
    /// </summary>
    public static class Encriptacion
    {
        private const string PrefijoFormatoActual = "RF3:";
        private const string PrefijoFormatoAesAnterior = "RF2:";
        private const int TamanioIvAes = 16;
        private const int TamanioHashAes = 32;
        private const string ClaveTripleDesBase = "criptosegurarestflow";

        private static readonly byte[] ClaveTripleDes = DerivarClaveTripleDes();
        private static readonly byte[] ClaveCifradoAesAnterior = DerivarClaveAes("RestFlow|Cifrado|2026");
        private static readonly byte[] ClaveIntegridadAesAnterior = DerivarClaveAes("RestFlow|Integridad|2026");

        public static string Encriptar(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return string.Empty;

            try
            {
                var datos = Encoding.UTF8.GetBytes(texto);
                var cifrado = TransformarTripleDes(datos, true);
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
                if (EsFormatoActual(textoEncriptado))
                    return DesencriptarTripleDes(textoEncriptado.Substring(PrefijoFormatoActual.Length));

                if (EsFormatoAesAnterior(textoEncriptado))
                    return DesencriptarFormatoAesAnterior(textoEncriptado);

                return DesencriptarFormatoLegadoSinPrefijo(textoEncriptado);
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

        private static bool EsFormatoAesAnterior(string textoEncriptado)
        {
            return !string.IsNullOrEmpty(textoEncriptado)
                && textoEncriptado.StartsWith(PrefijoFormatoAesAnterior, StringComparison.Ordinal);
        }

        private static string DesencriptarFormatoLegadoSinPrefijo(string textoEncriptado)
        {
            try
            {
                return DesencriptarTripleDes(textoEncriptado);
            }
            catch (FormatException)
            {
                return DesencriptarBase64Unicode(textoEncriptado);
            }
            catch (CryptographicException)
            {
                return DesencriptarBase64Unicode(textoEncriptado);
            }
        }

        private static string DesencriptarTripleDes(string contenidoBase64)
        {
            var datos = Convert.FromBase64String(contenidoBase64);
            var texto = TransformarTripleDes(datos, false);
            return Encoding.UTF8.GetString(texto);
        }

        private static byte[] TransformarTripleDes(byte[] datos, bool encriptar)
        {
            using (var tripleDes = TripleDES.Create())
            {
                tripleDes.Key = ClaveTripleDes;
                tripleDes.Mode = CipherMode.ECB;
                tripleDes.Padding = PaddingMode.PKCS7;

                using (var transformador = encriptar
                    ? tripleDes.CreateEncryptor()
                    : tripleDes.CreateDecryptor())
                {
                    return transformador.TransformFinalBlock(datos, 0, datos.Length);
                }
            }
        }

        private static string DesencriptarFormatoAesAnterior(string textoEncriptado)
        {
            var contenidoCompleto = Convert.FromBase64String(
                textoEncriptado.Substring(PrefijoFormatoAesAnterior.Length));

            if (contenidoCompleto.Length <= TamanioIvAes + TamanioHashAes)
                throw new CryptographicException("El contenido cifrado es invalido.");

            var contenido = Extraer(contenidoCompleto, 0, contenidoCompleto.Length - TamanioHashAes);
            var hashGuardado = Extraer(contenidoCompleto, contenido.Length, TamanioHashAes);
            var hashCalculado = CalcularHashAesAnterior(contenido);

            if (!SonIguales(hashGuardado, hashCalculado))
                throw new CryptographicException("La integridad del contenido cifrado no es valida.");

            var iv = Extraer(contenido, 0, TamanioIvAes);
            var cifrado = Extraer(contenido, TamanioIvAes, contenido.Length - TamanioIvAes);

            using (var aes = Aes.Create())
            {
                aes.Key = ClaveCifradoAesAnterior;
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

        private static string DesencriptarBase64Unicode(string textoEncriptado)
        {
            var datos = Convert.FromBase64String(textoEncriptado);
            return Encoding.Unicode.GetString(datos);
        }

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

        private static byte[] DerivarClaveAes(string valor)
        {
            using (var sha256 = SHA256.Create())
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(valor));
        }

        private static byte[] CalcularHashAesAnterior(byte[] contenido)
        {
            using (var hmac = new HMACSHA256(ClaveIntegridadAesAnterior))
                return hmac.ComputeHash(contenido);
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
