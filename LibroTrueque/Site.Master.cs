using System;
using System.Data.SqlClient;
using System.Web.UI;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    /// <summary>
    /// Página maestra: el encabezado y el menú que comparten todas las páginas.
    /// </summary>
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool haySesion = Session["UsuarioId"] != null;

            // Menú distinto si el padre inició sesión o no
            phPrivado.Visible = haySesion;
            phPublico.Visible = !haySesion;

            if (haySesion)
            {
                litNombre.Text = Server.HtmlEncode(Session["Nombre"].ToString());
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            // Se calcula en PreRender para que el número esté al día
            // después de aceptar o rechazar una propuesta en la misma petición.
            if (Session["UsuarioId"] == null) return;

            // Cantidad de propuestas recibidas que esperan respuesta
            int pendientes = Convert.ToInt32(Conexion.ValorUnico(
                @"SELECT COUNT(*)
                  FROM Intercambios i
                  INNER JOIN Libros l ON l.Id = i.LibroSolicitadoId
                  WHERE l.UsuarioId = @UsuarioId AND i.Estado = 'Pendiente'",
                new SqlParameter("@UsuarioId", (int)Session["UsuarioId"])));

            lblPendientes.Visible = pendientes > 0;
            lblPendientes.Text = pendientes.ToString();
        }
    }
}
