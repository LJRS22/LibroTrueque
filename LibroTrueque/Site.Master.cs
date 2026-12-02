using System;
using System.Web.UI;

namespace LibroTrueque
{
    /// <summary>
    /// Página maestra: el encabezado y el menú que comparten todas las páginas.
    /// </summary>
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Si hay un usuario en la sesión se muestra el menú privado, si no el público
            if (Session["UsuarioId"] != null)
            {
                phPrivado.Visible = true;
                phPublico.Visible = false;
                litNombre.Text = Server.HtmlEncode(Session["Nombre"].ToString());
            }
        }
    }
}
