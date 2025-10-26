using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_Employee
{
    public partial class afficher_details : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";

        protected void Page_Load(object sender, EventArgs e)
        { if(!IsPostBack)
            {
            SqlDataSource source = new SqlDataSource(chaine, "select * from emp where deptno=" +int.Parse(Session["num"].ToString()));
            GridView2.DataSource = source;
            GridView2.DataBind();
            }
           
        }
    }
}