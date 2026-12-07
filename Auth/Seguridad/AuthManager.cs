using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;

namespace Auth.Seguridad
{
    public static class AuthManager
    {
        /// <summary>
        /// Valida credenciales y crea el ticket de autenticación.
        /// Devuelve true si el login fue exitoso.
        /// </summary>
        public static async Task<bool> Login(string usuario, string password, bool recordarme)
        {
            bool credencialesOk = await ValidarCredenciales(usuario, password);
            if (!credencialesOk) 
            {
                Debug.WriteLine($"[Login] Credenciales inválidas | Usuario: {usuario}");
                return false;
            } 

            // Crear ticket y cookie. 
            // Evita almacenar información sensible en la cookies, ya que esto expone los datos al cliente
            var ticket = new FormsAuthenticationTicket(
                version: 1,
                name: usuario,
                issueDate: DateTime.Now,
                expiration: DateTime.Now.Add(FormsAuthentication.Timeout),
                isPersistent: recordarme,
                userData: await ObtenerRolesDelUsuario(usuario) // "Admin" o "User"
            );

            string cookieValue = FormsAuthentication.Encrypt(ticket);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, cookieValue)
            {
                HttpOnly = true,
                Secure = FormsAuthentication.RequireSSL,
                Path = FormsAuthentication.FormsCookiePath,
                SameSite = FormsAuthentication.CookieSameSite,
            };

            if (recordarme)
                cookie.Expires = ticket.Expiration; // cookie persistente

            HttpContext.Current.Response.Cookies.Add(cookie);
            Debug.WriteLine($"[Login] Inicio de sesión exitoso | Usuario: {usuario}");
            return true;
        }

        /// <summary>
        /// Cierra la sesión del usuario actual y elimina la cookie de autenticación.
        /// </summary>
        public static void Logout()
        {
            FormsAuthentication.SignOut();
            Debug.WriteLine("[Logout] Sesión cerrada y cookie de autenticación eliminada.");
        }

        /// <summary>
        /// Obtengo el nombre del usuario logueado.
        /// </summary>
        /// <returns>Nombre del usuario o null si no está logueado</returns>
        public static string GetCurrentUserName() =>
             HttpContext.Current?.User?.Identity?.Name;

        /// <summary>
        /// Verifica si el usuario actual está autenticado.
        /// </summary>
        public static bool IsAuthenticated() => 
            HttpContext.Current?.User?.Identity?.IsAuthenticated ?? false;

        /// <summary>
        /// Verifica si el usuario actual es administrador.
        /// </summary>
        public static bool IsAdmin() =>
            HttpContext.Current?.User?.IsInRole("Admin") ?? false;

        public static bool IsInRole(string role) =>
            HttpContext.Current?.User?.IsInRole(role) ?? false;

        /// <summary>
        /// Obtengo los roles del usuario logueado.
        /// </summary>
        /// <param name="usuario"></param>
        private static Task<string> ObtenerRolesDelUsuario(string usuario)
        {
            // En un caso real, consultás la BD.
            string rol = null;
            if (usuario == "admin") 
                rol = "Admin";
            else
                rol = "User";

            return Task.FromResult(rol);
        }

        /// <summary>
        /// Valida usuario y contraseña contra la base de datos.
        /// </summary>
        /// <param name="usuario">Nombre de usuario.</param>
        /// <param name="password">Contraseña en texto plano.</param>
        /// <returns><c>true</c> si las credenciales son válidas; si no, <c>false</c>.</returns>
        private static Task<bool> ValidarCredenciales(string usuario, string password)
        {
            // Validar contra BD con hash. Credenciales hardcodeadas solo para demo.
            return Task.FromResult(
                   (usuario == "admin" && password == "admin123") ||
                   (usuario == "user" && password == "user123"));
        }
    }
}