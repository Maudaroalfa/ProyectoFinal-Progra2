using System;
using ProyectoFinal.CapaDatos;

namespace ProyectoFinal.Presentacion
{
    public partial class Menu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Cls_Sesion.Nombre))
            {
                Response.Redirect("Login.aspx");
            }
            lblSesion.Text = Cls_Sesion.Nombre;
            lblBienvenida.Text = "Bienvenido, " + Cls_Sesion.Nombre;
        }
    }
}
