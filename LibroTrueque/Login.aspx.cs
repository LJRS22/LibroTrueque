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
            // Viene de Registro.aspx después de crear la cuenta
            if (!IsPostBack && Request.QueryString["registrado"] == "1")
            {
                lblMensaje.Text = "Cuenta creada. Ya puedes iniciar sesión.";
                lblMensaje.CssClass = "alerta alerta-exito";
                lblMensaje.Visible = true;
            }
        }

        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            // Validación del lado del servidor
            if (!Page.IsValid) return;

            // Se busca un usuario con ese correo y esa contraseña (guardada como hash)
            DataTable tabla = Conexion.Consultar(
                "SELECT Id, Nombre FROM Usuarios WHERE Correo = @Correo AND Contrasena = @Contrasena",
                new SqlParameter("@Correo", txtCorreo.Text.Trim()),
                new SqlParameter("@Contrasena", Seguridad.HashContrasena(txtContrasena.Text)));

            if (tabla.Rows.Count == 0)
            {
                lblMensaje.Text = "Correo o contraseña incorrectos.";
                lblMensaje.CssClass = "alerta alerta-error";
                lblMensaje.Visible = true;
                return;
            }

            // Se guardan los datos del padre en la sesión
            Session["UsuarioId"] = Convert.ToInt32(tabla.Rows[0]["Id"]);
            Session["Nombre"] = tabla.Rows[0]["Nombre"].ToString();
            Response.Redirect("Catalogo.aspx");
        }
    }
}
