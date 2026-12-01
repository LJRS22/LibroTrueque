using System;
using System.Data;
using System.Data.SqlClient;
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
