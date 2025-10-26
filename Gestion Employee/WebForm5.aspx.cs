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
    public partial class WebForm5 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string ConnectionString = "server=(local);database=fadilizakaria;trusted_connection=true";
            string CommandText = "select * from dept";

            SqlConnection myConnection = new SqlConnection(ConnectionString);
            SqlCommand myCommand = new SqlCommand(CommandText, myConnection);

            myConnection.Open();

            DataGrid1.DataSource = myCommand.ExecuteReader(CommandBehavior.CloseConnection);
            DataGrid1.DataBind();

        }

        protected void DataGrid1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Write(DataGrid1.DataKeys[DataGrid1.SelectedIndex]);
        }
    }
}