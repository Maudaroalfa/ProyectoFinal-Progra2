<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CatalogoDetallesReparacion.aspx.cs" Inherits="ProyectoFinal.Presentacion.CatalogoDetallesReparacion" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Detalles de reparación</title>
    <link rel="stylesheet" type="text/css" href="../css/Estilo.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="barra">
            <ul>
                <li><a href="Menu.aspx">Inicio</a></li>
                <li><a href="CatalogoUsuarios.aspx">Usuarios</a></li>
                <li><a href="CatalogoEquipos.aspx">Equipos</a></li>
                <li><a href="CatalogoReparaciones.aspx">Reparaciones</a></li>
                <li><a class="active" href="CatalogoDetallesReparacion.aspx">Detalles de reparación</a></li>
                <li><a href="CatalogoTecnicos.aspx">Técnicos</a></li>
                <li><a href="CatalogoAsignaciones.aspx">Asignaciones</a></li>
            </ul>
            <div class="sesion">
                <asp:Label ID="lblSesion" runat="server" Text=""></asp:Label>
                <a href="Logout.aspx">Cerrar sesión</a>
            </div>
        </div>
        <div class="contenido">
            <h2>Detalles de reparación</h2>
            <p>Agregar, actualizar o eliminar detalles de reparación.</p>

            <asp:GridView ID="GridView1" runat="server" CssClass="tabla" GridLines="None"></asp:GridView>
            <br />

            <label for="txtDetalleID">ID del detalle:</label>
            <asp:TextBox ID="txtDetalleID" runat="server" TextMode="Number"></asp:TextBox>
            <br />
            <label for="txtReparacionID">ID de la reparación:</label>
            <asp:TextBox ID="txtReparacionID" runat="server" TextMode="Number"></asp:TextBox>
            <br />
            <label for="txtDescripcion">Descripción:</label>
            <asp:TextBox ID="txtDescripcion" runat="server"></asp:TextBox>
            <br />
            <label for="txtFechaInicio">Fecha de inicio:</label>
            <asp:TextBox ID="txtFechaInicio" runat="server" TextMode="Date"></asp:TextBox>
            <br />
            <label for="txtFechaFin">Fecha de fin (opcional):</label>
            <asp:TextBox ID="txtFechaFin" runat="server" TextMode="Date"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="boton" OnClick="btnAgregar_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Modificar" CssClass="boton" OnClick="btnActualizar_Click" />
            <asp:Button ID="btnEliminar" runat="server" Text="Borrar" CssClass="boton rojo" OnClick="btnEliminar_Click" />
            <br />
            <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="mensaje"></asp:Label>
        </div>
    </form>
</body>
</html>
