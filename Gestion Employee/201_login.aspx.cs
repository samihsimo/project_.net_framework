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
    public partial class _201_login : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
                SqlCommand command = new SqlCommand("select * from accés where nomacces=@a and pass=@b ", con);
                command.Parameters.AddWithValue("a", Login1.UserName);
                command.Parameters.AddWithValue("b", Login1.Password);

            try
            {
                con.Open();
               SqlDataReader rd =command.ExecuteReader();
                if(rd.Read())

                {
                    Session["Nom"] = Login1.UserName;
                    Session["Role"] = rd[3].ToString();
                    Session["Con"] = "1";
                    Response.Redirect("MAJEmployeeConnection.aspx");

                }
                con.Close();
            }
            catch (SqlException er)
            {

                Response.Write(er.Number + er.Message);
            }
            catch (Exception er1)
            {

                Response.Write( er1.Message);
            }
            finally
            {
               
            }


        }
    }
}