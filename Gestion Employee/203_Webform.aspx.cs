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
    public partial class _203_Webform : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Con"] != null)

            {
                if (!IsPostBack)
                {
                    SqlDataSource source = new SqlDataSource("server =.; database = fadilizakaria; trusted_connection = true", "select * from dept");
                DropDownList2.DataSource = source;
                DropDownList2.DataTextField = "ndep";
                DropDownList2.DataValueField= "deptno";
                  DropDownList2.DataBind();
                    DropDownList2.Items.Insert(0, "Veuillez choir un departement svp");
           
                Response.Write("Bonjour compte: " + Session["Nom"] + "  Votre Role est " + Session["Role"]);
            }
                }
               
            else

            { Response.Redirect("203_autentifiaction.aspx"); }

        }

        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DropDownList2.SelectedIndex != 0)
            {
                SqlDataSource source1 = new SqlDataSource("server =.; database = fadilizakaria; trusted_connection = true", "select * from emp where  deptno=" + int.Parse(DropDownList2.SelectedValue));

                DataGrid1.DataSource = source1;
                DataGrid1.DataBind();
            }
            else

            {
                Response.Write("il faut choisir un departement!!!!!!!");

                DataGrid1.DataSource = null;
                DataGrid1.DataBind();
            }
        }

        }
    }
