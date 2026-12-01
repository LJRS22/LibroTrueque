using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    /// <summary>
    /// Proponer intercambio: en un libro de otro padre, elijo cuál de mis libros ofrezco a cambio.
    /// Se llega desde el catálogo con Proponer.aspx?libro=Id
    /// </summary>
    public partial class Proponer : PaginaSegura
    {
        // Id del libro que quiero (viene en la dirección)
        private int LibroSolicitadoId
        {
            get
            {
                int id;
                return int.TryParse(Request.QueryString["libro"], out id) ? id : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!CargarLibroSolicitado()) return;
                CargarMisLibros();
            }
        }

        /// <summary>
        /// Muestra el libro que quiero. Devuelve false si no se puede proponer.
        /// </summary>
        private bool CargarLibroSolicitado()
        {
            DataTable tabla = Conexion.Consultar(
                @"SELECT l.Titulo, l.Materia, l.Grado, l.Editorial, l.EstadoFisico, u.Nombre AS Dueno
                  FROM Libros l
                  INNER JOIN Usuarios u ON u.Id = l.UsuarioId
                  WHERE l.Id = @Id AND l.Disponible = 1 AND l.UsuarioId <> @UsuarioId",
                new SqlParameter("@Id", LibroSolicitadoId),
                new SqlParameter("@UsuarioId", UsuarioId));

            if (tabla.Rows.Count == 0)
            {
                MostrarError("Ese libro no existe, ya fue intercambiado o es tuyo.");
                pnlPropuesta.Visible = false;
                return false;
            }

            DataRow fila = tabla.Rows[0];
            litTitulo.Text = Server.HtmlEncode(fila["Titulo"].ToString());
            litDetalle.Text = Server.HtmlEncode(string.Format("{0} · {1} · {2} · Estado: {3}",
                fila["Materia"], fila["Grado"], fila["Editorial"], fila["EstadoFisico"]));
            litDueno.Text = Server.HtmlEncode(fila["Dueno"].ToString());

            if (YaExistePropuesta())
            {
                MostrarError("Ya enviaste una propuesta por este libro. Espera la respuesta en Mis intercambios.");
                pnlOfrecer.Visible = false;
                return false;
            }
            return true;
        }

        /// <summary>
        /// Llena la lista con mis libros disponibles.
        /// </summary>
        private void CargarMisLibros()
        {
            DataTable misLibros = Conexion.Consultar(
                @"SELECT Id, Titulo + ' (' + Grado + ', ' + EstadoFisico + ')' AS Texto
                  FROM Libros
                  WHERE UsuarioId = @UsuarioId AND Disponible = 1
                  ORDER BY Titulo",
                new SqlParameter("@UsuarioId", UsuarioId));

            if (misLibros.Rows.Count == 0)
            {
                pnlOfrecer.Visible = false;
                pnlSinLibros.Visible = true;
                return;
            }

            ddlMisLibros.DataSource = misLibros;
            ddlMisLibros.DataTextField = "Texto";
            ddlMisLibros.DataValueField = "Id";
            ddlMisLibros.DataBind();
            ddlMisLibros.Items.Insert(0, new ListItem("Selecciona...", ""));
        }

        private bool YaExistePropuesta()
        {
            int cantidad = Convert.ToInt32(Conexion.ValorUnico(
                @"SELECT COUNT(*) FROM Intercambios
                  WHERE LibroSolicitadoId = @Libro AND SolicitanteId = @UsuarioId AND Estado = 'Pendiente'",
                new SqlParameter("@Libro", LibroSolicitadoId),
                new SqlParameter("@UsuarioId", UsuarioId)));
            return cantidad > 0;
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int libroOfrecidoId = Convert.ToInt32(ddlMisLibros.SelectedValue);

            // Se vuelve a comprobar todo en el servidor antes de guardar:
            // el libro que quiero sigue disponible y no es mío, el que ofrezco es mío y está disponible,
            // y no hay otra propuesta pendiente igual.
            if (YaExistePropuesta())
            {
                MostrarError("Ya enviaste una propuesta por este libro.");
                return;
            }

            int filas = Conexion.Ejecutar(
                @"INSERT INTO Intercambios (LibroSolicitadoId, LibroOfrecidoId, SolicitanteId, Estado, Fecha)
                  SELECT @Solicitado, @Ofrecido, @UsuarioId, 'Pendiente', GETDATE()
                  WHERE EXISTS (SELECT 1 FROM Libros WHERE Id = @Solicitado AND Disponible = 1 AND UsuarioId <> @UsuarioId)
                    AND EXISTS (SELECT 1 FROM Libros WHERE Id = @Ofrecido AND Disponible = 1 AND UsuarioId = @UsuarioId)",
                new SqlParameter("@Solicitado", LibroSolicitadoId),
                new SqlParameter("@Ofrecido", libroOfrecidoId),
                new SqlParameter("@UsuarioId", UsuarioId));

            if (filas == 0)
            {
                MostrarError("No se pudo enviar la propuesta: alguno de los libros ya no está disponible.");
                return;
            }

            Response.Redirect("~/Intercambios.aspx?enviada=1");
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.Visible = true;
        }
    }
}
