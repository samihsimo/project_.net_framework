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
    public partial class authentification : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlDataReader rd;
            SqlCommand com = new SqlCommand("select * from accés where nomacces=@a and pass=@b", con);
            com.Parameters.AddWithValue("a",Login1.UserName);
            com.Parameters.AddWithValue("b",Login1.Password);
            try
            {
                con.Open();
                rd=com.ExecuteReader();

                if(rd.Read())

                {
                    Session["Con"] = "1";
                    Session["Nom"] = Login1.UserName;
                    Session["Niv"] = rd[3].ToString();
                    Response.Redirect("WebForm0.aspx");
                }
                con.Close();

            }
            catch (SqlException er)
            {

                Response.Write("Code :" + er.Number + "message :" + er.Message);
            }
            

        }
    }
}