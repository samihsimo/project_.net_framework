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
    public partial class WebForm15 : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true;";
        void charger()
        {

            SqlDataSource source = new SqlDataSource(chaine, "select ndep,deptno,location  from dept");


            GridView1.DataSource = source;
            GridView1.DataBind();

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                charger();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            charger();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            if (IsValid)
            {
                GridViewRow row = GridView1.Rows[e.RowIndex];
                Response.Write("selectedvalue" + GridView1.DataKeys[e.RowIndex].Value);
                //string numero = ((Label)row.FindControl("Labeldeptno")).Text;
                //string nom = ((TextBox)row.FindControl("TextBoxndep")).Text;
                //string loca = ((TextBox)row.FindControl("TextBoxlocation")).Text;
                Response.Write("location est : " + e.NewValues[1]);
                Response.Write("nom departement est : " + e.NewValues[0]);
                //SqlConnection con = new SqlConnection(chaine);
                //SqlCommand command = new SqlCommand("update dept set ndep=@b,location=@c where deptno=@a", con);

                //command.Parameters.AddWithValue("a", int.Parse(numero));
                //command.Parameters.AddWithValue("b", nom);
                //command.Parameters.AddWithValue("c", loca);
                //try
                //{
                //    con.Open();
                //    command.ExecuteNonQuery();
                //    con.Close();
                //}
                //catch (SqlException ex)
                //{

                //    Response.Write(ex.Message);
                //}
                //catch (Exception ex)
                //{

                //    Response.Write(ex.Message);
                //}
                //finally
                //{
                //    GridView1.EditIndex = -1;
                //    charger();
                //}
            }
        }
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex =-1;
            charger();

        }
    }
}