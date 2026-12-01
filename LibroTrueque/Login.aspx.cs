using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using LibroTrueque.Clases;

namespace LibroTrueque
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioId"] != null)
            {
                Response.Redirect("~/Catalogo.aspx");
            }
        }

        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // Se busca un usuario con ese correo y ese hash de contraseña
            DataTable tabla = Conexion.Consultar(
                @"SELECT Id, Nombre FROM Usuarios
                  WHERE Correo = @Correo AND Contrasena = @Contrasena",
                new SqlParameter("@Correo", txtCorreo.Text.Trim().ToLower()),
                new SqlParameter("@Contrasena", Seguridad.HashContrasena(txtContrasena.Text)));

            if (tabla.Rows.Count == 0)
            {
                // No se dice cuál de los dos está mal, por seguridad
                lblMensaje.Text = "Correo o contraseña incorrectos.";
                lblMensaje.Visible = true;
                return;
            }

            // Se guardan los datos del padre en la sesión
            Session["UsuarioId"] = Convert.ToInt32(tabla.Rows[0]["Id"]);
            Session["Nombre"] = tabla.Rows[0]["Nombre"].ToString();

            Response.Redirect(PaginaDeRegreso());
        }

        /// <summary>
        /// Devuelve la página a la que el usuario quería ir antes de iniciar sesión.
        /// Solo se aceptan direcciones de este mismo sitio (empiezan con "/" pero no con "//").
        /// </summary>
        private string PaginaDeRegreso()
        {
            string volver = Request.QueryString["volver"];
            if (!string.IsNullOrEmpty(volver) && volver.StartsWith("/") && !volver.StartsWith("//") && !volver.Contains("\\"))
            {
                return volver;
            }
            return "~/Catalogo.aspx";
        }
    }
}
