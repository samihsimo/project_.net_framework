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
    public partial class WebForm10 : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true;";

        void charger3()
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("select * from dept", con);
            try
            {
 con.Open();
            DataGrid1.DataSource = command.ExecuteReader();
           
            DataGrid1.DataBind();con.Close();
            } 
            catch (Exception ex )
            {

               Response.Write( ex.Message);
            }
           
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            { charger();
                charger3(); }
        }
        void charger2()
        {

            SqlDataSource source = new SqlDataSource(chaine, "select * from dept");


         DataGrid1.DataSource = source;
            DataGrid1.DataBind();
                
                }
        void charger()
        {

            SqlDataSource source = new SqlDataSource(chaine, "select ndep,deptno,location localite from dept");


            GridView1.DataSource = source;
            GridView1.DataBind();

        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlDataSource source = new SqlDataSource(chaine, "select * from EMP where deptno="+GridView1.SelectedValue);


            GridView2.DataSource = source;
            GridView2.DataBind();
        }

        protected void btnajout_Click(object sender, EventArgs e)
        {
            GridViewRow row = GridView1.FooterRow;
            String numero = ((TextBox)row.FindControl("txtnumero")).Text;
            String Nom = ((TextBox)row.FindControl("txtnom")).Text;
            String Localite = ((TextBox)row.FindControl("txtlocation")).Text;

            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("insert into dept values(@a,@b,@c)", con);
            command.Parameters.AddWithValue("a", int.Parse(numero));
            command.Parameters.AddWithValue("b", Nom);
            command.Parameters.AddWithValue("c", Localite);
            try
            {
                con.Open();
                command.ExecuteNonQuery();
                con.Close();
            }
            catch (SqlException er)
            {

               if(er.Number==2627)

                {
                    Response.Write("Insertion imposssible le numero de departement existe déja!!!");
                }

            }
            catch (Exception er1)
            {
                Response.Write(er1.Message);
             
            }
            finally
            {
                charger();
            }
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            GridViewRow row = GridView1.Rows[e.RowIndex];
           string numero =((Label)row.FindControl("Labelnumero")).Text;
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("delete  from  dept  where deptno=@a", con);
            command.Parameters.AddWithValue("a", int.Parse(numero));
            
            try
            {
                con.Open();
                command.ExecuteNonQuery();
                con.Close();
            }
            catch (SqlException er)
            {

                if (er.Number == 547)

                {
                    Response.Write("Suppression imposssible le numero de departement existe déja!!!");
                }

            }
            catch (Exception er1)
            {
                Response.Write(er1.Message);

            }
            finally
            {
                charger();
            }


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Write("hhhh");
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
       {
           GridView1.PageIndex = e.NewPageIndex;
            charger();
        }

        //protected void DataGrid1_PageIndexChanged(object source, DataGridPageChangedEventArgs e)
        //{
        //    DataGrid1.CurrentPageIndex = e.NewPageIndex;
        //    charger2();
        //}
    }
}