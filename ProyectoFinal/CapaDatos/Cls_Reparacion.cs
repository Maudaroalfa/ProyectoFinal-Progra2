using System;

namespace ProyectoFinal.CapaDatos
{
    public class Cls_Reparacion
    {
        public int ReparacionID { get; set; }
        public int EquipoID { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; }
    }
}
