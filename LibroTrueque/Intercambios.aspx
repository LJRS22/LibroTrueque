<%@ Page Title="Mis intercambios" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Intercambios.aspx.cs" Inherits="LibroTrueque.Intercambios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Mis intercambios</h1>

    <asp:Label ID="lblMensaje" runat="server" Visible="false" />

    <!-- ===================== PROPUESTAS RECIBIDAS ===================== -->
    <h2>Propuestas recibidas</h2>
    <div class="lista">
        <asp:Repeater ID="rptRecibidas" runat="server" OnItemCommand="rptRecibidas_ItemCommand">
            <ItemTemplate>
                <div class="tarjeta">
                    <strong><%#: Eval("OtroNombre") %></strong>
                    <span class="etiqueta <%# Eval("Estado") %>"><%# Eval("Estado") %></span>
                    <p>Te ofrece <strong><%#: Eval("TituloOfrecido") %></strong>
                       por tu libro <strong><%#: Eval("TituloSolicitado") %></strong></p>

                    <!-- Botones solo si la propuesta está pendiente -->
                    <asp:PlaceHolder runat="server" Visible='<%# Eval("Estado").ToString() == "Pendiente" %>'>
                        <asp:LinkButton runat="server" CommandName="Aceptar" CommandArgument='<%# Eval("Id") %>'
                            CssClass="boton boton-chico boton-exito">Aceptar</asp:LinkButton>
                        <asp:LinkButton runat="server" CommandName="Rechazar" CommandArgument='<%# Eval("Id") %>'
                            CssClass="boton boton-chico boton-peligro">Rechazar</asp:LinkButton>
                    </asp:PlaceHolder>

                    <!-- El teléfono solo se muestra si la propuesta fue aceptada -->
                    <asp:PlaceHolder runat="server" Visible='<%# Eval("Estado").ToString() == "Aceptado" %>'>
                        <p class="telefono">Teléfono: <%#: Eval("OtroTelefono") %></p>
                    </asp:PlaceHolder>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- ===================== PROPUESTAS ENVIADAS ===================== -->
    <h2>Propuestas enviadas</h2>
    <div class="lista">
        <asp:Repeater ID="rptEnviadas" runat="server">
            <ItemTemplate>
                <div class="tarjeta">
                    <strong><%#: Eval("OtroNombre") %></strong>
                    <span class="etiqueta <%# Eval("Estado") %>"><%# Eval("Estado") %></span>
                    <p>Pediste <strong><%#: Eval("TituloSolicitado") %></strong>
                       a cambio de tu libro <strong><%#: Eval("TituloOfrecido") %></strong></p>

                    <asp:PlaceHolder runat="server" Visible='<%# Eval("Estado").ToString() == "Aceptado" %>'>
                        <p class="telefono">Teléfono: <%#: Eval("OtroTelefono") %></p>
                    </asp:PlaceHolder>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
