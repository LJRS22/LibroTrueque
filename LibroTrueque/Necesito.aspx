<%@ Page Title="Libros que necesito" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Necesito.aspx.cs" Inherits="LibroTrueque.Necesito" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Libros que necesito</h1>
    <p class="ayuda">Anota los libros que buscas. Te diremos si algún padre los tiene en el catálogo.</p>

    <asp:Label ID="lblMensaje" runat="server" CssClass="alerta" Visible="false" />

    <div class="dos-columnas">
        <div class="tarjeta">
            <h2>Agregar libro que busco</h2>

            <div class="campo">
                <label for="<%= txtTitulo.ClientID %>">Título</label>
                <asp:TextBox ID="txtTitulo" runat="server" MaxLength="150" placeholder="Ej.: Lengua Española 4" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitulo" ValidationGroup="necesito"
                    ErrorMessage="Escribe el título." CssClass="error" Display="Dynamic" />
            </div>

            <div class="campo">
                <label for="<%= txtMateria.ClientID %>">Materia</label>
                <asp:TextBox ID="txtMateria" runat="server" MaxLength="60" placeholder="Ej.: Lengua Española" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMateria" ValidationGroup="necesito"
                    ErrorMessage="Escribe la materia." CssClass="error" Display="Dynamic" />
            </div>

            <div class="campo">
                <label for="<%= ddlGrado.ClientID %>">Grado</label>
                <asp:DropDownList ID="ddlGrado" runat="server" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlGrado" ValidationGroup="necesito"
                    ErrorMessage="Elige el grado." CssClass="error" Display="Dynamic" />
            </div>

            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="boton"
                ValidationGroup="necesito" OnClick="btnAgregar_Click" />
        </div>

        <div>
            <asp:Repeater ID="rptNecesito" runat="server" OnItemCommand="rptNecesito_ItemCommand">
                <HeaderTemplate><div class="lista-libros"></HeaderTemplate>
                <ItemTemplate>
                    <div class="tarjeta libro">
                        <div class="libro-cabeza">
                            <h3><%#: Eval("Titulo") %></h3>
                            <%# Convert.ToInt32(Eval("Coincidencias")) > 0
                                ? "<span class='etiqueta etiqueta-verde'>" + Eval("Coincidencias") + " en catálogo</span>"
                                : "<span class='etiqueta etiqueta-gris'>Sin ofertas aún</span>" %>
                        </div>
                        <p class="datos"><%#: Eval("Materia") %> · <%#: Eval("Grado") %></p>
                        <div class="botones">
                            <asp:HyperLink runat="server" CssClass="boton boton-chico"
                                NavigateUrl='<%# "~/Catalogo.aspx?titulo=" + Server.UrlEncode(Eval("Titulo").ToString()) %>'
                                Visible='<%# Convert.ToInt32(Eval("Coincidencias")) > 0 %>'>Ver en catálogo</asp:HyperLink>
                            <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>'
                                CausesValidation="false" CssClass="boton boton-chico boton-peligro"
                                OnClientClick="return confirm('¿Quitar este libro de tu lista?');">Eliminar</asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
                <FooterTemplate></div></FooterTemplate>
            </asp:Repeater>

            <asp:Panel ID="pnlVacio" runat="server" CssClass="tarjeta vacio" Visible="false">
                No has anotado libros que necesites.
            </asp:Panel>
        </div>
    </div>
</asp:Content>
