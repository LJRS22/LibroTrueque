<%@ Page Title="Registrarse" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Registro.aspx.cs" Inherits="LibroTrueque.Registro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tarjeta formulario-angosto">
        <h1>Crear cuenta</h1>
        <p class="ayuda">Regístrate para subir tus libros e intercambiarlos con otros padres.</p>

        <asp:Label ID="lblMensaje" runat="server" CssClass="alerta alerta-error" Visible="false" />

        <div class="campo">
            <label for="<%= txtNombre.ClientID %>">Nombre completo</label>
            <asp:TextBox ID="txtNombre" runat="server" MaxLength="100" placeholder="Ej.: María Pérez" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre"
                ErrorMessage="Escribe tu nombre." CssClass="error" Display="Dynamic" />
        </div>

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
            <label for="<%= txtTelefono.ClientID %>">Teléfono</label>
            <asp:TextBox ID="txtTelefono" runat="server" TextMode="Phone" MaxLength="20" placeholder="809-555-1234" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTelefono"
                ErrorMessage="Escribe tu teléfono." CssClass="error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtTelefono"
                ValidationExpression="^[0-9+\-\s()]{7,20}$"
                ErrorMessage="El teléfono solo puede tener números, espacios, guiones y paréntesis (mínimo 7)." CssClass="error" Display="Dynamic" />
            <small class="ayuda">Solo lo verá el padre con quien aceptes un intercambio.</small>
        </div>

        <div class="campo">
            <label for="<%= txtContrasena.ClientID %>">Contraseña</label>
            <asp:TextBox ID="txtContrasena" runat="server" TextMode="Password" MaxLength="50" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtContrasena"
                ErrorMessage="Escribe una contraseña." CssClass="error" Display="Dynamic" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtContrasena"
                ValidationExpression="^.{6,50}$"
                ErrorMessage="La contraseña debe tener al menos 6 caracteres." CssClass="error" Display="Dynamic" />
        </div>

        <div class="campo">
            <label for="<%= txtConfirmar.ClientID %>">Confirmar contraseña</label>
            <asp:TextBox ID="txtConfirmar" runat="server" TextMode="Password" MaxLength="50" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtConfirmar"
                ErrorMessage="Repite la contraseña." CssClass="error" Display="Dynamic" />
            <asp:CompareValidator runat="server" ControlToValidate="txtConfirmar" ControlToCompare="txtContrasena"
                ErrorMessage="Las contraseñas no coinciden." CssClass="error" Display="Dynamic" />
        </div>

        <asp:Button ID="btnRegistrar" runat="server" Text="Crear cuenta" CssClass="boton boton-bloque" OnClick="btnRegistrar_Click" />

        <p class="centrado">¿Ya tienes cuenta? <a href="Login.aspx">Inicia sesión</a></p>
    </div>
</asp:Content>
