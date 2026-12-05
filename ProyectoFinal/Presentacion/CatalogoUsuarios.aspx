<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CatalogoUsuarios.aspx.cs" Inherits="ProyectoFinal.Presentacion.CatalogoUsuarios" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Usuarios</title>
    <link rel="stylesheet" type="text/css" href="../css/Estilo.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="barra">
            <ul>
                <li><a href="Menu.aspx">Inicio</a></li>
                <li><a class="active" href="CatalogoUsuarios.aspx">Usuarios</a></li>
                <li><a href="CatalogoEquipos.aspx">Equipos</a></li>
                <li><a href="CatalogoReparaciones.aspx">Reparaciones</a></li>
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
            <h2>Usuarios</h2>
            <p>Agregar, actualizar o eliminar usuarios.</p>

            <asp:GridView ID="GridView1" runat="server" CssClass="tabla" GridLines="None"></asp:GridView>
            <br />

            <label for="txtUsuarioID">ID del usuario:</label>
            <asp:TextBox ID="txtUsuarioID" runat="server" TextMode="Number"></asp:TextBox>
            <br />
            <label for="txtNombre">Nombre:</label>
            <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
            <br />
            <label for="txtCorreoElectronico">Correo electrónico:</label>
            <asp:TextBox ID="txtCorreoElectronico" runat="server" TextMode="Email"></asp:TextBox>
            <br />
            <label for="txtTelefono">Teléfono:</label>
            <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>
            <br />
            <label for="txtClave">Clave:</label>
            <asp:TextBox ID="txtClave" runat="server" TextMode="Password"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="boton" OnClick="btnAgregar_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Modificar" CssClass="boton" OnClick="btnActualizar_Click" />
            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="boton rojo" OnClick="btnEliminar_Click" />
            <br />
            <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="mensaje"></asp:Label>
        </div>
    </form>
</body>
</html>
