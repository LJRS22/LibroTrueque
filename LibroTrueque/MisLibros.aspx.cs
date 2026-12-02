using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    /// <summary>
    /// Mis libros disponibles: agregar, ver, editar y eliminar.
    /// Todas las consultas filtran por UsuarioId para que cada padre solo toque sus libros.
    /// </summary>
    public partial class MisLibros : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Si no inició sesión, se manda al login
            if (Session["UsuarioId"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                CargarLibros();
            }
        }

        private void CargarLibros()
        {
            // EstadoTexto: "Disponible" o "Intercambiado" según la columna Disponible
            rptLibros.DataSource = Conexion.Consultar(
                @"SELECT Id, Titulo, Materia, Grado, Editorial, EstadoFisico, Disponible,
                         CASE WHEN Disponible = 1 THEN 'Disponible' ELSE 'Intercambiado' END AS EstadoTexto
                  FROM Libros
                  WHERE UsuarioId = @UsuarioId
                  ORDER BY Titulo",
                new SqlParameter("@UsuarioId", Session["UsuarioId"]));
            rptLibros.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (hfLibroId.Value == "")
            {
                // Libro nuevo
                Conexion.Ejecutar(
                    @"INSERT INTO Libros (UsuarioId, Titulo, Materia, Grado, Editorial, EstadoFisico, Disponible)
                      VALUES (@UsuarioId, @Titulo, @Materia, @Grado, @Editorial, @EstadoFisico, 1)",
                    new SqlParameter("@UsuarioId", Session["UsuarioId"]),
                    new SqlParameter("@Titulo", txtTitulo.Text.Trim()),
                    new SqlParameter("@Materia", txtMateria.Text.Trim()),
                    new SqlParameter("@Grado", ddlGrado.SelectedValue),
                    new SqlParameter("@Editorial", txtEditorial.Text.Trim()),
                    new SqlParameter("@EstadoFisico", ddlEstado.SelectedValue));
                MostrarMensaje("Libro agregado.");
            }
            else
            {
                // Editar el libro cuyo Id está guardado en el HiddenField
                Conexion.Ejecutar(
                    @"UPDATE Libros
                      SET Titulo = @Titulo, Materia = @Materia, Grado = @Grado,
                          Editorial = @Editorial, EstadoFisico = @EstadoFisico
                      WHERE Id = @Id AND UsuarioId = @UsuarioId",
                    new SqlParameter("@Titulo", txtTitulo.Text.Trim()),
                    new SqlParameter("@Materia", txtMateria.Text.Trim()),
                    new SqlParameter("@Grado", ddlGrado.SelectedValue),
                    new SqlParameter("@Editorial", txtEditorial.Text.Trim()),
                    new SqlParameter("@EstadoFisico", ddlEstado.SelectedValue),
                    new SqlParameter("@Id", hfLibroId.Value),
                    new SqlParameter("@UsuarioId", Session["UsuarioId"]));
                MostrarMensaje("Libro actualizado.");
            }

            LimpiarFormulario();
            CargarLibros();
        }

        // Se ejecuta al pulsar Editar o Eliminar en un libro de la lista
        protected void rptLibros_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string libroId = e.CommandArgument.ToString();

            if (e.CommandName == "Editar")
            {
                // Se pasan los datos del libro al formulario
                DataTable tabla = Conexion.Consultar(
                    "SELECT * FROM Libros WHERE Id = @Id AND UsuarioId = @UsuarioId",
                    new SqlParameter("@Id", libroId),
                    new SqlParameter("@UsuarioId", Session["UsuarioId"]));

                DataRow fila = tabla.Rows[0];
                hfLibroId.Value = libroId;
                txtTitulo.Text = fila["Titulo"].ToString();
                txtMateria.Text = fila["Materia"].ToString();
                ddlGrado.SelectedValue = fila["Grado"].ToString();
                txtEditorial.Text = fila["Editorial"].ToString();
                ddlEstado.SelectedValue = fila["EstadoFisico"].ToString();
                litTituloFormulario.Text = "Editar libro";
            }
            else if (e.CommandName == "Eliminar")
            {
                // Primero se borran las propuestas donde aparece el libro,
                // porque la tabla Intercambios tiene llave foránea hacia Libros
                Conexion.Ejecutar(
                    "DELETE FROM Intercambios WHERE LibroSolicitadoId = @Id OR LibroOfrecidoId = @Id",
                    new SqlParameter("@Id", libroId));

                Conexion.Ejecutar(
                    "DELETE FROM Libros WHERE Id = @Id AND UsuarioId = @UsuarioId",
                    new SqlParameter("@Id", libroId),
                    new SqlParameter("@UsuarioId", Session["UsuarioId"]));

                MostrarMensaje("Libro eliminado.");
                LimpiarFormulario();
                CargarLibros();
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            hfLibroId.Value = "";
            txtTitulo.Text = "";
            txtMateria.Text = "";
            txtEditorial.Text = "";
            ddlGrado.SelectedIndex = 0;
            ddlEstado.SelectedIndex = 0;
            litTituloFormulario.Text = "Agregar libro";
        }

        private void MostrarMensaje(string texto)
        {
            lblMensaje.Text = texto;
            lblMensaje.CssClass = "alerta alerta-exito";
            lblMensaje.Visible = true;
        }
    }
}
