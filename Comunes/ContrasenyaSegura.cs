using System.Security.Cryptography;
using System.Text;

namespace Gestionar_Almacen_Mejorado.Comunes
{
    public class ContrasenyaSegura()
    {
        public string CrearHashSHA256(string contrasenya)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(contrasenya));
                StringBuilder builder = new StringBuilder();

                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));

                return builder.ToString();
            }
        }
    }
}


