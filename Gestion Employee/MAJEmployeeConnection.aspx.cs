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
    public partial class MAJEmployeeConnection : System.Web.UI.Page
    {
        SqlDataReader reader;

        SqlConnection Connection = new SqlConnection("data source = .; database = fadilizakaria; Integrated Security = true");
        SqlCommand cmd;
        SqlDataSource source = new SqlDataSource();

        private void getEmp(SqlCommand cmd)
        {
            Connection.Open();
            reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                reader.Read();
                txtNumber.Text = reader.GetInt32(0).ToString();
                txtNom.Text = reader.GetString(1);
                txtSalaire.Text = reader.GetInt32(2).ToString();
                txtJob.Text = reader.GetString(3);
                txtComimission.Text = reader.GetInt32(4).ToString();
                if (reader[5] != DBNull.Value)
                    cmbMQR.SelectedValue = reader.GetInt32(5).ToString();
                else
                    cmbMQR.SelectedIndex = 0;
                cmbDept.SelectedValue = reader.GetInt32(6).ToString();
                reader.Close();
            }
            Connection.Close();
        }

        private void BindData()
        {
            source.SelectCommand = "select ndep, deptno from dept";
            source.ConnectionString = Connection.ConnectionString;
            cmbDept.DataSource = source;
            cmbDept.DataTextField = "ndep";
            cmbDept.DataValueField = "deptno";
            cmbDept.DataBind();

            source.SelectCommand = "select nom, empno from emp union select ' ', Convert(varchar, -1)";
            source.ConnectionString = Connection.ConnectionString;
            cmbMQR.DataSource = source;
            cmbMQR.DataTextField = "nom";
            cmbMQR.DataValueField = "empno";
            cmbMQR.DataBind();

            source.SelectCommand = "select * from Emp";
            source.ConnectionString = Connection.ConnectionString;
            gridEmployee.DataSource = source;
            gridEmployee.DataBind();

            cmd = new SqlCommand("select top 1 * from emp", Connection);
            getEmp(cmd);
            if (txtNumber.Text.Trim().Length > 0)
                ChangeEnabled_TEXTBOX(false);
        }

        private void onNavigation()
        {
            btnAdd.Text = "Ajouter";
            btnModifier.Text = "Modifier";
            btnSupprimer.Text = "Supprimer";
            ChangeEnabled_TEXTBOX(false);
        }

        private void ChangeEnabled_TEXTBOX(bool state)
        {
            txtNumber.Enabled = state;
            txtNom.Enabled = state;
            txtSalaire.Enabled = state;
            txtJob.Enabled = state;
            txtComimission.Enabled = state;
            cmbMQR.Enabled = state;
            cmbDept.Enabled = state;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] != null)
            {
                if (!Page.IsPostBack)
                {
                    BindData();
                }
            }
            else
                Response.Redirect("Login.aspx");
        }

        protected void btnFirst_Click(object sender, EventArgs e)
        {

            cmd = new SqlCommand("select top 1 * from emp", Connection);
            getEmp(cmd);
            onNavigation();
        }
    
        protected void btnLast_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand("select top 1 * from emp order by empno desc", Connection);
            getEmp(cmd);
            onNavigation();
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            if (txtNumber.Text.Trim().Length > 0)
                cmd = new SqlCommand("select top 1 * from emp where empno > " + txtNumber.Text + "", Connection);
            else
                cmd = new SqlCommand("select top 1 * from emp", Connection);
            getEmp(cmd);
            onNavigation();
        }

        protected void btnPrevous_Click(object sender, EventArgs e)
        {
            if (txtNumber.Text.Trim().Length > 0)
                cmd = new SqlCommand("select top 1 * from emp where empno < " + txtNumber.Text + " order by empno desc", Connection);
            else
                cmd = new SqlCommand("select top 1 * from emp", Connection);
            getEmp(cmd);
            onNavigation();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text.Equals("Ajouter"))
            {
                txtNumber.Text = "";
                txtNom.Text = "";
                txtJob.Text = "";
                txtSalaire.Text = "";
                txtComimission.Text = "";
                btnAdd.Text = "Valider";
                btnModifier.Text = "Modifier";
                btnSupprimer.Text = "Supprimer";
                ChangeEnabled_TEXTBOX(true);
            }
            else
            {
                try
                {
                    Connection.Open();
                    cmd = new SqlCommand("insert into Emp values(@empno, @nom, @salaire, @job, @commission, @mgr, @dept)", Connection);
                    cmd.Parameters.AddWithValue("@empno", int.Parse(txtNumber.Text));
                    cmd.Parameters.AddWithValue("@nom", txtNom.Text);
                    cmd.Parameters.AddWithValue("@salaire", int.Parse(txtSalaire.Text));
                    cmd.Parameters.AddWithValue("@job", txtJob.Text);
                    cmd.Parameters.AddWithValue("@commission", int.Parse(txtComimission.Text));
                    if (cmbMQR.SelectedIndex <= 0)
                        cmd.Parameters.AddWithValue("@mgr", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@mgr", int.Parse(cmbMQR.SelectedValue.ToString()));
                    cmd.Parameters.AddWithValue("@dept", int.Parse(cmbDept.Text));
                    cmd.ExecuteNonQuery();
                    btnAdd.Text = "Ajouter";
                    lblMessage.Attributes.CssStyle["Display"] = "none";
                    txtNumber.Text = "";
                    txtNom.Text = "";
                    txtJob.Text = "";
                    txtSalaire.Text = "";
                    txtComimission.Text = "";
                    Connection.Close();
                    BindData();
                }
                catch (SqlException exeception)
                {
                    lblMessage.Attributes.CssStyle["Display"] = "block";
                    if (exeception.Number == 2627)
                        lblMessage.Text = "Cette Employé Existe Déjà Dans La Liste Des Employée";
                    else if (exeception.Number == 547)
                        lblMessage.Text = "Le Code Du MQR ou Du le Département N'existe Pas Dans Votre BD.Vuille les vérifier";
                }
                catch (FormatException)
                {
                    lblMessage.Attributes.CssStyle["Display"] = "block";
                    lblMessage.Text = "Format D'entrée Incorrect";
                }
                finally
                {
                    Connection.Close();
                }
            }
        }

        protected void btnModifier_Click(object sender, EventArgs e)
        {
            if (btnModifier.Text.Equals("Modifier"))
            {
                ChangeEnabled_TEXTBOX(true);
                txtNumber.Enabled = false;
                btnModifier.Text = "Valider";
                btnAdd.Text = "Ajouter";
                btnSupprimer.Text = "Supprimer";
            }
            else
            {
                try
                {
                    Connection.Open();
                    cmd = new SqlCommand("update emp set Nom  = @nom, salaire = @salaire, job = @job, commission = @commission, mgr = @mgr, deptno = @dept where empno = @empno", Connection);
                    cmd.Parameters.AddWithValue("@empno", int.Parse(txtNumber.Text));
                    cmd.Parameters.AddWithValue("@nom", txtNom.Text);
                    cmd.Parameters.AddWithValue("@salaire", int.Parse(txtSalaire.Text));
                    cmd.Parameters.AddWithValue("@job", txtJob.Text);
                    cmd.Parameters.AddWithValue("@commission", int.Parse(txtComimission.Text));
                    if (cmbMQR.SelectedIndex <= 0)
                        cmd.Parameters.AddWithValue("@mgr", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@mgr", int.Parse(cmbMQR.SelectedValue.ToString()));
                    cmd.Parameters.AddWithValue("@dept", int.Parse(cmbDept.Text));
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        btnModifier.Text = "Modifier";
                        lblMessage.Attributes.CssStyle["Display"] = "none";
                        txtNumber.Text = "";
                        txtNom.Text = "";
                        txtJob.Text = "";
                        txtSalaire.Text = "";
                        txtComimission.Text = "";
                        Connection.Close();
                        BindData();
                    }
                    else
                    {
                        lblMessage.Attributes.CssStyle["Display"] = "block";
                        lblMessage.Text = "Cette Employée N'existe Pas Dans Votre BD";
                    }
                }
                catch (SqlException exeception)
                {
                    lblMessage.Attributes.CssStyle["Display"] = "block";
                    if (exeception.Number == 547)
                        lblMessage.Text = "Le Code Du MQR ou Du le Département N'existe Pas Dans Votre BD.Vuille les vérifier";
                }
                catch (FormatException)
                {
                    lblMessage.Attributes.CssStyle["Display"] = "block";
                    lblMessage.Text = "Format D'entrée Incorrect";
                }
                finally
                {
                    Connection.Close();
                }
            }
        }

        protected void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (btnSupprimer.Text.Equals("Supprimer"))
            {
                ChangeEnabled_TEXTBOX(true);
                txtNumber.Enabled = false;
                btnSupprimer.Text = "Valider";
                btnModifier.Text = "Modifier";
                btnAdd.Text = "Ajouter";
            }
            else
            {
                if (txtNumber.Text.Length > 0)
                {
                    try
                    {
                        Connection.Open();
                        cmd = new SqlCommand("delete from emp where empno = @empno", Connection);
                        cmd.Parameters.AddWithValue("@empno", int.Parse(txtNumber.Text));
                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            btnSupprimer.Text = "Supprimer";
                            lblMessage.Attributes.CssStyle["Display"] = "none";
                            txtNumber.Text = "";
                            txtNom.Text = "";
                            txtJob.Text = "";
                            txtSalaire.Text = "";
                            txtComimission.Text = "";
                            Connection.Close();
                            BindData();
                        }
                        else
                        {
                            lblMessage.Attributes.CssStyle["Display"] = "block";
                            lblMessage.Text = "Cette Employée N'existe Pas Dans Votre BD";
                        }
                    }
                    catch (FormatException)
                    {
                        lblMessage.Attributes.CssStyle["Display"] = "block";
                        lblMessage.Text = "Format D'entrée Incorrect";
                    }
                    finally
                    {
                        Connection.Close();
                    }
                }
            }
        }

        protected void gridEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}