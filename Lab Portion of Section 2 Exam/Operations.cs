using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sect2_ExamLab_ElijahKnight_Project
{
    public partial class Operations: Form
    {
        public Operations()
        {
            InitializeComponent();
            txtOperand1.Visible = false;
            txtOperand2.Visible = false;
        }

        public void CalculationsForm()
        {
            InitializeComponent();
            CenterToScreen();

            // Initially, hide the text boxes and disable the buttons.
            txtOperand1.Visible = false;
            txtOperand2.Visible = false;
            btnDoModulus.Enabled = false;
            btnDoFactorial.Enabled = false;
            btnDoFibonacci.Enabled = false;
            lblMessage.Text = ""; // Clear any previous message
        }

        private void btnShowModulus_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Enter two numbers for the Modulus operation and click Modulus:";
            txtOperand1.Visible = true;
            txtOperand2.Visible = true;
            btnDoModulus.Enabled = true;
            btnDoFactorial.Enabled = false;
            btnDoFibonacci.Enabled = false;
        }

        private void btnDoModulus_Click(object sender, EventArgs e)
        {
            try
            {
                int num1 = int.Parse(txtOperand1.Text);
                int num2 = int.Parse(txtOperand2.Text);
                if (num2 == 0)
                {
                    lblMessage.Text = "Cannot divide by zero.";
                    return;
                }

                int quotient = 0;
                int remainder = num1;

                while (remainder >= num2)
                {
                    remainder -= num2;
                    quotient++;
                }

                lblMessage.Text = $"{num1} divided by {num2} is {quotient} with a remainder of {remainder}.";
            }
            catch (Exception)
            {
                lblMessage.Text = "Invalid input. Please enter valid numbers.";
            }
        }

        private void btnShowFactorial_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Enter a number for the Factorial operation and click Factorial:";
            txtOperand1.Visible = true;
            txtOperand2.Visible = false; // Only one operand for factorial
            btnDoFactorial.Enabled = true;
            btnDoModulus.Enabled = false;
            btnDoFibonacci.Enabled = false;
        }

        private void btnDoFactorial_Click(object sender, EventArgs e)
        {
            try
            {
                int num = int.Parse(txtOperand1.Text);
                if (num < 0)
                {
                    lblMessage.Text = "Factorial is not defined for negative numbers.";
                    return;
                }
                else if (num > 15)
                {
                    lblMessage.Text = "Please enter a number less than or equal to 15.";
                    return;
                }

                long result = 1;
                for (int i = 1; i <= num; i++)
                {
                    result *= i;
                }

                lblMessage.Text = $"{num}! = {result}";
            }
            catch (Exception)
            {
                lblMessage.Text = "Invalid input. Please enter a valid number.";
            }
        }

        private void btnShowFibonacci_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Enter a number for the Fibonacci sequence and click Fibonacci:";
            txtOperand1.Visible = true;
            txtOperand2.Visible = false; // Only one operand for Fibonacci
            btnDoFibonacci.Enabled = true;
            btnDoModulus.Enabled = false;
            btnDoFactorial.Enabled = false;
        }

        private void btnDoFibonacci_Click(object sender, EventArgs e)
        {
            try
            {
                int num = int.Parse(txtOperand1.Text);

                // Check if the input number exceeds 200
                if (num < 0)
                {
                    lblMessage.Text = "Fibonacci is not defined for negative numbers.";
                    return;
                }
                else if (num > 45)
                {
                    lblMessage.Text = "Please enter a number less than or equal to 45.";
                    return;
                }

                long a = 0, b = 1, temp;
                string sequence = "0";

                for (int i = 1; i < num; i++)
                {
                    temp = a + b;
                    sequence += ", " + temp;
                    a = b;
                    b = temp;
                }

                lblMessage.Text = $"First {num} numbers in the Fibonacci sequence: {sequence}";
            }
            catch (Exception)
            {
                lblMessage.Text = "Invalid input. Please enter a valid number.";
            }
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Thank you for using the operations application!", "Goodbye");
            Close();
        }

    }
}
