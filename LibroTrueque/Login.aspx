<%@ Page Title="Iniciar sesión" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LibroTrueque.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tarjeta formulario-angosto">
        <h1>Iniciar sesión</h1>

        <asp:Label ID="lblMensaje" runat="server" CssClass="alerta alerta-error" Visible="false" />

        <div class="campo">
            <label for="<%= txtCorreo.ClientID %>">Correo electrónico</label>
            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="150" placeholder="correo@ejemplo.com" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCorreo"
                ErrorMessage="Escribe tu correo." CssClass="error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtCorreo"
                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                ErrorMessage="El correo no es válido." CssClass="error" Display="Dynamic" />
        </div>

        <div class="campo">
            <label for="<%= txtContrasena.ClientID %>">Contraseña</label>
            <asp:TextBox ID="txtContrasena" runat="server" TextMode="Password" MaxLength="50" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtContrasena"
                ErrorMessage="Escribe tu contraseña." CssClass="error" Display="Dynamic" />
        </div>

        <asp:Button ID="btnEntrar" runat="server" Text="Entrar" CssClass="boton boton-bloque" OnClick="btnEntrar_Click" />

        <p class="centrado">¿No tienes cuenta? <a href="Registro.aspx">Regístrate</a></p>
    </div>
</asp:Content>
