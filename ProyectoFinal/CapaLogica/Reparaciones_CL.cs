using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class Reparaciones_CL
    {
        public static int AgregarReparacion(Cls_Reparacion reparacion)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_AgregarReparacion", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ReparacionID", reparacion.ReparacionID);
                    cmd.Parameters.AddWithValue("@EquipoID", reparacion.EquipoID);
                    cmd.Parameters.AddWithValue("@FechaSolicitud", reparacion.FechaSolicitud);
                    cmd.Parameters.AddWithValue("@Estado", reparacion.Estado);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarReparacion(Cls_Reparacion reparacion)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ActualizarReparacion", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ReparacionID", reparacion.ReparacionID);
                    cmd.Parameters.AddWithValue("@EquipoID", reparacion.EquipoID);
                    cmd.Parameters.AddWithValue("@FechaSolicitud", reparacion.FechaSolicitud);
                    cmd.Parameters.AddWithValue("@Estado", reparacion.Estado);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarReparacion(int reparacionID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarReparacion", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ReparacionID", reparacionID);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static DataTable ConsultarReparaciones()
        {
            DataTable tabla = new DataTable();
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ConsultarReparaciones", conn);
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
