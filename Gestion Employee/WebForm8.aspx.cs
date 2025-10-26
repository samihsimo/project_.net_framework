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
    public partial class WebForm8 : System.Web.UI.Page
    {
        void Page_Load(object sender, EventArgs e)
        {

            string ConnectionString = "server=(local);database=fadilizakaria;trusted_connection=true";
            string CommandText = "select * from dept";

            SqlConnection myConnection = new SqlConnection(ConnectionString);
            SqlCommand myCommand = new SqlCommand(CommandText, myConnection);

            myConnection.Open();

            DataGrid1.DataSource = myCommand.ExecuteReader(CommandBehavior.CloseConnection);
            DataGrid1.DataBind();
        }
protected void Unnamed1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataGridItem row = DataGrid1.SelectedItem;
            TextBox1.Text = row.Cells[1].Text;
            TextBox2.Text = row.Cells[2].Text;
            TextBox3.Text = row.Cells[3].Text;


        }
    }
}