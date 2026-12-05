using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class Asignaciones_CL
    {
        public static int AgregarAsignacion(Cls_Asignacion asignacion)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_AgregarAsignacion", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AsignacionID", asignacion.AsignacionID);
                    cmd.Parameters.AddWithValue("@ReparacionID", asignacion.ReparacionID);
                    cmd.Parameters.AddWithValue("@TecnicoID", asignacion.TecnicoID);
                    cmd.Parameters.AddWithValue("@FechaAsignacion", asignacion.FechaAsignacion);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarAsignacion(Cls_Asignacion asignacion)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ActualizarAsignacion", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AsignacionID", asignacion.AsignacionID);
                    cmd.Parameters.AddWithValue("@ReparacionID", asignacion.ReparacionID);
                    cmd.Parameters.AddWithValue("@TecnicoID", asignacion.TecnicoID);
                    cmd.Parameters.AddWithValue("@FechaAsignacion", asignacion.FechaAsignacion);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarAsignacion(int asignacionID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarAsignacion", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AsignacionID", asignacionID);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static DataTable ConsultarAsignaciones()
        {
            DataTable tabla = new DataTable();
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ConsultarAsignaciones", conn);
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
