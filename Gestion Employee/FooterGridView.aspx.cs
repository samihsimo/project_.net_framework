using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_Employee
{
    public partial class FooterGridView : System.Web.UI.Page
    {
        SqlConnection connection = new SqlConnection("Data Source=.;Initial Catalog=fadilizakaria;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                Charger();
            }
        }

        private void Charger()
        {
            SqlDataSource source = new SqlDataSource();
            source.SelectCommand = "select * from dept";
            source.ConnectionString = connection.ConnectionString;
            gridDepartement.DataSource = source;
            gridDepartement.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gridDepartement.FooterRow;
                TextBox txtNbr = (TextBox)row.FindControl("txtDeptNo");
                TextBox txtNom = (TextBox)row.FindControl("txtNomDept");
                TextBox txtLoc = (TextBox)row.FindControl("txtLocation");
                connection.Open();
                SqlCommand command = new SqlCommand("insert into dept values(@Nbr, @Nom, @loc)", connection);
                command.Parameters.AddWithValue("@Nbr", txtNbr.Text);
                command.Parameters.AddWithValue("@Nom", txtNom.Text);
                command.Parameters.AddWithValue("@loc", txtLoc.Text);
                command.ExecuteNonQuery();
                Charger();
            }
            catch(SqlException Err)
            {
                if(Err.Number == 2627)
                {
                    Response.Write("Cette Numéro Existe Déjà");
                }
            }
            finally
            {
                connection.Close();
            }
        }
    }
}