using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    /// <summary>
    /// Proponer intercambio: en un libro de otro padre, elijo cuál de mis libros ofrezco.
    /// Se llega desde el catálogo con Proponer.aspx?libro=Id
    /// </summary>
    public partial class Proponer : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                // 1. Datos del libro que quiero (debe estar disponible y no ser mío)
                DataTable libro = Conexion.Consultar(
                    @"SELECT l.Titulo, u.Nombre
                      FROM Libros l
                      INNER JOIN Usuarios u ON u.Id = l.UsuarioId
                      WHERE l.Id = @Id AND l.Disponible = 1 AND l.UsuarioId <> @UsuarioId",
                    new SqlParameter("@Id", Convert.ToInt32(Request.QueryString["libro"])),
                    new SqlParameter("@UsuarioId", Session["UsuarioId"]));

                if (libro.Rows.Count == 0)
                {
                    lblMensaje.Text = "Ese libro no está disponible.";
                    lblMensaje.Visible = true;
                    pnlPropuesta.Visible = false;
                    return;
                }

                litTitulo.Text = Server.HtmlEncode(libro.Rows[0]["Titulo"].ToString());
                litDueno.Text = Server.HtmlEncode(libro.Rows[0]["Nombre"].ToString());

                // 2. Mis libros disponibles para ofrecer
                ddlMisLibros.DataSource = Conexion.Consultar(
                    "SELECT Id, Titulo FROM Libros WHERE UsuarioId = @UsuarioId AND Disponible = 1 ORDER BY Titulo",
                    new SqlParameter("@UsuarioId", Session["UsuarioId"]));
                ddlMisLibros.DataTextField = "Titulo";
                ddlMisLibros.DataValueField = "Id";
                ddlMisLibros.DataBind();
                ddlMisLibros.Items.Insert(0, new ListItem("Selecciona...", ""));
            }
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // La propuesta empieza como "Pendiente" hasta que el otro padre responda
            Conexion.Ejecutar(
                @"INSERT INTO Intercambios (LibroSolicitadoId, LibroOfrecidoId, SolicitanteId, Estado, Fecha)
                  VALUES (@Solicitado, @Ofrecido, @UsuarioId, 'Pendiente', GETDATE())",
                new SqlParameter("@Solicitado", Convert.ToInt32(Request.QueryString["libro"])),
                new SqlParameter("@Ofrecido", ddlMisLibros.SelectedValue),
                new SqlParameter("@UsuarioId", Session["UsuarioId"]));

            Response.Redirect("Intercambios.aspx");
        }
    }
}
