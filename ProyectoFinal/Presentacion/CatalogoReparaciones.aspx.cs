using System;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class CatalogoReparaciones : System.Web.UI.Page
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
            GridView1.DataSource = Reparaciones_CL.ConsultarReparaciones();
            GridView1.DataBind();
        }

        protected bool LeerFormulario(Cls_Reparacion reparacion)
        {
            int reparacionID;
            if (!int.TryParse(txtReparacionID.Text, out reparacionID))
            {
                lblMensaje.Text = "Digite el ID de la reparación como número.";
                return false;
            }
            reparacion.ReparacionID = reparacionID;
            int equipoID;
            if (!int.TryParse(txtEquipoID.Text, out equipoID))
            {
                lblMensaje.Text = "Digite el ID del equipo como número.";
                return false;
            }
            reparacion.EquipoID = equipoID;
            DateTime fechaSolicitud;
            if (!DateTime.TryParse(txtFechaSolicitud.Text, out fechaSolicitud))
            {
                lblMensaje.Text = "Digite la fecha de solicitud.";
                return false;
            }
            reparacion.FechaSolicitud = fechaSolicitud;
            if (txtEstado.Text == "")
            {
                lblMensaje.Text = "El campo estado es obligatorio.";
                return false;
            }
            reparacion.Estado = txtEstado.Text;
            return true;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            Cls_Reparacion reparacion = new Cls_Reparacion();
            if (!LeerFormulario(reparacion)) return;

            if (Reparaciones_CL.AgregarReparacion(reparacion) > 0)
            {
                lblMensaje.Text = "Se agregó la reparación";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar. Revise que el ID no exista y que los IDs relacionados existan.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            Cls_Reparacion reparacion = new Cls_Reparacion();
            if (!LeerFormulario(reparacion)) return;

            if (Reparaciones_CL.ActualizarReparacion(reparacion) > 0)
            {
                lblMensaje.Text = "Se actualizó la reparación";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo actualizar. Revise que exista ese ID y que los IDs relacionados existan.";
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtReparacionID.Text, out id))
            {
                lblMensaje.Text = "Digite el ID de la reparación que desea eliminar.";
                return;
            }

            if (Reparaciones_CL.EliminarReparacion(id) > 0)
            {
                lblMensaje.Text = "Se eliminó la reparación";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar. Revise que el ID exista y que no se use en otra tabla.";
            }
        }
    }
}
