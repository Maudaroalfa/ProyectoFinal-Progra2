using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class Usuarios_CL
    {
        public static int AgregarUsuario(Cls_Usuario usuario)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_AgregarUsuario", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UsuarioID", usuario.UsuarioID);
                    cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@CorreoElectronico", usuario.CorreoElectronico);
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                    cmd.Parameters.AddWithValue("@Clave", usuario.Clave);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarUsuario(Cls_Usuario usuario)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ActualizarUsuario", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UsuarioID", usuario.UsuarioID);
                    cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@CorreoElectronico", usuario.CorreoElectronico);
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                    cmd.Parameters.AddWithValue("@Clave", usuario.Clave);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarUsuario(int usuarioID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarUsuario", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UsuarioID", usuarioID);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static DataTable ConsultarUsuarios()
        {
            DataTable tabla = new DataTable();
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ConsultarUsuarios", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    adaptador.Fill(tabla);
                }
            }
            catch (SqlException)
            {
            }
            return tabla;
        }

        // login
        public static int ValidarUsuario(string correo, string clave)
        {
            int resultado = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ValidarUsuario", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CorreoElectronico", correo);
                    cmd.Parameters.AddWithValue("@Clave", clave);

                    SqlDataReader registro = cmd.ExecuteReader();
                    if (registro.Read())
                    {
                        Cls_Sesion.Nombre = registro["Nombre"].ToString();
                        Cls_Sesion.Correo = registro["CorreoElectronico"].ToString();
                        resultado = 1;
                    }
                }
            }
            catch (SqlException)
            {
                resultado = 0;
            }
            return resultado;
        }
    }
}
