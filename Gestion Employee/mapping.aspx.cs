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
    public partial class mapping : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";


        public void charger()
        {

            SqlConnection con = new SqlConnection(chaine);
            SqlCommand cmd = new SqlCommand("select * from dept", con);
            con.Open();
            gridDepartement.DataSource = cmd.ExecuteReader();

            gridDepartement.DataBind(); con.Close();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                charger();
        }

        protected void gridDepartement_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            //Response.Write(gridDepartement.DataKeys[e.RowIndex].Value);
            GridViewRow row = gridDepartement.Rows[e.RowIndex];
            Response.Write(((Label)row.FindControl("Labedeptno")).Text);
            //Response.Write(gridDepartement.EditIndex


            //Response.Write(gridDepartement.SelectedValue);
            //Response.Write(((Label)gridDepartement.FindControl("Labedeptno")).Text);
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            GridViewRow row = gridDepartement.FooterRow;
            Response.Write(((TextBox)row.FindControl("Txtlocation")).Text);
        }
    }
}