using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    /// <summary>
    /// Libros que necesito: agregar, ver y eliminar los libros que busco.
    /// </summary>
    public partial class Necesito : PaginaSegura
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Listas.LlenarGrados(ddlGrado, "Selecciona...");
                CargarLista();
            }
        }

        private void CargarLista()
        {
            // Para cada libro que necesito se cuenta cuántos libros disponibles
            // de OTROS padres tienen un título parecido.
            DataTable tabla = Conexion.Consultar(
                @"SELECT n.Id, n.Titulo, n.Materia, n.Grado,
                         (SELECT COUNT(*) FROM Libros l
                          WHERE l.Disponible = 1
                            AND l.UsuarioId <> n.UsuarioId
                            AND l.Titulo LIKE '%' + n.Titulo + '%') AS Coincidencias
                  FROM LibrosNecesitados n
                  WHERE n.UsuarioId = @UsuarioId
                  ORDER BY n.Titulo",
                new SqlParameter("@UsuarioId", UsuarioId));

            rptNecesito.DataSource = tabla;
            rptNecesito.DataBind();
            pnlVacio.Visible = tabla.Rows.Count == 0;
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            Conexion.Ejecutar(
                @"INSERT INTO LibrosNecesitados (UsuarioId, Titulo, Materia, Grado)
                  VALUES (@UsuarioId, @Titulo, @Materia, @Grado)",
                new SqlParameter("@UsuarioId", UsuarioId),
                new SqlParameter("@Titulo", txtTitulo.Text.Trim()),
                new SqlParameter("@Materia", txtMateria.Text.Trim()),
                new SqlParameter("@Grado", ddlGrado.SelectedValue));

            txtTitulo.Text = "";
            txtMateria.Text = "";
            ddlGrado.SelectedIndex = 0;
            MostrarMensaje("Libro agregado a tu lista.", true);
            CargarLista();
        }

        protected void rptNecesito_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Eliminar")
            {
                // Se filtra también por UsuarioId para no borrar registros de otro padre
                Conexion.Ejecutar(
                    "DELETE FROM LibrosNecesitados WHERE Id = @Id AND UsuarioId = @UsuarioId",
                    new SqlParameter("@Id", Convert.ToInt32(e.CommandArgument)),
                    new SqlParameter("@UsuarioId", UsuarioId));

                MostrarMensaje("Libro quitado de tu lista.", true);
                CargarLista();
            }
        }

        private void MostrarMensaje(string texto, bool exito)
        {
            lblMensaje.Text = texto;
            lblMensaje.CssClass = exito ? "alerta alerta-exito" : "alerta alerta-error";
            lblMensaje.Visible = true;
        }
    }
}
