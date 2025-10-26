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
    public partial class _203_maj_dept : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";
        protected void charger() {
            navigate(false);
            SqlDataSource source = new SqlDataSource();
            source.ConnectionString = "server=.;database=fadilizakaria;trusted_connection=true";

            source.SelectCommand = "select * from dept";
            gridDepartement.DataSource = source;
            DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        { if (!IsPostBack)
            {
                btnFirst_Click(true, e);
                charger();
            }
            
        }

        protected void btnFirst_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("select top 1 * from dept order by deptno", con);
            try
            {
                con.Open();
               SqlDataReader dr= command.ExecuteReader();
                if(dr.Read())
                {
                    txtNoDepartmenet.Text = dr[0].ToString();
              txtNomDept.Text = dr[1].ToString();
                   txtLocation.Text= dr[2].ToString();

                }
                con.Close();
            }
            catch (SqlException er)
            {

                Response.Write(er.Message + er.Number);
            }
            catch (Exception er3)
            {

                Response.Write(er3.Message);
            }
        }
        protected void navigate(bool  etat)
        {
            txtLocation.Enabled = txtNoDepartmenet.Enabled = txtNomDept.Enabled = etat;
        }
        protected void btnPrevous_Click(object sender, EventArgs e)
        {
            
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("select top 1 * from dept  where deptno <@a order by deptno desc ", con);
            command.Parameters.AddWithValue("a", int.Parse(txtNoDepartmenet.Text));
            try
            {
                con.Open();
                SqlDataReader dr = command.ExecuteReader();
                if (dr.Read())
                {
                    txtNoDepartmenet.Text = dr[0].ToString();
                    txtNomDept.Text = dr[1].ToString();
                    txtLocation.Text = dr[2].ToString();

                }
                con.Close();
            }
            catch (SqlException er)
            {

                Response.Write(er.Message + er.Number);
            }
            catch (Exception er3)
            {

                Response.Write(er3.Message);
            }
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("select top 1 * from dept  where deptno >@a order by deptno ", con);
            command.Parameters.AddWithValue("a", int.Parse(txtNoDepartmenet.Text));
            try
            {
                con.Open();
                SqlDataReader dr = command.ExecuteReader();
                if (dr.Read())
                {
                    txtNoDepartmenet.Text = dr[0].ToString();
                    txtNomDept.Text = dr[1].ToString();
                    txtLocation.Text = dr[2].ToString();

                }
                con.Close();
            }
            catch (SqlException er)
            {

                Response.Write(er.Message + er.Number);
            }
            catch (Exception er3)
            {

                Response.Write(er3.Message);
            }
        }

        protected void btnLast_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("select top 1 * from dept order by deptno desc", con);
            try
            {
                con.Open();
                SqlDataReader dr = command.ExecuteReader();
                if (dr.Read())
                {
                    txtNoDepartmenet.Text = dr[0].ToString();
                    txtNomDept.Text = dr[1].ToString();
                    txtLocation.Text = dr[2].ToString();

                }
                con.Close();
            }
            catch (SqlException er)
            {

                Response.Write(er.Message + er.Number);
            }
            catch (Exception er3)
            {

                Response.Write(er3.Message);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {

            vider();
            navigate(true);
            Validate();
              btnAdd.Text = "Enregistrer";
                if (btnAdd.Text == "Enregistrer")
                {
                     if(Page.IsValid)
           
            
                Response.Write("toto");
            
                //SqlConnection con = new SqlConnection(chaine);
                //SqlCommand command = new SqlCommand("insert into dept values(@a,@b,@c)", con);
                //command.Parameters.AddWithValue("a", int.Parse(txtNoDepartmenet.Text));
                //command.Parameters.AddWithValue("b", txtNomDept.Text);

                //command.Parameters.AddWithValue("c", txtLocation.Text);
                //try
                //{
                //    con.Open();
                //    command.ExecuteNonQuery();

                //    con.Close();
                //}
                //catch (SqlException ex)
                //{
                //    if (ex.Number == 547)
                //        Response.Write("duplication de code !!!!! ");
                //}
                //catch (Exception ex)
                //{
                    
                //        Response.Write(ex.Message);
                //}
                //finally
                //{
                //    charger();
                //    btnAdd.Text = "Ajouter";
                //}




            }



        }
            
        

        protected void btnModifier_Click(object sender, EventArgs e)
        {

        }

        protected void btnSupprimer_Click(object sender, EventArgs e)
        {

        }

        protected void btnEnregistrer_Click(object sender, EventArgs e)
        {

        }

        protected void gridDepartement_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void vider()
        {
            txtLocation.Text = txtNoDepartmenet.Text = txtNomDept.Text = "";
        }
    }
}