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
* Name: Elijah Knight
* Class: ITD-2343
* Due Date: 02-05-2025
*/

namespace Module4Project
{
    public partial class frmOfDataTypes : Form
    {
        public frmOfDataTypes()
        {
            InitializeComponent();
        }

        //The code for the Clear button to clear the label
        private void btnClear_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = "";
        }

        //The code for the exit button to close the application
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        //
        //These are the code for the calculation buttons
        //
        private void btnInt_Click(object sender, EventArgs e)
        {
            // Performs integer division (truncates decimals) and displays the result
            int leftOperand = 10;
            int rightOperand = 3;
            int result = leftOperand / rightOperand;

            lblTheDominator.Text = String.Format("{0} / {1} = {2}", leftOperand, rightOperand, result);
        }

        private void btnByte_Click(object sender, EventArgs e)
        {
            // Adds two byte values and displays the result
            byte leftOperand = 20;
            byte rightOperand = 10;
            byte result = (byte)(leftOperand + rightOperand);

            lblTheDominator.Text = String.Format("{0} + {1} = {2}", leftOperand, rightOperand, result);
        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
            // Performs decimal division and formats output to two decimal places
            decimal leftOperand = 7m;
            decimal rightOperand = 2m;
            decimal result = leftOperand / rightOperand;

            lblTheDominator.Text = String.Format("{0} / {1} = {2:F2}", leftOperand, rightOperand, result);
        }

        private void btnShort_Click_1(object sender, EventArgs e)
        {
            // Subtracts two short values and displays the result
            short leftOperand = 500;
            short rightOperand = 200;
            short result = (short)(leftOperand - rightOperand);

            lblTheDominator.Text = String.Format("{0} - {1} = {2}", leftOperand, rightOperand, result);
        }

        private void btnLong_Click(object sender, EventArgs e)
        {
            // Computes modulus of two long values and displays the remainder
            long leftOperand = 100;
            long rightOperand = 30;
            long result = leftOperand % rightOperand;

            lblTheDominator.Text = String.Format("{0} % {1} = {2}", leftOperand, rightOperand, result);
        }

        private void btnFloat_Click(object sender, EventArgs e)
        {
            // Computes modulus of two float values and formats output to 7 decimal places
            float leftOperand = 10.1234567f;
            float rightOperand = 3.1f;
            float result = leftOperand % rightOperand;

            lblTheDominator.Text = String.Format("{0:F7} % {1:F7} = {2:F7}", leftOperand, rightOperand, result);
        }

        private void btnDouble_Click(object sender, EventArgs e)
        {
            // Performs decimal division with double values and formats output to 15 decimal places
            double leftOperand = 10.123456789012345;
            double rightOperand = 3.1;
            double result = leftOperand / rightOperand;

            lblTheDominator.Text = String.Format("{0:F15} / {1:F15} = {2:F15}", leftOperand, rightOperand, result);
        }

        private void btnPow_Click(object sender, EventArgs e)
        {
            // Calculates base number raised to an exponent using Math.Pow
            double baseNum = 2;
            double exponent = 3;
            double result = Math.Pow(baseNum, exponent);

            lblTheDominator.Text = String.Format("{0} raised to the power of {1} is {2}", baseNum, exponent, result);
        }

        private void btnRound_Click(object sender, EventArgs e)
        {
            // Rounds a double value to a specified number of decimal places
            double number = 7.56789;
            int decimalPlaces = 2; // This must be an integer
            double result = Math.Round(number, decimalPlaces);

            lblTheDominator.Text = String.Format("{0} rounded to {1} decimal places is {2}", number, decimalPlaces, result);
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            // Computes the square root of a number using Math.Sqrt
            double number = 16;
            double result = Math.Sqrt(number);

            lblTheDominator.Text = String.Format("The square root of {0} is {1}", number, result);
        }

    }
}
