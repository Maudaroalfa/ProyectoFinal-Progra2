using System;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (Usuarios_CL.ValidarUsuario(txtCorreo.Text, txtClave.Text) == 1)
            {
                Response.Redirect("Menu.aspx");
            }
            else
            {
                lblMensaje.Text = "Usuario o clave incorrectos.";
            }
        }
    }
}
