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
    public partial class MAITrE_details0 : System.Web.UI.Page
    {    protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SqlDataSource source = new SqlDataSource("server =.; database = fadilizakaria; trusted_connection = true", "select * from dept");
                DataGrid1.DataSource = source;
                DataGrid1.DataBind();


            }
        }

        protected void DataGrid1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Response.Write(DataGrid1.DataKeys[DataGrid1.SelectedIndex]);
            SqlDataSource ff = new SqlDataSource();
            ff.ConnectionString = "Data Source=.;Initial Catalog=fadilizakaria;Integrated Security=True";
            ff.SelectCommand = "select * from emp where deptno=" + DataGrid1.DataKeys[DataGrid1.SelectedIndex];
            DataGrid2.DataSource = ff;
            DataGrid2.DataBind();
        }
    }
}