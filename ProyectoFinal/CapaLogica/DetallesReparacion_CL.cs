using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class DetallesReparacion_CL
    {
        public static int AgregarDetalleReparacion(Cls_DetalleReparacion detalleReparacion)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_AgregarDetalleReparacion", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DetalleID", detalleReparacion.DetalleID);
                    cmd.Parameters.AddWithValue("@ReparacionID", detalleReparacion.ReparacionID);
                    cmd.Parameters.AddWithValue("@Descripcion", detalleReparacion.Descripcion);
                    cmd.Parameters.AddWithValue("@FechaInicio", detalleReparacion.FechaInicio);
                    if (detalleReparacion.FechaFin == null)
                        cmd.Parameters.AddWithValue("@FechaFin", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@FechaFin", detalleReparacion.FechaFin);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarDetalleReparacion(Cls_DetalleReparacion detalleReparacion)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ActualizarDetalleReparacion", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DetalleID", detalleReparacion.DetalleID);
                    cmd.Parameters.AddWithValue("@ReparacionID", detalleReparacion.ReparacionID);
                    cmd.Parameters.AddWithValue("@Descripcion", detalleReparacion.Descripcion);
                    cmd.Parameters.AddWithValue("@FechaInicio", detalleReparacion.FechaInicio);
                    if (detalleReparacion.FechaFin == null)
                        cmd.Parameters.AddWithValue("@FechaFin", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@FechaFin", detalleReparacion.FechaFin);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarDetalleReparacion(int detalleID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarDetalleReparacion", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DetalleID", detalleID);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static DataTable ConsultarDetallesReparacion()
        {
            DataTable tabla = new DataTable();
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ConsultarDetallesReparacion", conn);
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
