<%@ Page Title="Catálogo" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Catalogo.aspx.cs" Inherits="LibroTrueque.Catalogo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Catálogo de libros</h1>
    <p class="ayuda">Libros disponibles de otros padres.</p>

    <!-- Buscador por título o por grado -->
    <div class="tarjeta">
        <div class="campo">
            <label>Título</label>
            <asp:TextBox ID="txtBuscar" runat="server" MaxLength="150" />
        </div>
        <div class="campo">
            <label>Grado</label>
            <asp:DropDownList ID="ddlGrado" runat="server">
                <asp:ListItem Value="">Todos los grados</asp:ListItem>
                <asp:ListItem>1ro Primaria</asp:ListItem>
                <asp:ListItem>2do Primaria</asp:ListItem>
                <asp:ListItem>3ro Primaria</asp:ListItem>
                <asp:ListItem>4to Primaria</asp:ListItem>
                <asp:ListItem>5to Primaria</asp:ListItem>
                <asp:ListItem>6to Primaria</asp:ListItem>
                <asp:ListItem>1ro Secundaria</asp:ListItem>
                <asp:ListItem>2do Secundaria</asp:ListItem>
                <asp:ListItem>3ro Secundaria</asp:ListItem>
                <asp:ListItem>4to Secundaria</asp:ListItem>
                <asp:ListItem>5to Secundaria</asp:ListItem>
                <asp:ListItem>6to Secundaria</asp:ListItem>
            </asp:DropDownList>
        </div>
        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="boton" OnClick="btnBuscar_Click" />
    </div>

    <div class="lista">
        <asp:Repeater ID="rptCatalogo" runat="server">
            <ItemTemplate>
                <div class="tarjeta libro">
                    <h3><%#: Eval("Titulo") %></h3>
                    <p class="datos">
                        <%#: Eval("Materia") %> · <%#: Eval("Grado") %><br />
                        Editorial: <%#: Eval("Editorial") %> · Estado: <%#: Eval("EstadoFisico") %><br />
                        Lo tiene: <strong><%#: Eval("Dueno") %></strong>
                    </p>
                    <a class="boton boton-chico" href='Proponer.aspx?libro=<%# Eval("Id") %>'>Proponer intercambio</a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
