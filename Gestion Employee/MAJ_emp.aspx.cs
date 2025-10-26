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
    public partial class MAJ_emp : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";
        protected void charger()
        {

            SqlDataSource source = new SqlDataSource("server=.;database=fadilizakaria;trusted_connection=true", "select * from emp");
            //source.ConnectionString = "server=.;database=fadilizakaria;trusted_connection=true";

            //source.SelectCommand = "select * from emp";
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
            
                GridViewRow row = GridView1.Rows[e.RowIndex];
                Response.Write("selectedvalue" + GridView1.DataKeys[e.RowIndex].Value);
                string numero = ((Label)row.FindControl("Labelempno")).Text;
                string nom = ((TextBox)row.FindControl("TextBoxnom")).Text;
                string salaire = ((TextBox)row.FindControl("TextBoxsalaire")).Text;
                string job = ((TextBox)row.FindControl("TextBoxsalaire")).Text;
                string commission = ((TextBox)row.FindControl("TextBoxcommission")).Text;
           
                string manager = ((TextBox)row.FindControl("TextBoxmgr")).Text;
            
        
                

                string deptno = ((DropDownList)row.FindControl("DropDownList1")).Text;

                // Response.Write("location est : " + e.NewValues[1]);
                //Response.Write("nom departement est : " + e.NewValues[0]);
                //Response.Write(numero + nom + salaire + job + commission + manager + deptno);
                SqlConnection con = new SqlConnection(chaine);
                SqlCommand command = new SqlCommand("update emp set nom=@b,salaire=@c ,job=@d,commission=@e,mgr=@f,deptno=@g where empno=@a", con);

                command.Parameters.AddWithValue("a", int.Parse(numero));
                command.Parameters.AddWithValue("b", nom);
                command.Parameters.AddWithValue("c", int.Parse(salaire));
                command.Parameters.AddWithValue("d", job);
                command.Parameters.AddWithValue("e", int.Parse(commission));
                command.Parameters.AddWithValue("f", int.Parse(manager));
                command.Parameters.AddWithValue("g", int.Parse(deptno));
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
                catch (Exception ex)
                {

                    Response.Write(ex.Message);
                }
                finally
                {
                    GridView1.EditIndex = -1;
                    charger();
                }
            
        }
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex =-1;
            charger();
        }

    }
    }
