using System;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class CatalogoUsuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Cls_Sesion.Nombre))
            {
                Response.Redirect("Login.aspx");
            }
            lblSesion.Text = Cls_Sesion.Nombre;
            LlenarGrid();
        }

        protected void LlenarGrid()
        {
            GridView1.DataSource = Usuarios_CL.ConsultarUsuarios();
            GridView1.DataBind();
        }

        protected bool LeerFormulario(Cls_Usuario usuario)
        {
            int usuarioID;
            if (!int.TryParse(txtUsuarioID.Text, out usuarioID))
            {
                lblMensaje.Text = "Digite el ID del usuario como número.";
                return false;
            }
            usuario.UsuarioID = usuarioID;
            if (txtNombre.Text == "")
            {
                lblMensaje.Text = "El campo nombre es obligatorio.";
                return false;
            }
            usuario.Nombre = txtNombre.Text;
            if (txtCorreoElectronico.Text == "")
            {
                lblMensaje.Text = "El campo correo electrónico es obligatorio.";
                return false;
            }
            usuario.CorreoElectronico = txtCorreoElectronico.Text;
            usuario.Telefono = txtTelefono.Text;
            if (txtClave.Text == "")
            {
                lblMensaje.Text = "El campo clave es obligatorio.";
                return false;
            }
            usuario.Clave = txtClave.Text;
            return true;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            Cls_Usuario usuario = new Cls_Usuario();
            if (!LeerFormulario(usuario)) return;

            if (Usuarios_CL.AgregarUsuario(usuario) > 0)
            {
                lblMensaje.Text = "Usuario agregado.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar. Revise que el ID no exista.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            Cls_Usuario usuario = new Cls_Usuario();
            if (!LeerFormulario(usuario)) return;

            if (Usuarios_CL.ActualizarUsuario(usuario) > 0)
            {
                lblMensaje.Text = "Usuario actualizado.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo actualizar. Revise que exista ese ID.";
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtUsuarioID.Text, out id))
            {
                lblMensaje.Text = "Digite el ID del usuario que desea eliminar.";
                return;
            }

            if (Usuarios_CL.EliminarUsuario(id) > 0)
            {
                lblMensaje.Text = "Usuario eliminado.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar. Revise que el ID exista y que no se use en otra tabla.";
            }
        }
    }
}
