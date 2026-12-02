using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    /// <summary>
    /// Libros que necesito: agregar, ver y eliminar los libros que busco.
    /// </summary>
    public partial class Necesito : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                CargarLista();
            }
        }

        private void CargarLista()
        {
            rptNecesito.DataSource = Conexion.Consultar(
                "SELECT Id, Titulo, Materia, Grado FROM LibrosNecesitados WHERE UsuarioId = @UsuarioId ORDER BY Titulo",
                new SqlParameter("@UsuarioId", Session["UsuarioId"]));
            rptNecesito.DataBind();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            Conexion.Ejecutar(
                @"INSERT INTO LibrosNecesitados (UsuarioId, Titulo, Materia, Grado)
                  VALUES (@UsuarioId, @Titulo, @Materia, @Grado)",
                new SqlParameter("@UsuarioId", Session["UsuarioId"]),
                new SqlParameter("@Titulo", txtTitulo.Text.Trim()),
                new SqlParameter("@Materia", txtMateria.Text.Trim()),
                new SqlParameter("@Grado", ddlGrado.SelectedValue));

            txtTitulo.Text = "";
            txtMateria.Text = "";
            ddlGrado.SelectedIndex = 0;
            CargarLista();
        }

        protected void rptNecesito_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Eliminar")
            {
                Conexion.Ejecutar(
                    "DELETE FROM LibrosNecesitados WHERE Id = @Id AND UsuarioId = @UsuarioId",
                    new SqlParameter("@Id", e.CommandArgument.ToString()),
                    new SqlParameter("@UsuarioId", Session["UsuarioId"]));
                CargarLista();
            }
        }
    }
}
