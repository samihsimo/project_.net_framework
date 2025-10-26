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
    public partial class _202WebForm2 : System.Web.UI.Page
    { string chaine = "server=(local);database=fadilizakaria;trusted_connection=true";
        protected void vider() {
            txtLocation.Text = txtNoDepartmenet.Text = txtNomDept.Text = "";
        }

        protected void  charger()
        {
            SqlDataSource source = new SqlDataSource("server=(local);database=fadilizakaria;trusted_connection=true", "select * from dept");
            gridDepartement.DataSource = source;
            gridDepartement.DataBind();
            SqlDataSource source1 = new SqlDataSource("server=(local);database=fadilizakaria;trusted_connection=true", "select * from dept");
            GridView1.DataSource = source;
            GridView1.DataBind();

            navigate(false);

        }

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                btnFirst_Click(true, e);
                charger();
                //vider();
                navigate(true);
            }
        }

        protected void btnFirst_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            try
            {
                con.Open();
                SqlCommand command = new SqlCommand("select top 1 * from dept order by deptno", con);
                SqlDataReader rd = command.ExecuteReader();
                if(rd.Read())
                {
                    txtNoDepartmenet.Text = rd[0].ToString();
                    txtNomDept.Text = rd[1].ToString();
                    txtLocation.Text = rd[2].ToString();

                }
                con.Close();

            }
            catch (SqlException ex)
            {

                Response.Write(ex.Number + ex.Message);
            }


        }

        protected void btnPrevous_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            try
            {
                con.Open();
                SqlCommand command = new SqlCommand("select top 1 * from dept where deptno < @a order by deptno desc ", con);
                command.Parameters.AddWithValue("a", int.Parse(txtNoDepartmenet.Text));
                SqlDataReader rd = command.ExecuteReader();
                if (rd.Read())
                {
                    txtNoDepartmenet.Text = rd[0].ToString();
                    txtNomDept.Text = rd[1].ToString();
                    txtLocation.Text = rd[2].ToString();

                }
                con.Close();

            }
            catch (SqlException ex)
            {

                Response.Write(ex.Number + ex.Message);
            }
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            try
            {
                con.Open();
                SqlCommand command = new SqlCommand("select top 1 * from dept where deptno > @a order by deptno ", con);
                command.Parameters.AddWithValue("a", int.Parse(txtNoDepartmenet.Text));
                SqlDataReader rd = command.ExecuteReader();
                if (rd.Read())
                {
                    txtNoDepartmenet.Text = rd[0].ToString();
                    txtNomDept.Text = rd[1].ToString();
                    txtLocation.Text = rd[2].ToString();

                }
                con.Close();

            }
            catch (SqlException ex)
            {

                Response.Write(ex.Number + ex.Message);
            }
        }

        protected void btnLast_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            try
            {
                con.Open();
                SqlCommand command = new SqlCommand("select top 1 * from dept order by deptno desc", con);
                SqlDataReader rd = command.ExecuteReader();
                if (rd.Read())
                {
                    txtNoDepartmenet.Text = rd[0].ToString();
                    txtNomDept.Text = rd[1].ToString();
                    txtLocation.Text = rd[2].ToString();

                }
                con.Close();

            }
            catch (SqlException ex)
            {

                Response.Write(ex.Number + ex.Message);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("insert into dept values(@a,@b,@c)", con);
            command.Parameters.AddWithValue("a", int.Parse(txtNoDepartmenet.Text));
            command.Parameters.AddWithValue("b", txtNomDept.Text);
            command.Parameters.AddWithValue("c", txtLocation.Text);
            try
            {
                con.Open();

                command.ExecuteNonQuery();
                con.Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    Response.Write("Le code de numero de departement existe déja!!!");
                    vider();
                }
                
            }
            catch (Exception ex1)
            {

              
            }
            finally
            {
                charger();vider();navigate(true);
            }
        }
        
        protected void btnModifier_Click(object sender, EventArgs e)
        {
            
            btnModifier.Text = "Enregistrer";
            if (btnModifier.Text== "Enregistrer")
            {
                SqlConnection con = new SqlConnection(chaine);
                SqlCommand command = new SqlCommand("update dept set ndep=@a,location=@b where deptno=@c", con);
                command.Parameters.AddWithValue("c", int.Parse(txtNoDepartmenet.Text));
                command.Parameters.AddWithValue("a", txtNomDept.Text);
                command.Parameters.AddWithValue("b", txtLocation.Text);
                try
                {
                    con.Open();

                    command.ExecuteNonQuery();
                    con.Close();
                }
                catch (SqlException ex)
                {



                }
                catch (Exception ex1)
                {


                }
                finally
                {
                    charger();
                    //navigate(true);
                }
            }
               
        }

        protected void btnSupprimer_Click(object sender, EventArgs e)
        {
           
                SqlConnection con = new SqlConnection(chaine);
                SqlCommand command = new SqlCommand("delete dept  where deptno=@c", con);
                command.Parameters.AddWithValue("c", int.Parse(txtNoDepartmenet.Text));
                
                try
                {
                    con.Open();

                    command.ExecuteNonQuery();
                    con.Close();
                }
                catch (SqlException ex)
                {
                if (ex.Number == 547)
                    Response.Write("impossible de supprimer ce departemnt il contient des employés!!!");


                }
                catch (Exception ex1)
                {


                }
                finally
                {
                    charger(); btnFirst_Click(true, e);
                    //navigate(true);
                }
            }

        protected void btnEnregistrer_Click(object sender, EventArgs e)
        {

        }

        protected void gridDepartement_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gridDepartement.SelectedRow;
            txtNoDepartmenet.Text= row.Cells[1].Text;
            txtNomDept.Text= row.Cells[2].Text;
            txtLocation.Text = row.Cells[3].Text;
            txtNoDepartmenet.Enabled = false;
            txtLocation.Enabled = true;
         txtNomDept.Enabled = true;

        }
        protected void navigate(bool etat)
        {
            txtLocation.Enabled = txtNoDepartmenet.Enabled = txtNomDept.Enabled = etat;
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("delete dept  where deptno=@c", con);
            command.Parameters.AddWithValue("c", GridView1.SelectedValue);

            try
            {
                con.Open();

                command.ExecuteNonQuery();
                con.Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    Response.Write("impossible de supprimer ce departemnt il contient des employés!!!");


            }
            catch (Exception ex1)
            {


            }
            finally
            {
                SqlDataSource source1 = new SqlDataSource("server=(local);database=fadilizakaria;trusted_connection=true", "select * from dept");
                GridView1.DataSource = source1;
                GridView1.DataBind();
            }
        }
    }
}