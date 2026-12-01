<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LibroTrueque._Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <section class="portada">
        <h1>Intercambia los libros escolares de tus hijos</h1>
        <p>Sube los libros que ya no usas, indica los que necesitas y cámbialos con otros padres. Sin gastar dinero.</p>
        <div class="acciones">
            <asp:HyperLink ID="lnkPrincipal" runat="server" CssClass="boton" NavigateUrl="~/Registro.aspx">Crear mi cuenta</asp:HyperLink>
            <asp:HyperLink ID="lnkSecundario" runat="server" CssClass="boton boton-secundario" NavigateUrl="~/Login.aspx">Ya tengo cuenta</asp:HyperLink>
        </div>
    </section>

    <section class="pasos">
        <div class="tarjeta paso">
            <span class="numero">1</span>
            <h3>Sube tus libros</h3>
            <p>Registra los libros que tienes disponibles con su materia, grado y estado.</p>
        </div>
        <div class="tarjeta paso">
            <span class="numero">2</span>
            <h3>Busca en el catálogo</h3>
            <p>Encuentra a otro padre que tenga el libro que buscas, por título o grado.</p>
        </div>
        <div class="tarjeta paso">
            <span class="numero">3</span>
            <h3>Propón el intercambio</h3>
            <p>Ofrece uno de tus libros. Si el otro padre acepta, ambos ven el teléfono para ponerse de acuerdo.</p>
        </div>
    </section>
</asp:Content>
