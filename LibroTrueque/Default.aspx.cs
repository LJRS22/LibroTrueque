using System;
using System.Web.UI;

namespace LibroTrueque
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Si ya inició sesión, los botones llevan al catálogo y a sus libros
            if (Session["UsuarioId"] != null)
            {
                lnkPrincipal.Text = "Ir al catálogo";
                lnkPrincipal.NavigateUrl = "~/Catalogo.aspx";
                lnkSecundario.Text = "Mis libros";
                lnkSecundario.NavigateUrl = "~/MisLibros.aspx";
            }
        }
    }
}
