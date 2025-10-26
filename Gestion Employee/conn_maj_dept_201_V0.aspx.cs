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
    public partial class conn_maj_dept_201_V0 : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";

        protected void charger()
        {
            SqlDataSource source = new SqlDataSource("server=.;database=fadilizakaria;trusted_connection=true", "select * from dept");
            gridDepartement.DataSource = source;
            gridDepartement.DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            navigate(false);
            if (!IsPostBack)
                charger();

        }

        protected void btnFirst_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("select top 1* from dept order by deptno", con);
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
        }

        protected void btnPrevous_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("select top 1* from dept  where deptno < " + int.Parse(txtNoDepartmenet.Text) + " order by deptno desc", con);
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
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("select top 1* from dept  where deptno > " + int.Parse(txtNoDepartmenet.Text) + " order by deptno ", con);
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
        }

        protected void btnLast_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand command = new SqlCommand("select top 1* from dept order by deptno desc", con);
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

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            vider();
            navigate(true);
            btnAdd.Text = "Enregistrer";
            


                if (btnAdd.Text == "Enregistrer")
            {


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
        protected void navigate(bool statut)
        {
            txtLocation.Enabled = txtNoDepartmenet.Enabled =txtNomDept.Enabled = statut;

        }
        protected void vider()
        {
            txtLocation.Text = txtNoDepartmenet.Text = txtNomDept.Text = "";

        }
    }
}
