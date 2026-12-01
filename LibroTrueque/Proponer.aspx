<%@ Page Title="Proponer intercambio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Proponer.aspx.cs" Inherits="LibroTrueque.Proponer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <p><a href="Catalogo.aspx">&larr; Volver al catálogo</a></p>
    <h1>Proponer intercambio</h1>

    <asp:Label ID="lblMensaje" runat="server" CssClass="alerta alerta-error" Visible="false" />

    <asp:Panel ID="pnlPropuesta" runat="server">
        <div class="intercambio-vista">
            <div class="tarjeta libro">
                <span class="ayuda">Quiero este libro</span>
                <h3><asp:Literal ID="litTitulo" runat="server" /></h3>
                <p class="datos">
                    <asp:Literal ID="litDetalle" runat="server" /><br />
                    Lo tiene: <strong><asp:Literal ID="litDueno" runat="server" /></strong>
                </p>
            </div>

            <div class="flecha">⇄</div>

            <div class="tarjeta">
                <span class="ayuda">Ofrezco a cambio</span>
                <asp:Panel ID="pnlOfrecer" runat="server">
                    <div class="campo">
                        <label for="<%= ddlMisLibros.ClientID %>">Elige uno de tus libros</label>
                        <asp:DropDownList ID="ddlMisLibros" runat="server" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlMisLibros"
                            ErrorMessage="Elige el libro que ofreces." CssClass="error" Display="Dynamic" />
                    </div>
                    <asp:Button ID="btnEnviar" runat="server" Text="Enviar propuesta" CssClass="boton boton-bloque" OnClick="btnEnviar_Click" />
                </asp:Panel>
                <asp:Panel ID="pnlSinLibros" runat="server" Visible="false">
                    <p>No tienes libros disponibles para ofrecer.</p>
                    <a href="MisLibros.aspx" class="boton boton-chico">Agregar un libro</a>
                </asp:Panel>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
