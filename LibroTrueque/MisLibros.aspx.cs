using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    /// <summary>
    /// Mis libros disponibles: agregar, ver, editar y eliminar.
    /// Cada consulta filtra por UsuarioId para que un padre solo pueda tocar sus propios libros.
    /// </summary>
    public partial class MisLibros : PaginaSegura
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Listas.LlenarGrados(ddlGrado, "Selecciona...");
                Listas.LlenarEstados(ddlEstado);
                CargarLibros();

                if (Request.QueryString["bienvenida"] == "1")
                {
                    MostrarMensaje("¡Bienvenido! Ya puedes subir los libros que tienes disponibles.", true);
                }
            }
        }

        private void CargarLibros()
        {
            DataTable libros = Conexion.Consultar(
                @"SELECT Id, Titulo, Materia, Grado, Editorial, EstadoFisico, Disponible
                  FROM Libros
                  WHERE UsuarioId = @UsuarioId
                  ORDER BY Disponible DESC, Titulo",
                new SqlParameter("@UsuarioId", UsuarioId));

            rptLibros.DataSource = libros;
            rptLibros.DataBind();
            pnlVacio.Visible = libros.Rows.Count == 0;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // Parámetros comunes para agregar y editar
            SqlParameter[] parametros =
            {
                new SqlParameter("@UsuarioId", UsuarioId),
                new SqlParameter("@Titulo", txtTitulo.Text.Trim()),
                new SqlParameter("@Materia", txtMateria.Text.Trim()),
                new SqlParameter("@Grado", ddlGrado.SelectedValue),
                new SqlParameter("@Editorial", txtEditorial.Text.Trim()),
                new SqlParameter("@EstadoFisico", ddlEstado.SelectedValue)
            };

            if (hfLibroId.Value == "")
            {
                // Agregar un libro nuevo (Disponible = 1 por defecto)
                Conexion.Ejecutar(
                    @"INSERT INTO Libros (UsuarioId, Titulo, Materia, Grado, Editorial, EstadoFisico, Disponible)
                      VALUES (@UsuarioId, @Titulo, @Materia, @Grado, @Editorial, @EstadoFisico, 1)",
                    parametros);
                MostrarMensaje("Libro agregado.", true);
            }
            else
            {
                // Editar: solo si el libro es mío y todavía no fue intercambiado
                SqlParameter[] conId = new SqlParameter[parametros.Length + 1];
                parametros.CopyTo(conId, 0);
                conId[parametros.Length] = new SqlParameter("@Id", Convert.ToInt32(hfLibroId.Value));

                int filas = Conexion.Ejecutar(
                    @"UPDATE Libros
                      SET Titulo = @Titulo, Materia = @Materia, Grado = @Grado,
                          Editorial = @Editorial, EstadoFisico = @EstadoFisico
                      WHERE Id = @Id AND UsuarioId = @UsuarioId AND Disponible = 1",
                    conId);

                if (filas > 0)
                    MostrarMensaje("Libro actualizado.", true);
                else
                    MostrarMensaje("No se pudo editar el libro (puede que ya esté intercambiado).", false);
            }

            LimpiarFormulario();
            CargarLibros();
        }

        protected void rptLibros_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int libroId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Editar")
            {
                CargarParaEditar(libroId);
            }
            else if (e.CommandName == "Eliminar")
            {
                EliminarLibro(libroId);
                LimpiarFormulario();
                CargarLibros();
            }
        }

        /// <summary>
        /// Pasa los datos del libro al formulario para editarlo.
        /// </summary>
        private void CargarParaEditar(int libroId)
        {
            DataTable tabla = Conexion.Consultar(
                @"SELECT Titulo, Materia, Grado, Editorial, EstadoFisico
                  FROM Libros
                  WHERE Id = @Id AND UsuarioId = @UsuarioId AND Disponible = 1",
                new SqlParameter("@Id", libroId),
                new SqlParameter("@UsuarioId", UsuarioId));

            if (tabla.Rows.Count == 0) return;

            DataRow fila = tabla.Rows[0];
            hfLibroId.Value = libroId.ToString();
            txtTitulo.Text = fila["Titulo"].ToString();
            txtMateria.Text = fila["Materia"].ToString();
            txtEditorial.Text = fila["Editorial"].ToString();
            SeleccionarValor(ddlGrado, fila["Grado"].ToString());
            SeleccionarValor(ddlEstado, fila["EstadoFisico"].ToString());

            litTituloFormulario.Text = "Editar libro";
            btnGuardar.Text = "Guardar cambios";
            btnCancelar.Visible = true;
        }

        /// <summary>
        /// Elimina un libro mío que no haya sido intercambiado.
        /// Antes se borran sus propuestas pendientes o rechazadas, porque la tabla
        /// Intercambios tiene una llave foránea hacia Libros.
        /// Se usa una transacción para que se haga todo o nada.
        /// </summary>
        private void EliminarLibro(int libroId)
        {
            using (SqlConnection con = Conexion.Abrir())
            using (SqlTransaction tran = con.BeginTransaction())
            {
                try
                {
                    SqlCommand cmdPropuestas = new SqlCommand(
                        @"DELETE FROM Intercambios
                          WHERE (LibroSolicitadoId = @Id OR LibroOfrecidoId = @Id)
                            AND Estado <> 'Aceptado'
                            AND EXISTS (SELECT 1 FROM Libros
                                        WHERE Id = @Id AND UsuarioId = @UsuarioId AND Disponible = 1)", con, tran);
                    cmdPropuestas.Parameters.AddWithValue("@Id", libroId);
                    cmdPropuestas.Parameters.AddWithValue("@UsuarioId", UsuarioId);
                    cmdPropuestas.ExecuteNonQuery();

                    SqlCommand cmdLibro = new SqlCommand(
                        "DELETE FROM Libros WHERE Id = @Id AND UsuarioId = @UsuarioId AND Disponible = 1",
                        con, tran);
                    cmdLibro.Parameters.AddWithValue("@Id", libroId);
                    cmdLibro.Parameters.AddWithValue("@UsuarioId", UsuarioId);
                    int filas = cmdLibro.ExecuteNonQuery();

                    tran.Commit();

                    if (filas > 0)
                        MostrarMensaje("Libro eliminado.", true);
                    else
                        MostrarMensaje("No se puede eliminar un libro que ya fue intercambiado.", false);
                }
                catch (SqlException)
                {
                    tran.Rollback();
                    MostrarMensaje("No se pudo eliminar el libro.", false);
                }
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
            btnGuardar.Text = "Agregar libro";
            btnCancelar.Visible = false;
        }

        private static void SeleccionarValor(DropDownList lista, string valor)
        {
            ListItem item = lista.Items.FindByValue(valor);
            if (item != null)
            {
                lista.ClearSelection();
                item.Selected = true;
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
