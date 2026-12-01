<%@ Page Title="Catálogo" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Catalogo.aspx.cs" Inherits="LibroTrueque.Catalogo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Catálogo de libros</h1>
    <p class="ayuda">Libros disponibles de otros padres. Busca por título o por grado.</p>

    <!-- DefaultButton: al presionar Enter en el cuadro de texto se ejecuta la búsqueda -->
    <asp:Panel ID="pnlBuscar" runat="server" CssClass="tarjeta buscador" DefaultButton="btnBuscar">
        <div class="campo">
            <label for="<%= txtBuscar.ClientID %>">Título</label>
            <asp:TextBox ID="txtBuscar" runat="server" MaxLength="150" placeholder="Ej.: Matemática" />
        </div>
        <div class="campo">
            <label for="<%= ddlGrado.ClientID %>">Grado</label>
            <asp:DropDownList ID="ddlGrado" runat="server" />
        </div>
        <div class="botones">
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="boton" OnClick="btnBuscar_Click" />
            <asp:Button ID="btnLimpiar" runat="server" Text="Ver todos" CssClass="boton boton-secundario" OnClick="btnLimpiar_Click" />
        </div>
    </asp:Panel>

    <p class="resultado"><asp:Literal ID="litResultado" runat="server" /></p>

    <asp:Repeater ID="rptCatalogo" runat="server">
        <HeaderTemplate><div class="lista-libros"></HeaderTemplate>
        <ItemTemplate>
            <div class="tarjeta libro <%# Convert.ToInt32(Eval("LoNecesito")) == 1 ? "libro-destacado" : "" %>">
                <div class="libro-cabeza">
                    <h3><%#: Eval("Titulo") %></h3>
                    <span class="etiqueta etiqueta-gris"><%#: Eval("EstadoFisico") %></span>
                </div>
                <%# Convert.ToInt32(Eval("LoNecesito")) == 1 ? "<span class='etiqueta etiqueta-verde'>★ Lo necesitas</span>" : "" %>
                <p class="datos">
                    <%#: Eval("Materia") %> · <%#: Eval("Grado") %><br />
                    Editorial: <%#: Eval("Editorial") %><br />
                    Lo tiene: <strong><%#: Eval("Dueno") %></strong>
                </p>
                <asp:HyperLink runat="server" CssClass="boton boton-chico"
                    NavigateUrl='<%# "~/Proponer.aspx?libro=" + Eval("Id") %>'
                    Visible='<%# Convert.ToInt32(Eval("YaPropuesto")) == 0 %>'>Proponer intercambio</asp:HyperLink>
                <%# Convert.ToInt32(Eval("YaPropuesto")) == 1 ? "<span class='etiqueta etiqueta-naranja'>Ya enviaste una propuesta</span>" : "" %>
            </div>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>

    <asp:Panel ID="pnlVacio" runat="server" CssClass="tarjeta vacio" Visible="false">
        No se encontraron libros con esos datos.
    </asp:Panel>
</asp:Content>
