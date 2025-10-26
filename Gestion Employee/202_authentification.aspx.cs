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
    public partial class _202_authentification : System.Web.UI.Page
    {
        string chaine = "server=(local);database=fadilizakaria;trusted_connection=true";

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            try
            {
                con.Open();
                SqlCommand command = new SqlCommand("select * from accés  where nomacces= @a and pass=@b ", con);
                command.Parameters.AddWithValue("a",Login1.UserName);
                command.Parameters.AddWithValue("b", Login1.Password);

                SqlDataReader rd = command.ExecuteReader();
                if (rd.Read())
                {
                    Session["Nom"] = Login1.UserName;
                    Session["Role"] = rd[3].ToString();
                    Session["Con"] = "1";
                    Response.Redirect("202WebForm2.aspx");
                    con.Close();
                }
                else { Response.Write("<script>alert('Mot de passe ou nom utilisateur incorrect!!')</script>"); }
                

            }
            catch (SqlException ex)
            {

                Response.Write(ex.Number + ex.Message);
            }
        }
    }
}