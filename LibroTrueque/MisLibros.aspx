<%@ Page Title="Mis libros" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisLibros.aspx.cs" Inherits="LibroTrueque.MisLibros" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Mis libros disponibles</h1>

    <asp:Label ID="lblMensaje" runat="server" Visible="false" />

    <div class="dos-columnas">
        <!-- Formulario para agregar o editar un libro -->
        <div class="tarjeta">
            <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Agregar libro" /></h2>

            <!-- Guarda el Id del libro que se está editando (vacío = libro nuevo) -->
            <asp:HiddenField ID="hfLibroId" runat="server" />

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

            <div class="campo">
                <label>Editorial</label>
                <asp:TextBox ID="txtEditorial" runat="server" MaxLength="80" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEditorial"
                    ErrorMessage="Escribe la editorial." CssClass="error" Display="Dynamic" />
            </div>

            <div class="campo">
                <label>Estado</label>
                <asp:DropDownList ID="ddlEstado" runat="server">
                    <asp:ListItem Value="">Selecciona...</asp:ListItem>
                    <asp:ListItem>Nuevo</asp:ListItem>
                    <asp:ListItem>Bueno</asp:ListItem>
                    <asp:ListItem>Usado</asp:ListItem>
                </asp:DropDownList>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlEstado"
                    ErrorMessage="Elige el estado." CssClass="error" Display="Dynamic" />
            </div>

            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="boton" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="boton boton-secundario"
                CausesValidation="false" OnClick="btnCancelar_Click" />
        </div>

        <!-- Lista de mis libros -->
        <div class="lista">
            <asp:Repeater ID="rptLibros" runat="server" OnItemCommand="rptLibros_ItemCommand">
                <ItemTemplate>
                    <div class="tarjeta libro">
                        <h3><%#: Eval("Titulo") %></h3>
                        <span class="etiqueta <%# Eval("EstadoTexto") %>"><%# Eval("EstadoTexto") %></span>
                        <p class="datos">
                            <%#: Eval("Materia") %> · <%#: Eval("Grado") %><br />
                            Editorial: <%#: Eval("Editorial") %> · Estado: <%#: Eval("EstadoFisico") %>
                        </p>

                        <!-- Solo se puede editar o eliminar si el libro todavía está disponible -->
                        <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("Disponible") %>'>
                            <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("Id") %>'
                                CausesValidation="false" CssClass="boton boton-chico boton-secundario">Editar</asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>'
                                CausesValidation="false" CssClass="boton boton-chico boton-peligro"
                                OnClientClick="return confirm('¿Eliminar este libro?');">Eliminar</asp:LinkButton>
                        </asp:PlaceHolder>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
