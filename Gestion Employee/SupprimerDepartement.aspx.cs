using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Gestion_Employee
{
    public partial class SupprimerDepartement : System.Web.UI.Page
    {
        string ConnectionString = "Data Source=.;Initial Catalog=fadilizakaria;Integrated Security=True";

        void ChargerGridView_UsingDataSource()
        {
            SqlDataSource source = new SqlDataSource();
            source.SelectCommand = "select * from dept";
            source.ConnectionString = ConnectionString;
            GridDepartemnet.DataSource = source;
            GridDepartemnet.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
                ChargerGridView_UsingDataSource();
        }

        protected void GridDepartemnet_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SqlConnection connection = new SqlConnection(ConnectionString);
                connection.Open();
                SqlCommand Cmd = new SqlCommand("delete from dept where deptno = " + GridDepartemnet.DataKeys[GridDepartemnet.SelectedIndex], connection);
                Cmd.ExecuteNonQuery();
            }
            catch(SqlException Err)
            {
                if (Err.Number == 547)
                    Response.Write("Le Département Ne puet Etre Supprimé");
            }
            finally
            {
                ConnectionString.Clone();
            }
        }

    }
}