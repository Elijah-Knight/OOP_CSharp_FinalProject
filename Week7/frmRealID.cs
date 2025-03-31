using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


/*  Name:   Elijah Knight
    Class:  ITD-2343
    Date:   2-19-2025
 */

namespace Module6MethodsProjectDL
{
    public partial class frmRealID : Form
    {
        // Public Constants to use
        const byte ADD = 0;
        const byte SUBTRACT = 1;
        const byte MULTIPLY = 2;
        const byte DIVIDE = 3;
        const byte MODULUS = 4;

        public frmRealID()
        {
            InitializeComponent();
        }

        private decimal PerformCalculation(decimal left, decimal right, byte operation)
        {
            decimal result = 0.0m;

            switch (operation)
            {
                case ADD:
                    result = left + right;
                    break;
                case SUBTRACT:
                    result = left - right;
                    break;
                case MULTIPLY:
                    result = left * right;
                    break;
                case DIVIDE:
                    if (right != 0)
                        result = left / right;
                    else
                        throw new DivideByZeroException("Cannot divide by zero.");
                    break;
                case MODULUS:
                    if (right == 0)
                        throw new DivideByZeroException("Cannot perform modulus by zero.");
                    if (left < 0 || right < 0)
                        throw new ArgumentException("Modulus operation requires non-negative numbers.");
                    result = left % right;
                    break;
            }

            return result;
        }

        // Helper Method to Get Input, Validate, and Display Result
        private void CalculateAndDisplay(byte operation, string symbol)
        {
            decimal dLeft, dRight;
            string szLeft = txtBoxLeftOp.Text.Trim();
            string szRight = txtBoxRightOp.Text.Trim();
            string errorMessage = "";

            // Validate non-empty input
            if (string.IsNullOrEmpty(szLeft) || string.IsNullOrEmpty(szRight))
            {
                lblDisplay.ForeColor = System.Drawing.Color.Red;
                lblDisplay.Text = "Error: Both fields must be filled.";
                return;
            }

            try
            {
                // Validate numeric input
                if (!decimal.TryParse(szLeft, out dLeft))
                    errorMessage += "Error: Left operand is not a valid number.\n";

                if (!decimal.TryParse(szRight, out dRight))
                    errorMessage += "Error: Right operand is not a valid number.\n";

                // Handle specific validation cases
                if (operation == DIVIDE && dRight == 0)
                    errorMessage += "Error: Cannot divide by zero.\n";

                if (operation == MODULUS)
                {
                    if (dRight == 0)
                        errorMessage += "Error: Cannot perform modulus by zero.\n";
                    if (dLeft < 0 || dRight < 0)
                        errorMessage += "Error: Modulus requires non-negative numbers.\n";
                }

                // Display errors if any exist
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    lblDisplay.ForeColor = System.Drawing.Color.Red;
                    lblDisplay.Text = errorMessage.Trim();
                    return;
                }

                // Perform calculation
                decimal dAnswer = PerformCalculation(dLeft, dRight, operation);
                lblDisplay.ForeColor = System.Drawing.Color.Black; // Set valid result color
                lblDisplay.Text = $"{szLeft} {symbol} {szRight} = {dAnswer}";
            }
            catch (Exception ex)
            {
                lblDisplay.ForeColor = System.Drawing.Color.Red;
                lblDisplay.Text = "Unexpected Error: " + ex.Message;
            }
        }

        // Button Click Events Using the Single Method
        private void btnAdd_Click(object sender, EventArgs e) => CalculateAndDisplay(ADD, "+");
        private void btnSubtract_Click(object sender, EventArgs e) => CalculateAndDisplay(SUBTRACT, "-");
        private void btnMultiply_Click(object sender, EventArgs e) => CalculateAndDisplay(MULTIPLY, "*");
        private void btnDivide_Click(object sender, EventArgs e) => CalculateAndDisplay(DIVIDE, "/");
        private void btnModulus_Click(object sender, EventArgs e) => CalculateAndDisplay(MODULUS, "%");

        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBoxLeftOp.Text = "";
            txtBoxRightOp.Text = "";
            lblDisplay.Text = "";
            lblDisplay.ForeColor = System.Drawing.Color.Black;
        }
    }
}