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
    public partial class _203_autentifiaction : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Login1_Authenticate(object sender, AuthenticateEventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("select * from  accés where nomacces=@a and pass=@b", con);
            command.Parameters.AddWithValue("a",Login1.UserName);
            command.Parameters.AddWithValue("b",Login1.Password);
            try
            {
                con.Open();
                SqlDataReader dr = command.ExecuteReader();
                if(dr.Read())
                {
                    Session["Con"] = "1";
                    Session["Nom"] = Login1.UserName;
                    Session["Role"] = dr[3].ToString();
                    Response.Redirect("203_Webform.aspx");

                }
                else
                {
                    Response.Write("compte ou mot de passe incorrect");
                }

                con.Close();

            }
            catch (SqlException er)
            {

                Response.Write("le code de l'erreur est " + er.Number + "  le message est " + er.Message);
            }
        }
    }
}