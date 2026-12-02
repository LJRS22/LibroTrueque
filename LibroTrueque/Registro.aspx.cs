using System;
using System.Data.SqlClient;
using System.Web.UI;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    public partial class Registro : Page
    {
        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validación del lado del servidor (por si el navegador no ejecutó la del cliente)
            if (!Page.IsValid) return;

            // El correo no puede estar repetido
            int existe = Convert.ToInt32(Conexion.ValorUnico(
                "SELECT COUNT(*) FROM Usuarios WHERE Correo = @Correo",
                new SqlParameter("@Correo", txtCorreo.Text.Trim())));

            if (existe > 0)
            {
                lblMensaje.Text = "Ya existe una cuenta con ese correo.";
                lblMensaje.Visible = true;
                return;
            }

            Conexion.Ejecutar(
                @"INSERT INTO Usuarios (Nombre, Correo, Telefono, Contrasena)
                  VALUES (@Nombre, @Correo, @Telefono, @Contrasena)",
                new SqlParameter("@Nombre", txtNombre.Text.Trim()),
                new SqlParameter("@Correo", txtCorreo.Text.Trim()),
                new SqlParameter("@Telefono", txtTelefono.Text.Trim()),
                new SqlParameter("@Contrasena", Seguridad.HashContrasena(txtContrasena.Text)));

            Response.Redirect("Login.aspx?registrado=1");
        }
    }
}
