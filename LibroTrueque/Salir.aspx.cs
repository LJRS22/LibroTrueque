using System;
using System.Web.UI;

namespace LibroTrueque
{
    /// <summary>
    /// Cierra la sesión del padre y vuelve a la página de inicio.
    /// </summary>
    public partial class Salir : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Default.aspx");
        }
    }
}
