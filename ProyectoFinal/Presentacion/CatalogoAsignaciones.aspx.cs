using System;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class CatalogoAsignaciones : System.Web.UI.Page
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
            GridView1.DataSource = Asignaciones_CL.ConsultarAsignaciones();
            GridView1.DataBind();
        }

        protected bool LeerFormulario(Cls_Asignacion asignacion)
        {
            int asignacionID;
            if (!int.TryParse(txtAsignacionID.Text, out asignacionID))
            {
                lblMensaje.Text = "Digite el ID de la asignación como número.";
                return false;
            }
            asignacion.AsignacionID = asignacionID;
            int reparacionID;
            if (!int.TryParse(txtReparacionID.Text, out reparacionID))
            {
                lblMensaje.Text = "Digite el ID de la reparación como número.";
                return false;
            }
            asignacion.ReparacionID = reparacionID;
            int tecnicoID;
            if (!int.TryParse(txtTecnicoID.Text, out tecnicoID))
            {
                lblMensaje.Text = "Digite el ID del técnico como número.";
                return false;
            }
            asignacion.TecnicoID = tecnicoID;
            DateTime fechaAsignacion;
            if (!DateTime.TryParse(txtFechaAsignacion.Text, out fechaAsignacion))
            {
                lblMensaje.Text = "Digite la fecha de asignación.";
                return false;
            }
            asignacion.FechaAsignacion = fechaAsignacion;
            return true;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            Cls_Asignacion asignacion = new Cls_Asignacion();
            if (!LeerFormulario(asignacion)) return;

            if (Asignaciones_CL.AgregarAsignacion(asignacion) > 0)
            {
                lblMensaje.Text = "Asignación registrada.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar. Revise que el ID no exista y que los IDs relacionados existan.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            Cls_Asignacion asignacion = new Cls_Asignacion();
            if (!LeerFormulario(asignacion)) return;

            if (Asignaciones_CL.ActualizarAsignacion(asignacion) > 0)
            {
                lblMensaje.Text = "Asignación actualizada.";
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
            if (!int.TryParse(txtAsignacionID.Text, out id))
            {
                lblMensaje.Text = "Digite el ID de la asignación que desea eliminar.";
                return;
            }

            if (Asignaciones_CL.EliminarAsignacion(id) > 0)
            {
                lblMensaje.Text = "Asignación eliminada.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar. Revise que el ID exista y que no se use en otra tabla.";
            }
        }
    }
}
