using System;
using System.Data;
using System.Data.SqlClient;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    /// <summary>
    /// Catálogo: libros disponibles de los demás padres, con búsqueda por título o grado.
    /// </summary>
    public partial class Catalogo : PaginaSegura
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Listas.LlenarGrados(ddlGrado, "Todos los grados");

                // Permite llegar ya filtrado desde "Libros que necesito" (Catalogo.aspx?titulo=...)
                if (Request.QueryString["titulo"] != null)
                {
                    txtBuscar.Text = Request.QueryString["titulo"];
                }
                Buscar();
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = "";
            ddlGrado.SelectedIndex = 0;
            Buscar();
        }

        private void Buscar()
        {
            string titulo = txtBuscar.Text.Trim();
            string grado = ddlGrado.SelectedValue;

            // Si un filtro viene vacío, esa condición no filtra nada (@Titulo = '' OR ...).
            // LoNecesito = 1 cuando el título coincide con alguno de mis libros necesitados.
            // YaPropuesto = 1 cuando ya le envié una propuesta pendiente por ese libro.
            DataTable tabla = Conexion.Consultar(
                @"SELECT l.Id, l.Titulo, l.Materia, l.Grado, l.Editorial, l.EstadoFisico,
                         u.Nombre AS Dueno,
                         CASE WHEN EXISTS (SELECT 1 FROM LibrosNecesitados n
                                           WHERE n.UsuarioId = @UsuarioId
                                             AND l.Titulo LIKE '%' + n.Titulo + '%')
                              THEN 1 ELSE 0 END AS LoNecesito,
                         CASE WHEN EXISTS (SELECT 1 FROM Intercambios i
                                           WHERE i.LibroSolicitadoId = l.Id
                                             AND i.SolicitanteId = @UsuarioId
                                             AND i.Estado = 'Pendiente')
                              THEN 1 ELSE 0 END AS YaPropuesto
                  FROM Libros l
                  INNER JOIN Usuarios u ON u.Id = l.UsuarioId
                  WHERE l.Disponible = 1
                    AND l.UsuarioId <> @UsuarioId
                    AND (@Titulo = '' OR l.Titulo LIKE '%' + @Titulo + '%')
                    AND (@Grado = '' OR l.Grado = @Grado)
                  ORDER BY LoNecesito DESC, l.Titulo",
                new SqlParameter("@UsuarioId", UsuarioId),
                new SqlParameter("@Titulo", titulo),
                new SqlParameter("@Grado", grado));

            rptCatalogo.DataSource = tabla;
            rptCatalogo.DataBind();

            pnlVacio.Visible = tabla.Rows.Count == 0;
            litResultado.Text = tabla.Rows.Count == 1
                ? "1 libro encontrado"
                : tabla.Rows.Count + " libros encontrados";
        }
    }
}
