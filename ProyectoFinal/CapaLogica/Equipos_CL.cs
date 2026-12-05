using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class Equipos_CL
    {
        public static int AgregarEquipo(Cls_Equipo equipo)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_AgregarEquipo", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EquipoID", equipo.EquipoID);
                    cmd.Parameters.AddWithValue("@TipoEquipo", equipo.TipoEquipo);
                    cmd.Parameters.AddWithValue("@Modelo", equipo.Modelo);
                    cmd.Parameters.AddWithValue("@UsuarioID", equipo.UsuarioID);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarEquipo(Cls_Equipo equipo)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ActualizarEquipo", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EquipoID", equipo.EquipoID);
                    cmd.Parameters.AddWithValue("@TipoEquipo", equipo.TipoEquipo);
                    cmd.Parameters.AddWithValue("@Modelo", equipo.Modelo);
                    cmd.Parameters.AddWithValue("@UsuarioID", equipo.UsuarioID);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarEquipo(int equipoID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarEquipo", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EquipoID", equipoID);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static DataTable ConsultarEquipos()
        {
            DataTable tabla = new DataTable();
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ConsultarEquipos", conn);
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
    }
}
