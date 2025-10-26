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
    public partial class WebForm0 : System.Web.UI.Page
    {
        void Page_Load(object sender, EventArgs e)
        {

            // if( Session["Con"].ToString()=="1")
            // {
            // Response.Write(Session["Nom"].ToString() + " vous etes bien de niveau " + Session["Niv"].ToString());
            if (!IsPostBack)
            {
                // TODO: Update the ConnectionString and CommandText values for your application


                SqlDataSource liste = new SqlDataSource("server=.\\SQLEXPRESS;database=fadilizakaria;trusted_connection=true", "select * from dept");
                DropDownList2.DataSource = liste;
                DropDownList2.DataTextField = "ndep";
                DropDownList2.DataValueField = "deptno";

                DropDownList2.DataBind();
                DropDownList2.Items.Insert(0, "veuillz ljlkjlkjlkjlk");
                // }
                //else
                //  Response.Redirect("authentification.aspx");

                // }

            }
        }

        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Write(DropDownList2.SelectedIndex);
            //SqlDataSource source = new SqlDataSource("server=.\\SQLEXPRESS;database=fadilizakaria;trusted_connection=true", "select * from emp where deptno="+int.Parse(DropDownList2.SelectedValue));
            //DataGrid2.DataSource = source;
            //DataGrid2.DataBind();



            
        }
    }
}