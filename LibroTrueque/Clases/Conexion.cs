using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace LibroTrueque.Clases
{
    /// <summary>
    /// Clase de ayuda para hablar con SQL Server usando ADO.NET.
    /// Todas las consultas reciben sus valores como parámetros (SqlParameter),
    /// nunca concatenando texto, para evitar la inyección SQL.
    /// </summary>
    public static class Conexion
    {
        // Lee la cadena de conexión que está en el Web.config
        private static string CadenaConexion
        {
            get { return ConfigurationManager.ConnectionStrings["LibroTrueque"].ConnectionString; }
        }

        /// <summary>
        /// Abre una conexión nueva. Quien la usa debe cerrarla (con using).
        /// </summary>
        public static SqlConnection Abrir()
        {
            SqlConnection con = new SqlConnection(CadenaConexion);
            con.Open();
            return con;
        }

        /// <summary>
        /// Ejecuta un SELECT y devuelve el resultado en un DataTable.
        /// </summary>
        public static DataTable Consultar(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection con = Abrir())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametros);
                DataTable tabla = new DataTable();
                using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                {
                    adaptador.Fill(tabla);
                }
                return tabla;
            }
        }

        /// <summary>
        /// Ejecuta un INSERT, UPDATE o DELETE y devuelve cuántas filas se afectaron.
        /// </summary>
        public static int Ejecutar(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection con = Abrir())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametros);
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Ejecuta una consulta que devuelve un solo valor (por ejemplo un COUNT o un Id).
        /// </summary>
        public static object ValorUnico(string sql, params SqlParameter[] parametros)
        {
            using (SqlConnection con = Abrir())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametros);
                return cmd.ExecuteScalar();
            }
        }
    }
}
