using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_Employee
{
    public partial class Calculate2 : System.Web.UI.Page
    {
        public float Z1
        {
            get { return float.Parse(txtZ1.Text); }
        }

        public float Z2
        {
            get { return float.Parse(txtZ2.Text); }
        }

        public float result
        {
            set { txtResult.Text = value.ToString(); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            OperationsUC.radioButton.CheckedChanged += RadioButton_CheckedChanged;
        }

        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            Page.Validate();
            if (Page.IsValid)
            {
                
            }
        }

       

        protected void txtZ1_TextChanged(object sender, EventArgs e)
        {
           
        }
    }
}