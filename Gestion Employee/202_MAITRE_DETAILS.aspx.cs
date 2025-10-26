using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace Gestion_Employee
{
    public partial class _202_MAITRE_DETAILS : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";
         void charger()
        {
            SqlDataSource source = new SqlDataSource(chaine, "select * from dept");
            GridView1.DataSource = source;
            GridView1.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                charger();

        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

            SqlDataSource source = new SqlDataSource(chaine, "select * from emp where deptno=" + GridView1.SelectedValue);
            GridView2.DataSource = source;
            GridView2.DataBind();
            GridView3.DataSource = null;
            GridView3.DataBind();

        }

        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlDataSource source = new SqlDataSource(chaine, "select * from activite where empno=" + GridView2.SelectedValue);
            GridView3.DataSource = source;
            GridView3.DataBind();
        }
    }
}