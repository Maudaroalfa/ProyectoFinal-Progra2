using System;
using System.Data;
using System.Data.SqlClient;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.CapaLogica
{
    public class Tecnicos_CL
    {
        public static int AgregarTecnico(Cls_Tecnico tecnico)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_AgregarTecnico", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TecnicoID", tecnico.TecnicoID);
                    cmd.Parameters.AddWithValue("@Nombre", tecnico.Nombre);
                    cmd.Parameters.AddWithValue("@Especialidad", tecnico.Especialidad);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int ActualizarTecnico(Cls_Tecnico tecnico)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ActualizarTecnico", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TecnicoID", tecnico.TecnicoID);
                    cmd.Parameters.AddWithValue("@Nombre", tecnico.Nombre);
                    cmd.Parameters.AddWithValue("@Especialidad", tecnico.Especialidad);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static int EliminarTecnico(int tecnicoID)
        {
            int retorno = 0;
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_EliminarTecnico", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TecnicoID", tecnicoID);

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                retorno = 0;
            }
            return retorno;
        }

        public static DataTable ConsultarTecnicos()
        {
            DataTable tabla = new DataTable();
            try
            {
                using (SqlConnection conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ConsultarTecnicos", conn);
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
