using Org.BouncyCastle.Crypto.Digests;
using System.Text;

namespace CongressSystem.Utils
{
    public class PasswordUtil
    {

        public static string GenerarContrasenaAleatoria(int longitud = 8)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789@$!%?&";
            var random = new System.Random();
            var resultado = new System.Text.StringBuilder();

            for (int i = 0; i < longitud; i++)
            {
                resultado.Append(caracteres[random.Next(caracteres.Length)]);
            }

            return resultado.ToString();
        }

        public static string ConvertirSHA3_512(string texto)
        {
            var sha3 = new Sha3Digest(512);
            byte[] input = Encoding.UTF8.GetBytes(texto);
            sha3.BlockUpdate(input, 0, input.Length);
            byte[] result = new byte[sha3.GetDigestSize()];
            sha3.DoFinal(result, 0);

            StringBuilder hash = new StringBuilder();
            foreach (byte b in result)
                hash.AppendFormat("{0:X2}", b);

            return hash.ToString();
        }

    }
}
