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
    Date:   2-16-2025
 */

namespace Module6MethodsProjectDL
{
    public partial class frmMethodActing : Form
    {
        // Public Constants to use
        const byte ADD = 0;
        const byte SUBTRACT = 1;
        const byte MULTIPLY = 2;
        const byte DIVIDE = 3;
        const byte MODULUS = 4;

        public frmMethodActing()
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
                        MessageBox.Show("Error: Division by zero!");
                    break;
                case MODULUS:
                    if (right != 0)
                        result = left % right;
                    else
                        MessageBox.Show("Error: Modulus by zero!");
                    break;
            }

            return result;
        }

        // Helper Method to Get Input and Display Result
        private void CalculateAndDisplay(byte operation, string symbol)
        {
            decimal dLeft, dRight, dAnswer;
            string szLeft = txtBoxLeftOp.Text;
            string szRight = txtBoxRightOp.Text;

            if (decimal.TryParse(szLeft, out dLeft) && decimal.TryParse(szRight, out dRight))
            {
                dAnswer = PerformCalculation(dLeft, dRight, operation);
                lblAnswer.Text = $"{szLeft} {symbol} {szRight} = {dAnswer}";
            }
            else
            {
                MessageBox.Show("Error: Please enter valid numbers.");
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
            lblAnswer.Text = "";
        }
    }
}
