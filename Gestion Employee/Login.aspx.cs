
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_Employee
{
    public partial class Login : System.Web.UI.Page
    {
        SqlConnection Connection;

        protected void Page_Load(object sender, EventArgs e)
        {
            Connection = new SqlConnection("Data Source=.;Initial Catalog=fadilizakaria;Integrated Security=True");

        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            
        }

        protected void Login1_Authenticate(object sender, AuthenticateEventArgs e)
        {
            Connection.Open();
            SqlCommand cmd = new SqlCommand("select count(*) from accés where nomacces = @nomAcces", Connection);
            cmd.Parameters.AddWithValue("@nomAcces", Login1.UserName);
            if (int.Parse(cmd.ExecuteScalar().ToString()) == 0)
            {
                Response.Write("Incorrect Username or Password");
            }
            else
            {
                Session["Username"] = Login1.UserName;
                Session["con"] = "1";
                //Response.Redirect("MAJEmployeeConnection.aspx");
                Response.Redirect("maj_dept_conn.aspx");
            }
            Connection.Close();
        }
    }
}