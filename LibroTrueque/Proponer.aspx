<%@ Page Title="Proponer intercambio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Proponer.aspx.cs" Inherits="LibroTrueque.Proponer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <p><a href="Catalogo.aspx">&larr; Volver al catálogo</a></p>
    <h1>Proponer intercambio</h1>

    <asp:Label ID="lblMensaje" runat="server" CssClass="alerta alerta-error" Visible="false" />

    <asp:Panel ID="pnlPropuesta" runat="server" CssClass="tarjeta formulario-angosto">
        <p class="ayuda">Quiero este libro:</p>
        <h3><asp:Literal ID="litTitulo" runat="server" /></h3>
        <p class="datos">Lo tiene: <asp:Literal ID="litDueno" runat="server" /></p>

        <div class="campo">
            <label>Ofrezco a cambio uno de mis libros</label>
            <asp:DropDownList ID="ddlMisLibros" runat="server" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlMisLibros"
                ErrorMessage="Elige el libro que ofreces." CssClass="error" Display="Dynamic" />
        </div>

        <asp:Button ID="btnEnviar" runat="server" Text="Enviar propuesta" CssClass="boton" OnClick="btnEnviar_Click" />
    </asp:Panel>
</asp:Content>
