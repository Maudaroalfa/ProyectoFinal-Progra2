using System;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class CatalogoTecnicos : System.Web.UI.Page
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
            GridView1.DataSource = Tecnicos_CL.ConsultarTecnicos();
            GridView1.DataBind();
        }

        protected bool LeerFormulario(Cls_Tecnico tecnico)
        {
            int tecnicoID;
            if (!int.TryParse(txtTecnicoID.Text, out tecnicoID))
            {
                lblMensaje.Text = "Digite el ID del técnico como número.";
                return false;
            }
            tecnico.TecnicoID = tecnicoID;
            if (txtNombre.Text == "")
            {
                lblMensaje.Text = "El campo nombre es obligatorio.";
                return false;
            }
            tecnico.Nombre = txtNombre.Text;
            tecnico.Especialidad = txtEspecialidad.Text;
            return true;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            Cls_Tecnico tecnico = new Cls_Tecnico();
            if (!LeerFormulario(tecnico)) return;

            if (Tecnicos_CL.AgregarTecnico(tecnico) > 0)
            {
                lblMensaje.Text = "Tecnico agregado";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar. Revise que el ID no exista.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            Cls_Tecnico tecnico = new Cls_Tecnico();
            if (!LeerFormulario(tecnico)) return;

            if (Tecnicos_CL.ActualizarTecnico(tecnico) > 0)
            {
                lblMensaje.Text = "Tecnico actualizado";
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
            if (!int.TryParse(txtTecnicoID.Text, out id))
            {
                lblMensaje.Text = "Digite el ID del técnico que desea eliminar.";
                return;
            }

            if (Tecnicos_CL.EliminarTecnico(id) > 0)
            {
                lblMensaje.Text = "Tecnico eliminado";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar. Revise que el ID exista y que no se use en otra tabla.";
            }
        }
    }
}
