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
    public partial class maj_dept_conn : System.Web.UI.Page
    {
        string chaine = "server=.;database=fadilizakaria;trusted_connection=true";
        protected void Page_Load(object sender, EventArgs e)
        {
            //if
            //        (Session["con"] != null)
            //    {
            //        if (!IsPostBack)

            //            btnFirst_Click(true, e);
            //            charger();
            //    }
            //    else
            //        Response.Redirect("Login.aspx");

            if (!IsPostBack)

            {
                btnFirst_Click(true, e);
                charger();
            }


        }

        public void  charger()
    {
        
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand cmd = new SqlCommand("select * from dept", con);
            con.Open();
            gridDepartement.DataSource = cmd.ExecuteReader();

            gridDepartement.DataBind(); con.Close();
        }
         protected void etat_textbox(bool statut)
        {
            txtNomDept.Enabled = txtLocation.Enabled = txtNoDepartmenet.Enabled = statut;
        }
        void vider()
        {
            txtLocation.Text = txtNoDepartmenet.Text = txtNomDept.Text = "";
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            btnAdd.Text = "Enregistrer";
            //vider();
            if (btnAdd.Text.Trim().ToString() == "Enregistrer")

            {


                SqlConnection con = new SqlConnection(chaine);
                SqlCommand cmd = new SqlCommand("insert into dept values(@a,@b,@c)", con);
                if (txtLocation.Text.Length != 0 && txtNoDepartmenet.Text.Length != 0 && txtNomDept.Text.Length != 0)
                {
                    cmd.Parameters.AddWithValue("a", int.Parse(txtNoDepartmenet.Text));
                    cmd.Parameters.AddWithValue("b", txtNomDept.Text);
                    cmd.Parameters.AddWithValue("c", txtLocation.Text);

                }
                
                      try
                {

                    con.Open();
                    cmd.ExecuteNonQuery();


                    con.Close(); btnAdd.Text = "Ajouter";

                }
                catch (SqlException er)
                {


                    if (er.Number == 2627)
                    {
                        Response.Write("insertion impossible");
                        etat_textbox(true);
                    }
                }

                finally
                {
                    charger(); vider(); 
                }
                btnAdd.Text = "Ajouter";
            }
              


            

        }

        protected void btnModifier_Click(object sender, EventArgs e)
        {
            btnModifier.Text = "Enregistrer";

            if (btnModifier.Text == "Enregistrer")
            {
                etat_textbox(true); txtNoDepartmenet.Enabled = false;
                SqlConnection con = new SqlConnection(chaine);
                SqlCommand cmd = new SqlCommand("update dept set ndep=@b,location=@c where deptno=@a", con);
                cmd.Parameters.AddWithValue("a", int.Parse(txtNoDepartmenet.Text));
                cmd.Parameters.AddWithValue("b", txtNomDept.Text);
                cmd.Parameters.AddWithValue("c", txtLocation.Text);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();


                    con.Close();

                }
                catch (SqlException er)
                {




                    Response.Write(er.Number + er.Message);
                    //etat_textbox(false);

                }
                finally
                {
                    charger();
                   //vider();
                    btnModifier.Text = "Modifier";
                }
                btnModifier.Text = "Modifier"; 

                }
        }

        protected void btnSupprimer_Click(object sender, EventArgs e)
        {
            btnSupprimer.Text = "Enregistrer"; 
            if (btnSupprimer.Text == "Enregistrer")
            {
                etat_textbox(true); txtNoDepartmenet.Enabled = false;
                SqlConnection con = new SqlConnection(chaine);
                SqlCommand cmd = new SqlCommand("delete from dept  where deptno=@a", con);
                cmd.Parameters.AddWithValue("a", int.Parse(txtNoDepartmenet.Text));


                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();


                    con.Close();

                }
                catch (SqlException er)
                {


                    if (er.Number == 547)

                        Response.Write("impossible");


                }
                finally
                {
                    charger(); ; btnSupprimer.Text = "Supprimer";vider();etat_textbox(true);
                    
                }
            }
            }

        protected void btnEnregistrer_Click(object sender, EventArgs e)
        {

        }

        protected void btnFirst_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand cmd = new SqlCommand("select top 1 * from dept order by deptno", con);
            con.Open();
      SqlDataReader dr = cmd.ExecuteReader();
if(dr.Read())
            {
    txtNoDepartmenet.Text = dr[0].ToString();
      txtNomDept.Text=dr[1].ToString();
        txtLocation.Text = dr[2].ToString();
            }
        
            con.Close();
        }

        protected void btnPrevous_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(chaine);
                SqlCommand cmd = new SqlCommand("select top 1 * from dept where deptno <@a order by deptno desc", con);
                cmd.Parameters.AddWithValue("a", int.Parse(txtNoDepartmenet.Text));
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNoDepartmenet.Text = dr[0].ToString();
                    txtNomDept.Text = dr[1].ToString();
                    txtLocation.Text = dr[2].ToString();
                }

                con.Close();
            }
            catch (Exception ex)
            {

                Response.Write(ex.Message);
            }
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    SqlConnection con = new SqlConnection(chaine);
                    SqlCommand cmd = new SqlCommand("select top 1 * from dept where deptno >@a order by deptno ", con);
                    cmd.Parameters.AddWithValue("a", int.Parse(txtNoDepartmenet.Text));
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtNoDepartmenet.Text = dr[0].ToString();
                        txtNomDept.Text = dr[1].ToString();
                        txtLocation.Text = dr[2].ToString();
                    }

                    con.Close();
                }
                catch (Exception ex)
                {

                    Response.Write(ex.Message);
                }
            }
            catch (Exception)
            {

                throw;
            }

        }

        protected void btnLast_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(chaine);
            SqlCommand cmd = new SqlCommand("select top 1 * from dept order by deptno desc", con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtNoDepartmenet.Text = dr[0].ToString();
                txtNomDept.Text = dr[1].ToString();
                txtLocation.Text = dr[2].ToString();
            }

            con.Close();

        }

        protected void gridDepartement_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            GridViewRow row = gridDepartement.SelectedRow;

            txtNoDepartmenet.Text = row.Cells[1].Text;
            txtNomDept.Text = row.Cells[2].Text;
            txtLocation.Text = row.Cells[3].Text;
            etat_textbox(true); txtNoDepartmenet.Enabled = false;

        }
        
    }
}