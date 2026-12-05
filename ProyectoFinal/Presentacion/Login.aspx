<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProyectoFinal.Presentacion.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="es">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Iniciar sesión | Taller UH</title>
    <link rel="stylesheet" href="../css/login.css" />
</head>
<body>
    <form id="form1" runat="server">
        <main class="cl-login03" aria-labelledby="cl-login03-title">
            <div class="cl-login03__glow" aria-hidden="true"></div>

            <span class="cl-login03__brand">
                <svg viewBox="0 0 28 28" width="28" height="28" aria-hidden="true"><defs><linearGradient id="cl-login03-g" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#a78bfa"/><stop offset="1" stop-color="#22d3ee"/></linearGradient></defs><rect width="28" height="28" rx="8" fill="url(#cl-login03-g)"/><path d="M14 6v6M14 16v6M6 14h6M16 14h6" stroke="#0b0d14" stroke-width="2.4" stroke-linecap="round"/></svg>
                <span>Taller UH</span>
            </span>

            <div class="cl-login03__frame">
                <div class="cl-login03__card">
                    <h1 class="cl-login03__title" id="cl-login03-title">Iniciar sesión</h1>
                    <p class="cl-login03__sub">Sistema de reparación de equipos.</p>

                    <div class="cl-login03__form">
                        <div class="cl-login03__field">
                            <label class="cl-login03__label" for="txtCorreo">Correo electrónico</label>
                            <asp:TextBox ID="txtCorreo" runat="server" CssClass="cl-login03__input" TextMode="Email"
                                placeholder="usuario@uh.com" autocomplete="username" required="required"></asp:TextBox>
                        </div>

                        <div class="cl-login03__field">
                            <label class="cl-login03__label" for="txtClave">Clave</label>
                            <div class="cl-login03__pw">
                                <asp:TextBox ID="txtClave" runat="server" CssClass="cl-login03__input" TextMode="Password"
                                    autocomplete="current-password" required="required"></asp:TextBox>
                                <button class="cl-login03__eye" type="button" aria-label="Mostrar clave" aria-pressed="false" aria-controls="txtClave" data-pw-toggle>
                                    <svg class="cl-login03__eye-on" viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M2 12s3.6-7 10-7 10 7 10 7-3.6 7-10 7S2 12 2 12Z"/><circle cx="12" cy="12" r="3"/></svg>
                                    <svg class="cl-login03__eye-off" viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M3 3l18 18M10.6 5.1A10.8 10.8 0 0 1 12 5c6.4 0 10 7 10 7a17.6 17.6 0 0 1-3.2 4.1M6.6 6.6C3.9 8.3 2 12 2 12s3.6 7 10 7a9.8 9.8 0 0 0 5.4-1.6M9.9 9.9a3 3 0 0 0 4.2 4.2"/></svg>
                                </button>
                            </div>
                        </div>

                        <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="cl-login03__submit" OnClick="btnIngresar_Click" />
                        <asp:Label ID="lblMensaje" runat="server" Text="" CssClass="cl-login03__error" role="status"></asp:Label>
                    </div>
                </div>
            </div>

            <p class="cl-login03__foot">Proyecto final de Programación II &middot; Plantilla de <a class="cl-login03__link" href="https://colorlib.com/wp/template/login-page-03/" target="_blank" rel="noopener">Colorlib</a></p>
        </main>
    </form>
    <script src="../js/login.js"></script>
</body>
</html>
