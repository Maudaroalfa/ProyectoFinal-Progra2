using System.Configuration;
using System.Data.SqlClient;

namespace ProyectoFinal.CapaLogica
{
    public class DBconn
    {
        public static SqlConnection obtenerConexion()
        {
            string s = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            SqlConnection conexion = new SqlConnection(s);
            conexion.Open();
            return conexion;
        }
    }
}
