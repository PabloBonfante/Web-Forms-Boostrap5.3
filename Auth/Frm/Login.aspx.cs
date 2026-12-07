using Auth.Seguridad;
using System;
using System.Web.UI;

namespace Auth.Frm
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Si ya está autenticado, no tiene sentido mostrar el login
            if (!IsPostBack && AuthManager.IsAuthenticated())
                RedirigirAlDestino();
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Registrar la tarea asíncrona en la página
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                bool loginExitoso = await AuthManager.Login(usuario, password, chkRecordarme.Checked);

                if (!loginExitoso)
                {
                    lblError.Text = "Usuario o contraseña incorrectos.";
                    lblError.Visible = true;
                    return; // Salir de la tarea, no del método del click
                }

                RedirigirAlDestino();
            }));
        }

        private void RedirigirAlDestino()
        {
            string returnUrl = Request.QueryString["ReturnUrl"];
            string frm = System.IO.Path.GetFileNameWithoutExtension(returnUrl);

            // Controlo si tiene un ReturnUrl y si es diferente de Login
            if (!string.IsNullOrEmpty(returnUrl) && !frm.Equals("Login", StringComparison.OrdinalIgnoreCase))
                Response.Redirect(returnUrl);

            // Por defecto, a la lista
            Response.Redirect(GetRouteUrl("ListaProductos", null));
        }
    }
}