using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_Employee
{
    public partial class XML_Operations : System.Web.UI.Page
    {
        static DataSet Ds;
        SqlConnection connection = new SqlConnection("Data Source=.;Initial Catalog=fadilizakaria;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                Charger();
            }
        }

        private void Charger()
        {
            SqlDataAdapter adapter = new SqlDataAdapter("select * from dept", connection.ConnectionString);
            Ds = new DataSet();
            adapter.Fill(Ds, "dept");
            adapter.SelectCommand = new SqlCommand("select * from Emp", connection);
            adapter.Fill(Ds, "emp");
           /* gridDepartement.DataSource = Ds.Tables["dept"];
            gridDepartement.DataBind();
            gridEmployee.DataSource = Ds.Tables["emp"];
            gridEmployee.DataBind();*/
        }

        private void EcrireXML()
        {
            FileStream Fs = new FileStream(Server.MapPath(txtFichier.Text + ".xml"), FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter writer = new StreamWriter(Fs);
            Ds.WriteXml(Fs, 0);
            writer.Close();
            Fs.Close();
        }

        private DataSet getSet()
        {
            FileStream Fs = new FileStream(Server.MapPath(txtFichier.Text + ".xml"), FileMode.OpenOrCreate, FileAccess.Read);
            StreamReader reader = new StreamReader(Fs);
            DataSet set = new DataSet();
            set.ReadXml(reader);
            reader.Close();
            Fs.Close();
            return set;
        }

        private void LireXml()
        {
            DataSet set = getSet();
            gridDepartement.DataSource = set.Tables["dept"];
            gridDepartement.DataBind();
            gridEmployee.DataSource = set.Tables["emp"];
            gridEmployee.DataBind();
        }

        private void AlimenterLaTable()
        {
            connection.Open();
            DataSet set2 = getSet();
            SqlCommand Cmd;
            foreach (DataRow row in set2.Tables["dept"].Rows)
            {
                Cmd = new SqlCommand("insert into dept1 values(@no, @nom, @location)", connection);
                Cmd.Parameters.AddWithValue("@no", row[0].ToString());
                Cmd.Parameters.AddWithValue("@nom", row[1].ToString());
                Cmd.Parameters.AddWithValue("@location", row[2].ToString());
                Cmd.ExecuteNonQuery();
            }
            foreach (DataRow row in set2.Tables["emp"].Rows)
            {
                Cmd = new SqlCommand("insert into emp1 values(@empno, @nom, @commission, @fonction, @mgr, @deptno)", connection);
                Cmd.Parameters.AddWithValue("@empno", row[0].ToString());
                Cmd.Parameters.AddWithValue("@nom", row[1].ToString());
                Cmd.Parameters.AddWithValue("@commission", row[2].ToString());
                Cmd.Parameters.AddWithValue("@fonction", row[3].ToString());
                Cmd.Parameters.AddWithValue("@mgr", row[4].ToString());
                Cmd.Parameters.AddWithValue("@deptno", row[5].ToString());
                Cmd.ExecuteNonQuery();
            }
            connection.Close();
        }

        private void AlimenterLaTableModeDeco()
        {
            DataSet set2 = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter("select * from dept1", connection);
            SqlDataAdapter adapter2 = new SqlDataAdapter("select * from emp1", connection);
            adapter.Fill(set2, "dept");
            adapter2.Fill(set2, "emp");
            set2 = getSet();
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            adapter.Update(set2.Tables["dept"]);
             builder = new SqlCommandBuilder(adapter2);
            adapter2.Update(set2.Tables["emp"]);
        }

        protected void btnEcrire_Click(object sender, EventArgs e)
        {
            btnEcrire.Enabled = false;
            btnLire.Enabled = true;
            EcrireXML();
        }

        protected void btnLire_Click(object sender, EventArgs e)
        {
            LireXml();
        }

        protected void btnAlimenter_Click(object sender, EventArgs e)
        {
            AlimenterLaTable();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            AlimenterLaTableModeDeco();
        }
    }
}