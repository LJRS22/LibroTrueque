<%@ Page Title="Mis intercambios" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Intercambios.aspx.cs" Inherits="LibroTrueque.Intercambios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Mis intercambios</h1>

    <asp:Label ID="lblMensaje" runat="server" CssClass="alerta" Visible="false" />

    <!-- ===================== PROPUESTAS RECIBIDAS ===================== -->
    <h2>Propuestas recibidas</h2>
    <p class="ayuda">Otros padres quieren uno de tus libros y te ofrecen uno de los suyos.</p>

    <asp:Repeater ID="rptRecibidas" runat="server" OnItemCommand="rptRecibidas_ItemCommand">
        <HeaderTemplate><div class="lista-intercambios"></HeaderTemplate>
        <ItemTemplate>
            <div class="tarjeta propuesta">
                <div class="libro-cabeza">
                    <strong><%#: Eval("OtroNombre") %></strong>
                    <%# Etiqueta(Eval("Estado").ToString()) %>
                </div>
                <p class="cambio">
                    Te ofrece <strong><%#: Eval("TituloOfrecido") %></strong>
                    <span class="ayuda">(<%#: Eval("GradoOfrecido") %>, <%#: Eval("EstadoOfrecido") %>)</span>
                    <br />por tu libro <strong><%#: Eval("TituloSolicitado") %></strong>
                </p>
                <p class="ayuda"><%# ((DateTime)Eval("Fecha")).ToString("dd/MM/yyyy h:mm tt") %></p>

                <!-- Botones solo cuando la propuesta está pendiente -->
                <asp:PlaceHolder runat="server" Visible='<%# Eval("Estado").ToString() == "Pendiente" %>'>
                    <div class="botones">
                        <asp:LinkButton runat="server" CommandName="Aceptar" CommandArgument='<%# Eval("Id") %>'
                            CssClass="boton boton-chico boton-exito"
                            OnClientClick="return confirm('¿Aceptar el intercambio? Ambos libros pasarán a intercambiado.');">Aceptar</asp:LinkButton>
                        <asp:LinkButton runat="server" CommandName="Rechazar" CommandArgument='<%# Eval("Id") %>'
                            CssClass="boton boton-chico boton-peligro"
                            OnClientClick="return confirm('¿Rechazar esta propuesta?');">Rechazar</asp:LinkButton>
                    </div>
                </asp:PlaceHolder>

                <asp:PlaceHolder runat="server" Visible='<%# Eval("Estado").ToString() == "Aceptado" %>'>
                    <div class="telefono">📞 Teléfono de <%#: Eval("OtroNombre") %>: <a href='tel:<%#: Eval("OtroTelefono") %>'><%#: Eval("OtroTelefono") %></a></div>
                </asp:PlaceHolder>
            </div>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>
    <asp:Panel ID="pnlSinRecibidas" runat="server" CssClass="tarjeta vacio" Visible="false">
        Todavía no has recibido propuestas.
    </asp:Panel>

    <!-- ===================== PROPUESTAS ENVIADAS ===================== -->
    <h2 class="separado">Propuestas enviadas</h2>
    <p class="ayuda">Libros de otros padres que pediste a cambio de uno tuyo.</p>

    <asp:Repeater ID="rptEnviadas" runat="server">
        <HeaderTemplate><div class="lista-intercambios"></HeaderTemplate>
        <ItemTemplate>
            <div class="tarjeta propuesta">
                <div class="libro-cabeza">
                    <strong><%#: Eval("OtroNombre") %></strong>
                    <%# Etiqueta(Eval("Estado").ToString()) %>
                </div>
                <p class="cambio">
                    Pediste <strong><%#: Eval("TituloSolicitado") %></strong>
                    <br />a cambio de tu libro <strong><%#: Eval("TituloOfrecido") %></strong>
                </p>
                <p class="ayuda"><%# ((DateTime)Eval("Fecha")).ToString("dd/MM/yyyy h:mm tt") %></p>

                <asp:PlaceHolder runat="server" Visible='<%# Eval("Estado").ToString() == "Aceptado" %>'>
                    <div class="telefono">📞 Teléfono de <%#: Eval("OtroNombre") %>: <a href='tel:<%#: Eval("OtroTelefono") %>'><%#: Eval("OtroTelefono") %></a></div>
                </asp:PlaceHolder>
            </div>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>
    <asp:Panel ID="pnlSinEnviadas" runat="server" CssClass="tarjeta vacio" Visible="false">
        No has enviado propuestas. Busca un libro en el <a href="Catalogo.aspx">catálogo</a>.
    </asp:Panel>
</asp:Content>
