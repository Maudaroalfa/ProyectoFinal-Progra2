using System;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.Presentacion
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Cls_Sesion.Nombre = string.Empty;
            Cls_Sesion.Correo = string.Empty;
            Response.Redirect("Login.aspx");
        }
    }
}
