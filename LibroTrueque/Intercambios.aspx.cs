using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    /// <summary>
    /// Mis intercambios: propuestas que recibí y propuestas que envié.
    /// </summary>
    public partial class Intercambios : PaginaSegura
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["enviada"] == "1")
                {
                    MostrarMensaje("Propuesta enviada. Te avisaremos aquí cuando el otro padre responda.", true);
                }
                CargarPropuestas();
            }
        }

        private void CargarPropuestas()
        {
            // RECIBIDAS: el libro solicitado es mío. El "otro" es quien hizo la propuesta.
            // El teléfono solo se trae de la base de datos si la propuesta fue aceptada.
            DataTable recibidas = Conexion.Consultar(
                @"SELECT i.Id, i.Estado, i.Fecha,
                         ls.Titulo AS TituloSolicitado,
                         lo.Titulo AS TituloOfrecido, lo.Grado AS GradoOfrecido, lo.EstadoFisico AS EstadoOfrecido,
                         u.Nombre AS OtroNombre,
                         CASE WHEN i.Estado = 'Aceptado' THEN u.Telefono ELSE '' END AS OtroTelefono
                  FROM Intercambios i
                  INNER JOIN Libros ls ON ls.Id = i.LibroSolicitadoId
                  INNER JOIN Libros lo ON lo.Id = i.LibroOfrecidoId
                  INNER JOIN Usuarios u ON u.Id = i.SolicitanteId
                  WHERE ls.UsuarioId = @UsuarioId
                  ORDER BY CASE WHEN i.Estado = 'Pendiente' THEN 0 ELSE 1 END, i.Fecha DESC",
                new SqlParameter("@UsuarioId", UsuarioId));

            rptRecibidas.DataSource = recibidas;
            rptRecibidas.DataBind();
            pnlSinRecibidas.Visible = recibidas.Rows.Count == 0;

            // ENVIADAS: yo soy el solicitante. El "otro" es el dueño del libro que pedí.
            DataTable enviadas = Conexion.Consultar(
                @"SELECT i.Id, i.Estado, i.Fecha,
                         ls.Titulo AS TituloSolicitado,
                         lo.Titulo AS TituloOfrecido,
                         u.Nombre AS OtroNombre,
                         CASE WHEN i.Estado = 'Aceptado' THEN u.Telefono ELSE '' END AS OtroTelefono
                  FROM Intercambios i
                  INNER JOIN Libros ls ON ls.Id = i.LibroSolicitadoId
                  INNER JOIN Libros lo ON lo.Id = i.LibroOfrecidoId
                  INNER JOIN Usuarios u ON u.Id = ls.UsuarioId
                  WHERE i.SolicitanteId = @UsuarioId
                  ORDER BY CASE WHEN i.Estado = 'Pendiente' THEN 0 ELSE 1 END, i.Fecha DESC",
                new SqlParameter("@UsuarioId", UsuarioId));

            rptEnviadas.DataSource = enviadas;
            rptEnviadas.DataBind();
            pnlSinEnviadas.Visible = enviadas.Rows.Count == 0;
        }

        protected void rptRecibidas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int intercambioId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Aceptar")
            {
                AceptarPropuesta(intercambioId);
            }
            else if (e.CommandName == "Rechazar")
            {
                RechazarPropuesta(intercambioId);
            }

            CargarPropuestas();
        }

        /// <summary>
        /// Acepta una propuesta recibida. Todo se hace dentro de una transacción:
        ///  1. Se comprueba que la propuesta esté pendiente y que el libro pedido sea mío.
        ///  2. Los dos libros pasan a intercambiados (Disponible = 0), solo si siguen disponibles.
        ///  3. La propuesta pasa a "Aceptado".
        ///  4. Las demás propuestas pendientes con esos libros se rechazan solas.
        /// Si algo falla, se deshace todo (Rollback).
        /// </summary>
        private void AceptarPropuesta(int intercambioId)
        {
            using (SqlConnection con = Conexion.Abrir())
            using (SqlTransaction tran = con.BeginTransaction())
            {
                try
                {
                    // 1. Buscar la propuesta (UPDLOCK evita que dos personas la acepten al mismo tiempo)
                    SqlCommand cmdBuscar = new SqlCommand(
                        @"SELECT i.LibroSolicitadoId, i.LibroOfrecidoId
                          FROM Intercambios i WITH (UPDLOCK)
                          INNER JOIN Libros ls ON ls.Id = i.LibroSolicitadoId
                          WHERE i.Id = @Id AND i.Estado = 'Pendiente' AND ls.UsuarioId = @UsuarioId",
                        con, tran);
                    cmdBuscar.Parameters.AddWithValue("@Id", intercambioId);
                    cmdBuscar.Parameters.AddWithValue("@UsuarioId", UsuarioId);

                    int libroSolicitado, libroOfrecido;
                    using (SqlDataReader lector = cmdBuscar.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            lector.Close();
                            tran.Rollback();
                            MostrarMensaje("Esa propuesta ya no está pendiente.", false);
                            return;
                        }
                        libroSolicitado = lector.GetInt32(0);
                        libroOfrecido = lector.GetInt32(1);
                    }

                    // 2. Marcar los dos libros como intercambiados (solo si siguen disponibles)
                    SqlCommand cmdLibros = new SqlCommand(
                        @"UPDATE Libros SET Disponible = 0
                          WHERE Id IN (@Solicitado, @Ofrecido) AND Disponible = 1",
                        con, tran);
                    cmdLibros.Parameters.AddWithValue("@Solicitado", libroSolicitado);
                    cmdLibros.Parameters.AddWithValue("@Ofrecido", libroOfrecido);

                    if (cmdLibros.ExecuteNonQuery() != 2)
                    {
                        // Uno de los libros ya se intercambió con otra persona
                        tran.Rollback();
                        MostrarMensaje("No se pudo aceptar: uno de los libros ya no está disponible.", false);
                        return;
                    }

                    // 3. Aceptar esta propuesta
                    SqlCommand cmdAceptar = new SqlCommand(
                        "UPDATE Intercambios SET Estado = 'Aceptado' WHERE Id = @Id", con, tran);
                    cmdAceptar.Parameters.AddWithValue("@Id", intercambioId);
                    cmdAceptar.ExecuteNonQuery();

                    // 4. Rechazar las otras propuestas pendientes que usan alguno de esos libros
                    SqlCommand cmdOtras = new SqlCommand(
                        @"UPDATE Intercambios SET Estado = 'Rechazado'
                          WHERE Estado = 'Pendiente' AND Id <> @Id
                            AND (LibroSolicitadoId IN (@Solicitado, @Ofrecido)
                                 OR LibroOfrecidoId IN (@Solicitado, @Ofrecido))",
                        con, tran);
                    cmdOtras.Parameters.AddWithValue("@Id", intercambioId);
                    cmdOtras.Parameters.AddWithValue("@Solicitado", libroSolicitado);
                    cmdOtras.Parameters.AddWithValue("@Ofrecido", libroOfrecido);
                    cmdOtras.ExecuteNonQuery();

                    tran.Commit();
                    MostrarMensaje("¡Intercambio aceptado! Ya puedes ver el teléfono del otro padre para ponerse de acuerdo.", true);
                }
                catch (SqlException)
                {
                    tran.Rollback();
                    MostrarMensaje("Ocurrió un error al aceptar la propuesta.", false);
                }
            }
        }

        /// <summary>
        /// Rechaza una propuesta recibida que esté pendiente.
        /// Se comprueba que el libro pedido sea mío para que nadie rechace propuestas ajenas.
        /// </summary>
        private void RechazarPropuesta(int intercambioId)
        {
            int filas = Conexion.Ejecutar(
                @"UPDATE Intercambios SET Estado = 'Rechazado'
                  WHERE Id = @Id AND Estado = 'Pendiente'
                    AND LibroSolicitadoId IN (SELECT Id FROM Libros WHERE UsuarioId = @UsuarioId)",
                new SqlParameter("@Id", intercambioId),
                new SqlParameter("@UsuarioId", UsuarioId));

            if (filas > 0)
                MostrarMensaje("Propuesta rechazada.", true);
            else
                MostrarMensaje("Esa propuesta ya no está pendiente.", false);
        }

        /// <summary>
        /// Devuelve la etiqueta de color según el estado de la propuesta.
        /// Se usa desde el .aspx dentro de los Repeater.
        /// </summary>
        protected string Etiqueta(string estado)
        {
            switch (estado)
            {
                case "Aceptado": return "<span class='etiqueta etiqueta-verde'>Aceptado</span>";
                case "Rechazado": return "<span class='etiqueta etiqueta-roja'>Rechazado</span>";
                default: return "<span class='etiqueta etiqueta-naranja'>Pendiente</span>";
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
