using System;
using System.Web.UI;

namespace LibroTrueque.Clases
{
    /// <summary>
    /// Página base para las pantallas que exigen haber iniciado sesión.
    /// Si no hay un usuario en la sesión, se envía a Login.aspx.
    /// Las páginas privadas heredan de esta clase en lugar de System.Web.UI.Page.
    /// </summary>
    public class PaginaSegura : Page
    {
        // Id del padre que inició sesión
        protected int UsuarioId
        {
            get { return (int)Session["UsuarioId"]; }
        }

        protected override void OnInit(EventArgs e)
        {
            if (Session["UsuarioId"] == null)
            {
                // Se guarda la página a la que quería ir para volver después de iniciar sesión
                Response.Redirect("~/Login.aspx?volver=" + Server.UrlEncode(Request.RawUrl), true);
            }
            base.OnInit(e);
        }
    }
}
