using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

namespace Gestion_Employee
{
    public partial class WebForm11 : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true;";
        void charger()
        {

            SqlDataSource source = new SqlDataSource(chaine, "select ndep,deptno,location loca from dept");


            GridView1.DataSource = source;
            GridView1.DataBind();

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Validate();
            if (!IsPostBack)
                charger();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (IsValid)
            {
                GridViewRow row = GridView1.FooterRow;
                string numero = ((TextBox)row.FindControl("txtdeptno")).Text;
                string nom = ((TextBox)row.FindControl("txtndep")).Text;
                string localite = ((TextBox)row.FindControl("txtlocation")).Text;
                SqlConnection con = new SqlConnection(chaine);
                SqlCommand command = new SqlCommand("insert into dept values(@a,@b,@c)", con);
                command.Parameters.AddWithValue("a", int.Parse(numero));
                command.Parameters.AddWithValue("b", nom);
                command.Parameters.AddWithValue("c", localite);

                try
                {
                    con.Open();
                    command.ExecuteNonQuery();
                    con.Close();
                }
                catch (SqlException ex)
                {

                    if (ex.Number == 2627)
                        Response.Write("le numero de  departement existe deja!!! ");
                }
                finally
                {
                    charger();
                }
            }

        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            charger();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

            // GridViewRow row= GridView1.SelectedRow;
            //TextBox3.Text=row.Cells[1].Text;
            // //Response.Write(((Label)row.FindControl("Labeldeptno")).Text);
            SqlDataSource source = new SqlDataSource(chaine, "select *from emp where deptno=" + GridView1.SelectedValue);


            GridView2.DataSource = source;
            GridView2.DataBind();

        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            GridViewRow row = GridView1.Rows[e.RowIndex];
            string num = ((Label)row.FindControl("Labeldeptno")).Text;

            SqlConnection con = new SqlConnection(chaine);
            try
            {
                SqlCommand cmd = new SqlCommand("delete from dept where deptno = '" + int.Parse(num) + "'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    Response.Write("Impossible de supprimer ce departement !!");
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
            finally
            {
                charger();
            }

        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            charger();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            charger();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        { if (IsValid)
            {
                GridViewRow row = GridView1.Rows[e.RowIndex];
                // Response.Write(e.NewValues[1].ToString());





                string numero = ((Label)row.FindControl("ELabel1")).Text;
                string nom = ((TextBox)row.FindControl("ETextBox1")).Text;
                string localite = ((TextBox)row.FindControl("ETextBox2")).Text;
                SqlConnection con = new SqlConnection(chaine);
                SqlCommand command = new SqlCommand("update dept set ndep=@b,location=@c where deptno=@a", con);
                command.Parameters.AddWithValue("a", int.Parse(numero));
                command.Parameters.AddWithValue("b", nom);
                command.Parameters.AddWithValue("c", localite);

                try
                {
                    con.Open();
                    command.ExecuteNonQuery();
                    con.Close();
                }
                catch (SqlException ex)
                {


                    Response.Write(ex.Message);
                }
                finally
                {
                    GridView1.EditIndex = -1;
                    charger();
                }

            }






        }
    }
}