using System;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class CatalogoDetallesReparacion : System.Web.UI.Page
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
            GridView1.DataSource = DetallesReparacion_CL.ConsultarDetallesReparacion();
            GridView1.DataBind();
        }

        protected bool LeerFormulario(Cls_DetalleReparacion detalleReparacion)
        {
            int detalleID;
            if (!int.TryParse(txtDetalleID.Text, out detalleID))
            {
                lblMensaje.Text = "Digite el ID del detalle como número.";
                return false;
            }
            detalleReparacion.DetalleID = detalleID;
            int reparacionID;
            if (!int.TryParse(txtReparacionID.Text, out reparacionID))
            {
                lblMensaje.Text = "Digite el ID de la reparación como número.";
                return false;
            }
            detalleReparacion.ReparacionID = reparacionID;
            if (txtDescripcion.Text == "")
            {
                lblMensaje.Text = "El campo descripción es obligatorio.";
                return false;
            }
            detalleReparacion.Descripcion = txtDescripcion.Text;
            DateTime fechaInicio;
            if (!DateTime.TryParse(txtFechaInicio.Text, out fechaInicio))
            {
                lblMensaje.Text = "Digite la fecha de inicio.";
                return false;
            }
            detalleReparacion.FechaInicio = fechaInicio;
            // la fecha de fin puede quedar vacía (reparación sin terminar)
            if (txtFechaFin.Text == "")
            {
                detalleReparacion.FechaFin = null;
            }
            else
            {
                detalleReparacion.FechaFin = DateTime.Parse(txtFechaFin.Text);
            }
            return true;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            Cls_DetalleReparacion detalleReparacion = new Cls_DetalleReparacion();
            if (!LeerFormulario(detalleReparacion)) return;

            if (DetallesReparacion_CL.AgregarDetalleReparacion(detalleReparacion) > 0)
            {
                lblMensaje.Text = "Detalle guardado.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar. Revise que el ID no exista y que los IDs relacionados existan.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            Cls_DetalleReparacion detalleReparacion = new Cls_DetalleReparacion();
            if (!LeerFormulario(detalleReparacion)) return;

            if (DetallesReparacion_CL.ActualizarDetalleReparacion(detalleReparacion) > 0)
            {
                lblMensaje.Text = "Detalle modificado.";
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
            if (!int.TryParse(txtDetalleID.Text, out id))
            {
                lblMensaje.Text = "Digite el ID del detalle que desea eliminar.";
                return;
            }

            if (DetallesReparacion_CL.EliminarDetalleReparacion(id) > 0)
            {
                lblMensaje.Text = "Detalle borrado.";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar. Revise que el ID exista y que no se use en otra tabla.";
            }
        }
    }
}
