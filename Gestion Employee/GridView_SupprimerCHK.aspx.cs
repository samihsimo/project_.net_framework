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
    public partial class GridView_SupprimerCHK : System.Web.UI.Page
    {
        SqlConnection Conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["fadilizakariaConnectionString"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
                Charger();
        }

        private void Charger()
        {
            SqlDataSource source = new SqlDataSource();
            source.ConnectionString = Conn.ConnectionString;
            source.SelectCommand = "select * from emp";
            GridView.DataSource = source;
            GridView.DataBind();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                Conn.Open();
                foreach(GridViewRow row in GridView.Rows)
                {
                    CheckBox chkSelectionner = (CheckBox)row.FindControl("CheckBoxSelect");
                    if(chkSelectionner.Checked)
                    {
                        Label lblNum = (Label)row.FindControl("lblEmpNo");
                        SqlCommand cmdDelete = new SqlCommand("delete from emp where empno = @empNo", Conn);
                        cmdDelete.Parameters.AddWithValue("@empNO", int.Parse(lblNum.Text));
                        cmdDelete.ExecuteNonQuery();
                        Charger();
                    }
                }
            }
            catch(SqlException Exception)
            {
                if (Exception.Number == 547)
                    Response.Write("Un Des Elements Selectionnées Est Un Chef, Veuillez Le Supprimer D'abord");
            }
            catch(Exception Err)
            {
                Response.Write(Err.Message);
            }
            finally
            {
                Conn.Close();
            }
        }

        protected void btnSaveIntoFile_Click(object sender, EventArgs e)
        {
            try
            {
                Stream stream = new FileStream(Server.MapPath("~/file_Employee.txt"), FileMode.Append, FileAccess.Write);
                StreamWriter writer = new StreamWriter(stream);
                writer.WriteLine("Date: " + DateTime.Now.ToString("dd-MM-yyyy HH:mm"));
                foreach (GridViewRow row in GridView.Rows)
                {               
                    CheckBox chkSelectionner = (CheckBox)row.FindControl("CheckBoxSelect");
                    if (chkSelectionner.Checked)
                    {
                        Label lblNum = (Label)row.FindControl("lblEmpNo");
                        Label lblNom = (Label)row.FindControl("lblNom");
                        Label lblComm = (Label)row.FindControl("lblCommission");
                        Label lblFonction = (Label)row.FindControl("lblFonction");
                        Label lblMGR = (Label)row.FindControl("lblMGR");
                        Label lblDeptNo = (Label)row.FindControl("lblDeptNo");

                        writer.WriteLine("Numéro Employée: " + lblNum.Text + " | Nom: " + lblNom.Text + " | Commission: " +
                            lblComm.Text + " | Fonction: " + lblFonction.Text + " | MGR: " + lblMGR.Text + " | DEPT N°: " + lblDeptNo.Text);
                        writer.WriteLine("------------------------------------------");
                    }
                }
                writer.Close();
            }
            catch (Exception Err)
            {
                Response.Write(Err.Message);
            }
        }

        protected void btnInserer_Click(object sender, EventArgs e)
        {
            try
            {
                Conn.Open();
                foreach (GridViewRow row in GridView.Rows)
                {
                    CheckBox chkSelectionner = (CheckBox)row.FindControl("CheckBoxSelect");
                    if (chkSelectionner.Checked)
                    {
                        Label lblNum = (Label)row.FindControl("lblEmpNo");
                        Label lblNom = (Label)row.FindControl("lblNom");
                        Label lblComm = (Label)row.FindControl("lblCommission");
                        Label lblFonction = (Label)row.FindControl("lblFonction");
                        Label lblMGR = (Label)row.FindControl("lblMGR");
                        Label lblDeptNo = (Label)row.FindControl("lblDeptNo");

                        SqlCommand command = new SqlCommand("insert into CopyEmp values(@NumEmpn, @nom, @Commn, @Fonct, @MGR, @DeptNo)", Conn);
                        command.Parameters.AddWithValue("@NumEmpn", int.Parse(lblNum.Text));
                        command.Parameters.AddWithValue("@nom", lblNom.Text);
                        command.Parameters.AddWithValue("@Commn", lblComm.Text);
                        command.Parameters.AddWithValue("@Fonct", lblFonction.Text);
                        command.Parameters.AddWithValue("@MGR", lblMGR.Text);
                        command.Parameters.AddWithValue("@DeptNo", lblDeptNo.Text);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception Err)
            {
                Response.Write(Err.Message);
            }
            finally
            {
                Conn.Close();
            }
        }
    }
}