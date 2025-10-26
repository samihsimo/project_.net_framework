using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Gestion_Employee
{
    public partial class OperationsUC : System.Web.UI.UserControl
    {
        public RadioButton radioButton
        {
            get
            {
                if (rdAdd.Checked)
                    return rdAdd;
                else if (rdSuostrait.Checked)
                    return rdSuostrait;
                else if (rdMulti.Checked)
                    return rdMulti;
                else
                    return rdDivision;
            }
        }

        private bool isDouble(float f)
        {
            try
            {
                if (float.TryParse(f.ToString(), out float result))
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        Calculate2 fr;

        float Z1, Z2;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void radiosOperations_SelectedIndexChanged(object sender, EventArgs e)
        {
            fr = (Calculate2)Parent.Page;
            Z1 = fr.Z1;
            Z2 = fr.Z2;
            if (isDouble(Z1) && isDouble(Z2))
            {
                RadioButton rdButton = (RadioButton)sender;
                if (rdButton.Text.Equals("Addition"))
                    fr.result = Z1 + Z2;
                else if (rdButton.Text.Equals("Soustraction"))
                    fr.result = Z1 - Z2;
                else if (rdButton.Text.Equals("Multiplication"))
                    fr.result = Z1 * Z2;
                else
                    fr.result = Z1 / Z2;
            }
        }
    }
}