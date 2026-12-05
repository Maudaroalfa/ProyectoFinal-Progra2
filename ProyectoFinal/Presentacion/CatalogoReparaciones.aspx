<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CatalogoReparaciones.aspx.cs" Inherits="ProyectoFinal.Presentacion.CatalogoReparaciones" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Reparaciones</title>
    <link rel="stylesheet" type="text/css" href="../css/Estilo.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="barra">
            <ul>
                <li><a href="Menu.aspx">Inicio</a></li>
                <li><a href="CatalogoUsuarios.aspx">Usuarios</a></li>
                <li><a href="CatalogoEquipos.aspx">Equipos</a></li>
                <li><a class="active" href="CatalogoReparaciones.aspx">Reparaciones</a></li>
                <li><a href="CatalogoDetallesReparacion.aspx">Detalles de reparación</a></li>
                <li><a href="CatalogoTecnicos.aspx">Técnicos</a></li>
                <li><a href="CatalogoAsignaciones.aspx">Asignaciones</a></li>
            </ul>
            <div class="sesion">
                <asp:Label ID="lblSesion" runat="server" Text=""></asp:Label>
                <a href="Logout.aspx">Cerrar sesión</a>
            </div>
        </div>
        <div class="contenido">
            <h2>Reparaciones</h2>
            <p>Agregar, actualizar o eliminar reparaciones.</p>

            <asp:GridView ID="GridView1" runat="server" CssClass="tabla" GridLines="None"></asp:GridView>
            <br />

            <label for="txtReparacionID">ID de la reparación:</label>
            <asp:TextBox ID="txtReparacionID" runat="server" TextMode="Number"></asp:TextBox>
            <br />
            <label for="txtEquipoID">ID del equipo:</label>
            <asp:TextBox ID="txtEquipoID" runat="server" TextMode="Number"></asp:TextBox>
            <br />
            <label for="txtFechaSolicitud">Fecha de solicitud:</label>
            <asp:TextBox ID="txtFechaSolicitud" runat="server" TextMode="Date"></asp:TextBox>
            <br />
            <label for="txtEstado">Estado:</label>
            <asp:TextBox ID="txtEstado" runat="server"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="btnAgregar" runat="server" Text="Guardar" CssClass="boton" OnClick="btnAgregar_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="boton" OnClick="btnActualizar_Click" />
            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="boton rojo" OnClick="btnEliminar_Click" />
            <br />
            <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="mensaje"></asp:Label>
        </div>
    </form>
</body>
</html>
