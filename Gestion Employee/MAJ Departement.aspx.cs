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
    public partial class MAJ_Deperatiement : System.Web.UI.Page
    {
        SqlConnection Connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["fadilizakariaConnectionString"].ConnectionString);
        static DataTable dataTable = new DataTable();
        static int index;
        static SqlDataAdapter dataAdapter;
        static DataSet set;
        SqlCommandBuilder builder;
        static SortedList<string, string> listChamps = new SortedList<string, string>();
        
        private void RemplirData()
        {
            set = new DataSet();
            dataTable = new DataTable();
            Connection.Open();
            dataAdapter = new SqlDataAdapter("select deptno as [Numéro Département], ndep as [Nom Département], location from dept", Connection);
            dataAdapter.Fill(set, "tabDept");

           builder  = new SqlCommandBuilder(dataAdapter);

           dataTable = set.Tables[0];
        

            gridDepartement.DataSource = dataTable;
            gridDepartement.DataBind();
            Connection.Close();
            if (dataTable.Rows.Count > 0)
                navigate(0);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                RemplirData();
                if (listChamps.Count == 0)
                {
                    listChamps.Add("Numéro Département", "Desc");
                    listChamps.Add("Nom Département", "Desc");
                    listChamps.Add("location", "Desc");
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {   
            if (btnAdd.Text.Equals("Ajouter"))
            {
                txtNoDepartmenet.Text = "";
                txtNomDept.Text = "";
                txtLocation.Text = "";
                txtNoDepartmenet.Enabled = true;
                txtNomDept.Enabled = true;
                txtLocation.Enabled = true;
                btnAdd.Text = "Valider";
            }
            else
            {
                Page.Validate();
                if (Page.IsValid)
                {
                    dataTable.Rows.Add(int.Parse(txtNoDepartmenet.Text), txtNomDept.Text, txtLocation.Text);
                    btnAdd.Text = "Ajouter";
                    txtNoDepartmenet.Text = "";
                    txtNomDept.Text = "";
                    txtLocation.Text = "";
                    navigate(0);
                    gridDepartement.DataSource = dataTable;
                    gridDepartement.DataBind();
                }
            }
        }

        protected void btnModifier_Click(object sender, EventArgs e)
        {
            if (btnModifier.Text.Equals("Modifier"))
            {
                txtNoDepartmenet.Enabled = false;
                txtNomDept.Enabled = true;
                txtLocation.Enabled = true;
                btnModifier.Text = "Valider";
            }
            else
            {
                Page.Validate();
                if (Page.IsValid)
                {
                    dataTable.Rows[index][1] = txtNomDept.Text;
                    dataTable.Rows[index][2] = txtLocation.Text;
                    btnModifier.Text = "Modifier";
                    navigate(0);
                    gridDepartement.DataSource = dataTable;
                    gridDepartement.DataBind();
                }
            }
        }

        protected void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (btnSupprimer.Text.Equals("Supprimer"))
            {
                txtNoDepartmenet.Enabled = false;
                txtNomDept.Enabled = false;
                txtLocation.Enabled = false;
                btnSupprimer.Text = "Valider";
            }
            else
            {
                Page.Validate();
                if (Page.IsValid)
                {
                    dataTable.Rows[index].Delete();
                    btnSupprimer.Text = "Supprimer";
                    gridDepartement.DataSource = dataTable;
                    gridDepartement.DataBind();
                    index = 0;
                    navigate(index);
                }
            }
        }

        protected void btnFirst_Click(object sender, EventArgs e)
        {
            if(dataTable.Rows.Count> 0)
            {
                index = 0;
                navigate(index);
            }
        }

        protected void btnPrevous_Click(object sender, EventArgs e)
        {
            if (dataTable.Rows.Count > 0)
            {
                if(index != 0)
                {
                    index--;
                }
                else
                {
                    index = 0;
                }
                navigate(index);
            }
        }
        
        protected void btnNext_Click(object sender, EventArgs e)
        {
            if (dataTable.Rows.Count > 0)
            {
                if (index < dataTable.Rows.Count - 1)
                    index++;
                else
                    index = dataTable.Rows.Count - 1;
                navigate(index);
            }
        }

        protected void btnLast_Click(object sender, EventArgs e)
        {
            if (dataTable.Rows.Count > 0)
            {
                index = dataTable.Rows.Count - 1;
                navigate(index);
            }
        }

        private void navigate(int index)
        {
            txtNoDepartmenet.Enabled = false;
            txtNomDept.Enabled = false;
            txtLocation.Enabled = false;
            txtNoDepartmenet.Text = dataTable.Rows[index][0].ToString();
            txtNomDept.Text = dataTable.Rows[index][1].ToString();
            txtLocation.Text = dataTable.Rows[index][2].ToString();

        }

        protected void btnEnregistrer_Click(object sender, EventArgs e)
        {
            dataAdapter.Update(dataTable);
            RemplirData();
            
            gridDepartement.DataSource = dataTable;
        }

        protected void gridDepartement_Sorting(object sender, GridViewSortEventArgs e)
        {
            if (listChamps[e.SortExpression].ToString().Trim().Equals("Asc"))
                listChamps[e.SortExpression] = "Desc";
            else
                listChamps[e.SortExpression] = "Asc";
            
            DataView view = new DataView(dataTable);
            view.Sort = e.SortExpression + " " + listChamps[e.SortExpression].ToString();
            gridDepartement.DataSource = view;
            gridDepartement.DataBind();
        }

        private int getIndex_DataTable(int numDept)
        {
            foreach(DataRow ro in dataTable.Rows)
            {
                if (int.Parse(ro[0].ToString()) == numDept)
                    return dataTable.Rows.IndexOf(ro);
            }
            return -1;
        }

        protected void gridDepartement_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            
        }

        protected void gridDepartement_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gridDepartement.PageIndex = e.NewPageIndex;
            gridDepartement.DataSource = dataTable;
            gridDepartement.DataBind();
        }

        protected void gridDepartement_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gridDepartement.SelectedRow;
            index = getIndex_DataTable(int.Parse(row.Cells[1].Text));
            navigate(index);
        }
    }
}