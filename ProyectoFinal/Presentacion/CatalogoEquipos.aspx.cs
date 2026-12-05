using System;
using ProyectoFinal.CapaDatos;
using ProyectoFinal.CapaLogica;

namespace ProyectoFinal.Presentacion
{
    public partial class CatalogoEquipos : System.Web.UI.Page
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
            GridView1.DataSource = Equipos_CL.ConsultarEquipos();
            GridView1.DataBind();
        }

        protected bool LeerFormulario(Cls_Equipo equipo)
        {
            int equipoID;
            if (!int.TryParse(txtEquipoID.Text, out equipoID))
            {
                lblMensaje.Text = "Digite el ID del equipo como número.";
                return false;
            }
            equipo.EquipoID = equipoID;
            if (txtTipoEquipo.Text == "")
            {
                lblMensaje.Text = "El campo tipo de equipo es obligatorio.";
                return false;
            }
            equipo.TipoEquipo = txtTipoEquipo.Text;
            equipo.Modelo = txtModelo.Text;
            int usuarioID;
            if (!int.TryParse(txtUsuarioID.Text, out usuarioID))
            {
                lblMensaje.Text = "Digite el ID del usuario dueño como número.";
                return false;
            }
            equipo.UsuarioID = usuarioID;
            return true;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            Cls_Equipo equipo = new Cls_Equipo();
            if (!LeerFormulario(equipo)) return;

            if (Equipos_CL.AgregarEquipo(equipo) > 0)
            {
                lblMensaje.Text = "Equipo agregado correctamente";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo agregar. Revise que el ID no exista y que los IDs relacionados existan.";
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            Cls_Equipo equipo = new Cls_Equipo();
            if (!LeerFormulario(equipo)) return;

            if (Equipos_CL.ActualizarEquipo(equipo) > 0)
            {
                lblMensaje.Text = "Equipo actualizado correctamente";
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
            if (!int.TryParse(txtEquipoID.Text, out id))
            {
                lblMensaje.Text = "Digite el ID del equipo que desea eliminar.";
                return;
            }

            if (Equipos_CL.EliminarEquipo(id) > 0)
            {
                lblMensaje.Text = "Equipo eliminado correctamente";
                LlenarGrid();
            }
            else
            {
                lblMensaje.Text = "No se pudo eliminar. Revise que el ID exista y que no se use en otra tabla.";
            }
        }
    }
}
