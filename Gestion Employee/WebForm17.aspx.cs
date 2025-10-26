using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Gestion_Employee
{
    public partial class WebForm17 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["fadilizakariaConnectionString"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                charger();
        }
        protected void charger()
        {
            SqlDataSource source = new SqlDataSource(System.Configuration.ConfigurationManager.ConnectionStrings["fadilizakariaConnectionString"].ConnectionString, "select * from dept");
            GridView1.DataSource = source;
            GridView1.DataBind();
        }
        protected void charger2()
        {
            SqlDataSource source = new SqlDataSource(System.Configuration.ConfigurationManager.ConnectionStrings["fadilizakariaConnectionString"].ConnectionString, "select * from copie_dept");
            GridView2.DataSource = source;
            GridView2.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow r in GridView1.Rows)
            {
                CheckBox c = (CheckBox)r.FindControl("CheckBox1");
                string l1 = ((Label)r.FindControl("Labeldeptno")).Text;
                SqlCommand command = new SqlCommand("delete from dept where deptno=@a;", con);
                command.Parameters.AddWithValue("a", int.Parse(l1));
                if (c.Checked)
                {
                    try
                    {
                        con.Open();
                        command.ExecuteNonQuery();
                        con.Close();
                    }
                    catch (SqlException ex)
                    {

                        if (ex.Number == 547)
                            Response.Write("impossible de supprimer ce departement!!!");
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
            }
        }

        protected void Button22_Click(object sender, EventArgs e)
        {
            if (IsValid)
            {
                GridViewRow row = GridView1.FooterRow;
                string numero = ((TextBox)row.FindControl("TextBoxdeptno")).Text;
                string nom = ((TextBox)row.FindControl("TextBoxndep")).Text;
                string loca = ((TextBox)row.FindControl("TextBoxlocation")).Text;
                SqlCommand command = new SqlCommand("insert into dept values(@a,@b,@c)", con);
                command.Parameters.AddWithValue("a", int.Parse(numero));
                command.Parameters.AddWithValue("b", nom);

                command.Parameters.AddWithValue("c", loca);


                try
                {
                    con.Open();
                    command.ExecuteNonQuery();
                    con.Close();
                }
                catch (SqlException ex)
                {

                    if (ex.Number == 2627)
                        Response.Write("Numero existe deja!!!!!!");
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

        }

        protected void Button23_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow r in GridView1.Rows)
            {
                CheckBox c = (CheckBox)r.FindControl("CheckBox1");
                string l1 = ((Label)r.FindControl("Labeldeptno")).Text;
                string l2 = ((Label)r.FindControl("Labelndep")).Text;
                string l3 = ((Label)r.FindControl("Labellocation")).Text;
                SqlCommand command = new SqlCommand("insert  into copie_dept values(@a,@b,@c)", con);
                command.Parameters.AddWithValue("a", int.Parse(l1));
                command.Parameters.AddWithValue("b", l2);
                command.Parameters.AddWithValue("c", l3);
                if (c.Checked)
                {
                    try
                    {
                        con.Open();
                        command.ExecuteNonQuery();
                        con.Close();
                    }
                    catch (SqlException ex)
                    {

                        if (ex.Number == 547)
                            Response.Write("impossible de supprimer ce departement!!!");
                    }
                    catch (Exception ex)
                    {


                        Response.Write(ex.Message);
                    }
                    finally
                    {
                        charger2();
                    }
                }
            }
        }

        protected void Button24_Click(object sender, EventArgs e)
        {
            FileStream fs = new FileStream(Server.MapPath("toto.txt"), FileMode.Append, FileAccess.Write);
            StreamWriter writer = new StreamWriter(fs);

            foreach (GridViewRow r in GridView1.Rows)
            {
                CheckBox c = (CheckBox)r.FindControl("CheckBox1");
                string l1 = ((Label)r.FindControl("Labeldeptno")).Text;
                string l2 = ((Label)r.FindControl("Labelndep")).Text;
                string l3 = ((Label)r.FindControl("Labellocation")).Text;
                if (c.Checked)
                {
                    try
                    {

                        writer.Write("le num est :" + l1 + " le nom est: " + l2 + " la localité est: " + l3);
                        writer.WriteLine("++++++++++++++++++++++++++++");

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
            }
            writer.Close();
        }
    }
}
         