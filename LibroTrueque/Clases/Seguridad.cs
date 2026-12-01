using System;
using System.Security.Cryptography;
using System.Text;

namespace LibroTrueque.Clases
{
    /// <summary>
    /// Funciones de seguridad. La contraseña no se guarda tal cual en la base de datos:
    /// se guarda su hash SHA-256, que no se puede revertir.
    /// Para iniciar sesión se calcula el hash de lo que escribió el usuario y se compara.
    /// </summary>
    public static class Seguridad
    {
        public static string HashContrasena(string contrasena)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(contrasena));
                // Se convierte a texto hexadecimal en mayúsculas (64 caracteres),
                // igual que CONVERT(CHAR(64), HASHBYTES('SHA2_256', ...), 2) en SQL Server
                return BitConverter.ToString(bytes).Replace("-", "");
            }
        }
    }
}
