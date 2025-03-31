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
 * Name:    Elijah Knight
 * Class:   ITD-2343
 * Date:    2-23-2025
 */


namespace Sect2Exam_Knight_Project
{
    public partial class frmBaseConverter : Form
    {
        public frmBaseConverter()
        {
            InitializeComponent();
        }

        // Clear button functionality
        private void btnClear_Click(object sender, EventArgs e)
        {
            lblConvertedNum.Text = "";
            txtbxConvertFrom.Text = "";
            txtbxBase.Text = "";
        }

        // Exit button functionality
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Single method to convert an integer to the specified base (2-16)
        private string ConvertToBase(int number, int baseNum)
        {
            // Base validation
            if (baseNum < 2 || baseNum > 16)
            {
                lblConvertedNum.ForeColor = Color.Red;
                throw new ArgumentException("Base must be between 2 and 16.");
            }

            string chars = "0123456789ABCDEF";
            string result = "";

            do
            {
                lblConvertedNum.ForeColor = Color.Black;
                result = chars[number % baseNum] + result;
                number /= baseNum;
            } while (number > 0);

            // Add the Nx prefix: Handle Hex differently to use "0x"
            if (baseNum == 16)
            {
                return "0x" + result;
            }
            else
            {
                return baseNum + "x" + result;
            }
        }

        // Process button functionality (Manual conversion)
        private void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if the input for number is a valid integer first
                if (int.TryParse(txtbxConvertFrom.Text, out int number))
                {
                    // Validate base input (ensure it's a valid integer and not a decimal)
                    if (!int.TryParse(txtbxBase.Text, out int baseNum) || txtbxBase.Text.Contains("."))
                    {
                        lblConvertedNum.ForeColor = Color.Red;
                        lblConvertedNum.Text = "Invalid base: Please enter a whole number between 2 and 16.";
                        return;
                    }

                    // Validate if the base is within the valid range
                    if (baseNum < 2 || baseNum > 16)
                    {
                        lblConvertedNum.ForeColor = Color.Red;
                        lblConvertedNum.Text = "Base must be between 2 and 16.";
                        return;
                    }

                    // Check if the number is positive
                    if (number < 0)
                    {
                        lblConvertedNum.ForeColor = Color.Red;
                        lblConvertedNum.Text = "Please choose a positive number.";
                        return;
                    }

                    // If everything is valid, convert to the specified base
                    lblConvertedNum.Text = ConvertToBase(number, baseNum);
                }
                else if (txtbxConvertFrom.Text.Contains("."))
                {
                    // If the number input contains a decimal, show this message
                    lblConvertedNum.ForeColor = Color.Red;
                    lblConvertedNum.Text = "Invalid input: Please enter a whole number, not a decimal.";
                }
                else
                {
                    // If the number input is not a valid integer and not a decimal, it's text or another invalid input
                    lblConvertedNum.ForeColor = Color.Red;
                    lblConvertedNum.Text = "Invalid input: Please enter a valid integer.";
                }
            }
            catch (ArgumentException ex)
            {
                lblConvertedNum.ForeColor = Color.Red;
                lblConvertedNum.Text = ex.Message;
            }
            catch (OverflowException)
            {
                lblConvertedNum.ForeColor = Color.Red;
                lblConvertedNum.Text = "Your number is too large or too small.";
            }
            catch (Exception)
            {
                lblConvertedNum.ForeColor = Color.Red;
                lblConvertedNum.Text = "An unexpected error occurred.";
            }
        }


        // Quick-select base buttons
        private void btnBinary_Click(object sender, EventArgs e)
        {
            ConvertAndDisplay(2);
            txtbxBase.Text = "2";
        }

        private void btnOctal_Click(object sender, EventArgs e)
        {
            ConvertAndDisplay(8);
            txtbxBase.Text = "8";
        }

        private void btnHex_Click(object sender, EventArgs e)
        {
            ConvertAndDisplay(16);
            txtbxBase.Text = "16";
        }

        private void btnBase6_Click(object sender, EventArgs e)
        {
            ConvertAndDisplay(6);
            txtbxBase.Text = "6";
        }

        private void btnBase9_Click(object sender, EventArgs e)
        {
            ConvertAndDisplay(9);
            txtbxBase.Text = "9";
        }

        // Helper method for quick base conversion buttons
        private void ConvertAndDisplay(int baseNum)
        {
            try
            {
                int number = int.Parse(txtbxConvertFrom.Text);

                // Check if the number is positive
                if (number < 0)
                {
                    lblConvertedNum.ForeColor = Color.Red;
                    lblConvertedNum.Text = "Please choose a positive number.";
                    return;
                }

                lblConvertedNum.Text = ConvertToBase(number, baseNum);
            }
            catch (FormatException)
            {
                lblConvertedNum.ForeColor = Color.Red;
                lblConvertedNum.Text = "Invalid input: Please enter valid numbers.";
            }
            catch (ArgumentException ex)
            {
                lblConvertedNum.ForeColor = Color.Red;
                lblConvertedNum.Text = ex.Message;  // Catches base validation error
            }
            catch (Exception)
            {
                lblConvertedNum.ForeColor = Color.Red;
                lblConvertedNum.Text = "An unexpected error occurred.";
            }
        }

    }
}
