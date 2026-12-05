<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="ProyectoFinal.Presentacion.Menu" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Inicio</title>
    <link rel="stylesheet" type="text/css" href="../css/Estilo.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="barra">
            <ul>
                <li><a class="active" href="Menu.aspx">Inicio</a></li>
                <li><a href="CatalogoUsuarios.aspx">Usuarios</a></li>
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
            <h2><asp:Label ID="lblBienvenida" runat="server" Text=""></asp:Label></h2>
            <p>Proyecto final de Programación II. Elija una opción:</p>
            <ul class="opciones">
                <li><a href="CatalogoUsuarios.aspx">Usuarios</a></li>
                <li><a href="CatalogoEquipos.aspx">Equipos</a></li>
                <li><a href="CatalogoReparaciones.aspx">Reparaciones</a></li>
                <li><a href="CatalogoDetallesReparacion.aspx">Detalles de reparación</a></li>
                <li><a href="CatalogoTecnicos.aspx">Técnicos</a></li>
                <li><a href="CatalogoAsignaciones.aspx">Asignaciones</a></li>
            </ul>
        </div>
    </form>
</body>
</html>
