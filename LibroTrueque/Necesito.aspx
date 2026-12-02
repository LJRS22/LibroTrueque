<%@ Page Title="Libros que necesito" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Necesito.aspx.cs" Inherits="LibroTrueque.Necesito" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Libros que necesito</h1>

    <div class="dos-columnas">
        <div class="tarjeta">
            <h2>Agregar libro que busco</h2>

            <div class="campo">
                <label>Título</label>
                <asp:TextBox ID="txtTitulo" runat="server" MaxLength="150" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitulo"
                    ErrorMessage="Escribe el título." CssClass="error" Display="Dynamic" />
            </div>

            <div class="campo">
                <label>Materia</label>
                <asp:TextBox ID="txtMateria" runat="server" MaxLength="60" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMateria"
                    ErrorMessage="Escribe la materia." CssClass="error" Display="Dynamic" />
            </div>

            <div class="campo">
                <label>Grado</label>
                <asp:DropDownList ID="ddlGrado" runat="server">
                    <asp:ListItem Value="">Selecciona...</asp:ListItem>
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
                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlGrado"
                    ErrorMessage="Elige el grado." CssClass="error" Display="Dynamic" />
            </div>

            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="boton" OnClick="btnAgregar_Click" />
        </div>

        <div class="lista">
            <asp:Repeater ID="rptNecesito" runat="server" OnItemCommand="rptNecesito_ItemCommand">
                <ItemTemplate>
                    <div class="tarjeta libro">
                        <h3><%#: Eval("Titulo") %></h3>
                        <p class="datos"><%#: Eval("Materia") %> · <%#: Eval("Grado") %></p>
                        <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>'
                            CausesValidation="false" CssClass="boton boton-chico boton-peligro"
                            OnClientClick="return confirm('¿Quitar este libro de tu lista?');">Eliminar</asp:LinkButton>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
