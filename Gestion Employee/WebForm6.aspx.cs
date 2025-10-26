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
    public partial class WebForm6 : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";
        public void charger()
        {

            SqlConnection con = new SqlConnection(chaine);
            SqlCommand cmd = new SqlCommand("select * from dept", con);
            con.Open();
            gridDepartement.DataSource = cmd.ExecuteReader();

            gridDepartement.DataBind(); con.Close();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                charger();
        }

        protected void gridDepartement_SelectedIndexChanged(object sender, EventArgs e)
        {


            try
            {
                SqlConnection con = new SqlConnection(chaine);
                SqlCommand cmd = new SqlCommand("select *  from emp where deptno =" + gridDepartement.SelectedValue, con);
                con.Open();
                GridView1.DataSource = cmd.ExecuteReader();
                GridView1.DataBind();
                con.Close();
            }
            catch (Exception er)
            {

                    }
           



        }

        protected void gridDepartement_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            try
            {
                SqlConnection con = new SqlConnection(chaine);
                SqlCommand cmd = new SqlCommand("delete from dept where deptno =" + gridDepartement.SelectedValue, con);
                con.Open();
                cmd.ExecuteNonQuery();

                con.Close();
            }
            catch (SqlException er)
            {

                if (er.Number == 547)
                    Response.Write("<script>alert('suppression impossible');</script>");
            }
            finally
            {
                charger();
            }

        }
    }
}