using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_Employee
{
    public partial class Calculate : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRestituer_Click(object sender, EventArgs e)
        {
            Resultat.Text = "Vous Avez Utiliser L'opération " + Calcilette_UC.Number1 + " " + Calcilette_UC.Operation + " " + Calcilette_UC.Number2 + " = " + Calcilette_UC.result;
        }
    }
}