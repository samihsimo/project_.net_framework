using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_Employee
{
    public partial class WebForm9 : System.Web.UI.Page
    { string chaine="server=.;database=fadilizakaria;trusted_connection=true";
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                SqlDataSource source = new SqlDataSource();
                source.ConnectionString = chaine;
                source.SelectCommand = "select dept.deptno,dept.ndep,dept.location,masse_sal from dept,(select deptno,sum(salaire)masse_sal from emp group by deptno)T where dept.deptno = T.deptno";
                GridView1.DataSource = source;
                GridView1.DataBind();

            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row=GridView1.SelectedRow;
        string numero=((Label)row.FindControl("lbldeptno")).Text;
            SqlDataSource source = new SqlDataSource();
            source.ConnectionString = chaine;
            source.SelectCommand = "select empno,nom,salaire,commission,deptno  from emp where deptno="+int.Parse(numero);
            GridView2.DataSource = source;
            GridView2.DataBind();
            GridView3.DataSource = null;
            GridView3.DataBind();
        }

        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = GridView2.SelectedRow;
            string numero = ((Label)row.FindControl("lblempno")).Text;
            SqlDataSource source = new SqlDataSource();
            source.ConnectionString = chaine;
            source.SelectCommand = "select * from activite  where empno=" + int.Parse(numero);
            GridView3.DataSource = source;
            GridView3.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

        }
    }
}