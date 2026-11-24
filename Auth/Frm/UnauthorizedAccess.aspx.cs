using System;

namespace Auth.Frm
{
    public partial class UnauthorizedAccess : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && !string.IsNullOrEmpty(Request.QueryString["page"]))
                paginaNoAutorizada.InnerHtml = $"la pagina <strong>{Request.QueryString["page"]}</strong>";
        }
    }
}