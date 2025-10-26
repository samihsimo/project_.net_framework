using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_Employee
{
    public partial class Afficher_Employee : System.Web.UI.Page
    {
        string ConnectionString = "Data Source=.;Initial Catalog=fadilizakaria;Integrated Security=True";

        void ChargerGridView_UsingDataSource()
        {
            SqlDataSource source = new SqlDataSource();
            source.SelectCommand = "select * from Emp";
            source.ConnectionString = ConnectionString;
            GridView1.DataSource = source;
            GridView1.DataBind();
        }

        void ChargerGridView_UsingSqlClasses()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            SqlDataAdapter adapter = new SqlDataAdapter("select * from Emp", connection);
            DataSet set = new DataSet();
            adapter.Fill(set);
            GridView2.DataSource = set;
            GridView2.DataBind();
        }

        void ChargerDataGrid_UsingSqlClasses()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            SqlDataAdapter adapter = new SqlDataAdapter("select * from Emp", connection);
            DataSet set = new DataSet();
            adapter.Fill(set);
            DataGrid1.DataSource = set;
            DataGrid1.DataBind();
        }

        void ChargerDATAGRID_UsingDataSource()
        {
            SqlDataSource source = new SqlDataSource();
            source.SelectCommand = "select * from Emp";
            source.ConnectionString = ConnectionString;
            DataGrid2.DataSource = source;
            DataGrid2.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ChargerGridView_UsingDataSource();
                ChargerGridView_UsingSqlClasses();
                ChargerDataGrid_UsingSqlClasses();
                ChargerDATAGRID_UsingDataSource();
            }
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
        }

        protected void GridView2_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView2.PageIndex = e.NewPageIndex;
        }

        protected void DataGrid1_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
        {
            DataGrid1.CurrentPageIndex = e.NewPageIndex;
        }

        protected void DataGrid2_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
        {
            DataGrid2.CurrentPageIndex = e.NewPageIndex;
        }
    }
}