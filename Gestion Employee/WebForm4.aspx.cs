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
    public partial class WebForm4 : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                charger();

        }

        public void charger()
        {

            SqlConnection con = new SqlConnection(chaine);
            SqlCommand cmd = new SqlCommand("select * from dept", con);
            con.Open();
            gridDepartement.DataSource = cmd.ExecuteReader();

            gridDepartement.DataBind(); con.Close();
        }

        protected void gridDepartement_SelectedIndexChanged(object sender, EventArgs e)
        {


            Response.Write("cl'evenement select"+gridDepartement.SelectedValue);


        }

       
    }
}