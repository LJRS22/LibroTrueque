using System;
using System.Data.SqlClient;
using System.Web.UI;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    public partial class Registro : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Si ya inició sesión no tiene sentido registrarse otra vez
            if (Session["UsuarioId"] != null)
            {
                Response.Redirect("~/Catalogo.aspx");
            }
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validación del lado del servidor (por si el navegador no ejecutó la del cliente)
            if (!Page.IsValid) return;

            string nombre = txtNombre.Text.Trim();
            string correo = txtCorreo.Text.Trim().ToLower();
            string telefono = txtTelefono.Text.Trim();

            if (nombre.Length == 0)
            {
                MostrarError("Escribe tu nombre.");
                return;
            }

            // El correo no puede estar repetido
            int existe = Convert.ToInt32(Conexion.ValorUnico(
                "SELECT COUNT(*) FROM Usuarios WHERE Correo = @Correo",
                new SqlParameter("@Correo", correo)));

            if (existe > 0)
            {
                MostrarError("Ya existe una cuenta con ese correo.");
                return;
            }

            // Se inserta el usuario y se obtiene su Id nuevo con SCOPE_IDENTITY()
            object nuevoId = Conexion.ValorUnico(
                @"INSERT INTO Usuarios (Nombre, Correo, Telefono, Contrasena)
                  VALUES (@Nombre, @Correo, @Telefono, @Contrasena);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@Nombre", nombre),
                new SqlParameter("@Correo", correo),
                new SqlParameter("@Telefono", telefono),
                new SqlParameter("@Contrasena", Seguridad.HashContrasena(txtContrasena.Text)));

            // Queda con la sesión iniciada
            Session["UsuarioId"] = Convert.ToInt32(nuevoId);
            Session["Nombre"] = nombre;
            Response.Redirect("~/MisLibros.aspx?bienvenida=1");
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.Visible = true;
        }
    }
}
