using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/*
 *  Name:       Elijah Knight
 *  Class:      ITD-2343
 *  Due Date:   March 23, 2025
 */

namespace module11_Knight_Project
{
    public partial class frmRadioStar : Form
    {
        public frmRadioStar()
        {
            InitializeComponent();
            CenterToScreen();
            ResetForm();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtLeftOperand.Text = "";
            txtRightOperand.Text = "";
            lblMessageOutput.Text = "";
            rdoAdd.Checked = true;
            chkVerboseMode.Checked = true;
            txtLeftOperand.Focus();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int leftOperand = 0, rightOperand = 0;
            string errorMessage = "";

            if (string.IsNullOrWhiteSpace(txtLeftOperand.Text))
                errorMessage += "Left operand cannot be blank.\n";
            else if (!int.TryParse(txtLeftOperand.Text, out leftOperand))
                errorMessage += "Left operand must be a valid integer (no symbols, letters, or decimals).\n";
            else if (leftOperand < int.MinValue || leftOperand > int.MaxValue)
                errorMessage += "Left operand is out of acceptable range.\n";

            if (string.IsNullOrWhiteSpace(txtRightOperand.Text))
                errorMessage += "Right operand cannot be blank.\n";
            else if (!int.TryParse(txtRightOperand.Text, out rightOperand))
                errorMessage += "Right operand must be a valid integer (no symbols, letters, or decimals).\n";
            else if (rightOperand < int.MinValue || rightOperand > int.MaxValue)
                errorMessage += "Right operand is out of acceptable range.\n";

            if (!string.IsNullOrEmpty(errorMessage))
            {
                lblMessageOutput.Text = errorMessage;
                return;
            }

            if (rdoDivide.Checked || rdoModulus.Checked)
            {
                if (rightOperand == 0)
                {
                    lblMessageOutput.Text = "Cannot divide or modulus by zero.";
                    return;
                }
            }

            if (rdoModulus.Checked && (leftOperand < 0 || rightOperand < 0))
            {
                lblMessageOutput.Text = "Modulus operation is not allowed on negative numbers.";
                return;
            }

            int result = 0;
            string operationSymbol = "";

            if (rdoAdd.Checked) { result = leftOperand + rightOperand; operationSymbol = " + "; }
            else if (rdoSubtract.Checked) { result = leftOperand - rightOperand; operationSymbol = " - "; }
            else if (rdoMultiply.Checked) { result = leftOperand * rightOperand; operationSymbol = " × "; }
            else if (rdoDivide.Checked) { result = leftOperand / rightOperand; operationSymbol = " ÷ "; }
            else if (rdoModulus.Checked) { result = leftOperand % rightOperand; operationSymbol = " % "; }

            lblMessageOutput.Text = chkVerboseMode.Checked
                ? $"{leftOperand}{operationSymbol}{rightOperand} = {result}"
                : $"The Answer is: {result}";
        }

    }
}
