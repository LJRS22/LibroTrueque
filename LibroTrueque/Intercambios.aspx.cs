using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    /// <summary>
    /// Mis intercambios: propuestas que recibí (puedo aceptar o rechazar) y propuestas que envié.
    /// </summary>
    public partial class Intercambios : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                CargarPropuestas();
            }
        }

        private void CargarPropuestas()
        {
            // RECIBIDAS: el libro solicitado es mío. El "otro" padre es el que hizo la propuesta.
            rptRecibidas.DataSource = Conexion.Consultar(
                @"SELECT i.Id, i.Estado, ls.Titulo AS TituloSolicitado, lo.Titulo AS TituloOfrecido,
                         u.Nombre AS OtroNombre, u.Telefono AS OtroTelefono
                  FROM Intercambios i
                  INNER JOIN Libros ls ON ls.Id = i.LibroSolicitadoId
                  INNER JOIN Libros lo ON lo.Id = i.LibroOfrecidoId
                  INNER JOIN Usuarios u ON u.Id = i.SolicitanteId
                  WHERE ls.UsuarioId = @UsuarioId
                  ORDER BY i.Fecha DESC",
                new SqlParameter("@UsuarioId", Session["UsuarioId"]));
            rptRecibidas.DataBind();

            // ENVIADAS: yo hice la propuesta. El "otro" padre es el dueño del libro que pedí.
            rptEnviadas.DataSource = Conexion.Consultar(
                @"SELECT i.Id, i.Estado, ls.Titulo AS TituloSolicitado, lo.Titulo AS TituloOfrecido,
                         u.Nombre AS OtroNombre, u.Telefono AS OtroTelefono
                  FROM Intercambios i
                  INNER JOIN Libros ls ON ls.Id = i.LibroSolicitadoId
                  INNER JOIN Libros lo ON lo.Id = i.LibroOfrecidoId
                  INNER JOIN Usuarios u ON u.Id = ls.UsuarioId
                  WHERE i.SolicitanteId = @UsuarioId
                  ORDER BY i.Fecha DESC",
                new SqlParameter("@UsuarioId", Session["UsuarioId"]));
            rptEnviadas.DataBind();
        }

        // Se ejecuta al pulsar Aceptar o Rechazar en una propuesta recibida
        protected void rptRecibidas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string intercambioId = e.CommandArgument.ToString();

            if (e.CommandName == "Aceptar")
            {
                // 1. La propuesta pasa a "Aceptado", solo si los dos libros siguen disponibles
                int filas = Conexion.Ejecutar(
                    @"UPDATE Intercambios SET Estado = 'Aceptado'
                      WHERE Id = @Id AND Estado = 'Pendiente'
                        AND LibroSolicitadoId IN (SELECT Id FROM Libros WHERE Disponible = 1)
                        AND LibroOfrecidoId IN (SELECT Id FROM Libros WHERE Disponible = 1)",
                    new SqlParameter("@Id", intercambioId));

                if (filas == 0)
                {
                    MostrarMensaje("No se pudo aceptar: uno de los libros ya fue intercambiado.", false);
                }
                else
                {
                    // 2. Los dos libros pasan a "intercambiado" (Disponible = 0)
                    Conexion.Ejecutar(
                        @"UPDATE Libros SET Disponible = 0
                          WHERE Id = (SELECT LibroSolicitadoId FROM Intercambios WHERE Id = @Id)
                             OR Id = (SELECT LibroOfrecidoId FROM Intercambios WHERE Id = @Id)",
                        new SqlParameter("@Id", intercambioId));

                    MostrarMensaje("Intercambio aceptado. Ya puedes ver el teléfono del otro padre.", true);
                }
            }
            else if (e.CommandName == "Rechazar")
            {
                Conexion.Ejecutar(
                    "UPDATE Intercambios SET Estado = 'Rechazado' WHERE Id = @Id AND Estado = 'Pendiente'",
                    new SqlParameter("@Id", intercambioId));
                MostrarMensaje("Propuesta rechazada.", true);
            }

            CargarPropuestas();
        }

        private void MostrarMensaje(string texto, bool exito)
        {
            lblMensaje.Text = texto;
            lblMensaje.CssClass = exito ? "alerta alerta-exito" : "alerta alerta-error";
            lblMensaje.Visible = true;
        }
    }
}
