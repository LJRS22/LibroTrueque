using System;
using System.Data.SqlClient;
using System.Web.UI;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    /// <summary>
    /// Catálogo: libros disponibles de los demás padres, con búsqueda por título o grado.
    /// </summary>
    public partial class Catalogo : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                Buscar();   // al entrar se muestran todos
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void Buscar()
        {
            // LIKE '%texto%' encuentra los títulos que contienen lo escrito.
            // Si no se elige grado (@Grado = ''), no se filtra por grado.
            rptCatalogo.DataSource = Conexion.Consultar(
                @"SELECT l.Id, l.Titulo, l.Materia, l.Grado, l.Editorial, l.EstadoFisico, u.Nombre AS Dueno
                  FROM Libros l
                  INNER JOIN Usuarios u ON u.Id = l.UsuarioId
                  WHERE l.Disponible = 1
                    AND l.UsuarioId <> @UsuarioId
                    AND l.Titulo LIKE @Titulo
                    AND (@Grado = '' OR l.Grado = @Grado)
                  ORDER BY l.Titulo",
                new SqlParameter("@UsuarioId", Session["UsuarioId"]),
                new SqlParameter("@Titulo", "%" + txtBuscar.Text.Trim() + "%"),
                new SqlParameter("@Grado", ddlGrado.SelectedValue));
            rptCatalogo.DataBind();
        }
    }
}
