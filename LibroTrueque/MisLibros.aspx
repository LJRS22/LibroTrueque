<%@ Page Title="Mis libros" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisLibros.aspx.cs" Inherits="LibroTrueque.MisLibros" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Mis libros disponibles</h1>
    <p class="ayuda">Los libros que tienes en casa y quieres intercambiar.</p>

    <asp:Label ID="lblMensaje" runat="server" CssClass="alerta" Visible="false" />

    <div class="dos-columnas">
        <!-- Formulario para agregar o editar un libro -->
        <div class="tarjeta">
            <h2><asp:Literal ID="litTituloFormulario" runat="server" Text="Agregar libro" /></h2>
            <asp:HiddenField ID="hfLibroId" runat="server" />

            <div class="campo">
                <label for="<%= txtTitulo.ClientID %>">Título</label>
                <asp:TextBox ID="txtTitulo" runat="server" MaxLength="150" placeholder="Ej.: Matemática 4" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitulo" ValidationGroup="libro"
                    ErrorMessage="Escribe el título." CssClass="error" Display="Dynamic" />
            </div>

            <div class="campo">
                <label for="<%= txtMateria.ClientID %>">Materia</label>
                <asp:TextBox ID="txtMateria" runat="server" MaxLength="60" placeholder="Ej.: Matemática" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMateria" ValidationGroup="libro"
                    ErrorMessage="Escribe la materia." CssClass="error" Display="Dynamic" />
            </div>

            <div class="fila-campos">
                <div class="campo">
                    <label for="<%= ddlGrado.ClientID %>">Grado</label>
                    <asp:DropDownList ID="ddlGrado" runat="server" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlGrado" ValidationGroup="libro"
                        ErrorMessage="Elige el grado." CssClass="error" Display="Dynamic" />
                </div>
                <div class="campo">
                    <label for="<%= ddlEstado.ClientID %>">Estado</label>
                    <asp:DropDownList ID="ddlEstado" runat="server" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlEstado" ValidationGroup="libro"
                        ErrorMessage="Elige el estado." CssClass="error" Display="Dynamic" />
                </div>
            </div>

            <div class="campo">
                <label for="<%= txtEditorial.ClientID %>">Editorial</label>
                <asp:TextBox ID="txtEditorial" runat="server" MaxLength="80" placeholder="Ej.: Santillana" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEditorial" ValidationGroup="libro"
                    ErrorMessage="Escribe la editorial." CssClass="error" Display="Dynamic" />
            </div>

            <div class="botones">
                <asp:Button ID="btnGuardar" runat="server" Text="Agregar libro" CssClass="boton"
                    ValidationGroup="libro" OnClick="btnGuardar_Click" />
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="boton boton-secundario"
                    CausesValidation="false" Visible="false" OnClick="btnCancelar_Click" />
            </div>
        </div>

        <!-- Lista de mis libros -->
        <div>
            <asp:Repeater ID="rptLibros" runat="server" OnItemCommand="rptLibros_ItemCommand">
                <HeaderTemplate><div class="lista-libros"></HeaderTemplate>
                <ItemTemplate>
                    <div class="tarjeta libro <%# (bool)Eval("Disponible") ? "" : "libro-cambiado" %>">
                        <div class="libro-cabeza">
                            <h3><%#: Eval("Titulo") %></h3>
                            <%# (bool)Eval("Disponible")
                                ? "<span class='etiqueta etiqueta-verde'>Disponible</span>"
                                : "<span class='etiqueta etiqueta-gris'>Intercambiado</span>" %>
                        </div>
                        <p class="datos">
                            <%#: Eval("Materia") %> · <%#: Eval("Grado") %><br />
                            Editorial: <%#: Eval("Editorial") %> · Estado: <%#: Eval("EstadoFisico") %>
                        </p>
                        <asp:PlaceHolder runat="server" Visible='<%# (bool)Eval("Disponible") %>'>
                            <div class="botones">
                                <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("Id") %>'
                                    CausesValidation="false" CssClass="boton boton-chico boton-secundario">Editar</asp:LinkButton>
                                <asp:LinkButton runat="server" CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>'
                                    CausesValidation="false" CssClass="boton boton-chico boton-peligro"
                                    OnClientClick="return confirm('¿Seguro que quieres eliminar este libro?');">Eliminar</asp:LinkButton>
                            </div>
                        </asp:PlaceHolder>
                    </div>
                </ItemTemplate>
                <FooterTemplate></div></FooterTemplate>
            </asp:Repeater>

            <asp:Panel ID="pnlVacio" runat="server" CssClass="tarjeta vacio" Visible="false">
                Todavía no has agregado libros. Usa el formulario para subir el primero.
            </asp:Panel>
        </div>
    </div>
</asp:Content>
