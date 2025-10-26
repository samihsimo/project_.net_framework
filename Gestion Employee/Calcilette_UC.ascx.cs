using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_Employee
{
    public partial class Calcilette_UC : System.Web.UI.UserControl
    {
        public char Operation {
            get {
                if (rdAdd.Checked)
                    return '+';
                else if (rdSuostrait.Checked)
                    return '-';
                else if (rdMulti.Checked)
                    return '*';
                else
                    return '/';
            }
        }
        public float Number1 {
            get { return float.Parse(txtZ1.Text); }
        }
        public float Number2
        {
            get { return float.Parse(txtZ2.Text); }
        }
        public float result { get { return float.Parse(txtResult.Text); } }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void radiosOperations_SelectedIndexChanged(object sender, EventArgs e)
        {
            Page.Validate();
            if (Page.IsValid)
            {
                if (rdAdd.Checked)
                    txtResult.Text = (float.Parse(txtZ1.Text) + float.Parse(txtZ2.Text)).ToString();
                else if (rdSuostrait.Checked)
                    txtResult.Text = (float.Parse(txtZ1.Text) - float.Parse(txtZ2.Text)).ToString();
                else if (rdMulti.Checked)
                    txtResult.Text = (float.Parse(txtZ1.Text) * float.Parse(txtZ2.Text)).ToString();
                else
                    txtResult.Text = ((int)(float.Parse(txtZ1.Text) / float.Parse(txtZ2.Text))).ToString();
            }
        }
    }
}