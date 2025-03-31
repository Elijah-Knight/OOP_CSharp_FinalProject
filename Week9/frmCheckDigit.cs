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
 * Class: ITD-2343
 * Name: Elijah Knight
 * Date Due: 3-9-2025
 */

namespace module9_Knight_Project
{
    public partial class frmCheckDigit : Form
    {
        public frmCheckDigit()
        {
            InitializeComponent();
        }

        // Exit button event handler
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Reset button event handler
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtAccountNum.Text = "";
            txtConfirmNum.Text = "";
            txtPaymentAmount.Text = "";
            lblMessageArea.Text = "";
            txtAccountNum.Focus();
        }

        // Process button event handler
        private void btnProcess_Click(object sender, EventArgs e)
        {
            string message = ValidateInputs();
            lblMessageArea.Text = message;
        }

        // Validate user inputs
        private string ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtAccountNum.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmNum.Text) ||
                string.IsNullOrWhiteSpace(txtPaymentAmount.Text))
            {
                return "Error: All fields must be filled.";
            }

            if (!IsNumeric(txtAccountNum.Text) || !IsNumeric(txtConfirmNum.Text))
            {
                return "Error: Account numbers must be numeric.";
            }

            if (txtAccountNum.Text != txtConfirmNum.Text)
            {
                return "Error: Account numbers do not match.";
            }

            if (!decimal.TryParse(txtPaymentAmount.Text, out decimal paymentAmount))
            {
                return "Error: Payment amount must be a valid decimal number.";
            }

            if (!IsValidAccountNumber(txtAccountNum.Text))
            {
                return "Error: Invalid account number.";
            }

            string formattedAmount = FormatPaymentAmount(paymentAmount);
            string currentDate = DateTime.Now.ToString("MMMM d, yyyy");

            return $"A payment of {formattedAmount} was applied to account {txtAccountNum.Text} on {currentDate}.";
        }

        // Check if a string is numeric
        private bool IsNumeric(string input)
        {
            return long.TryParse(input, out _);
        }

        // Format the payment amount
        private string FormatPaymentAmount(decimal amount)
        {
            return amount.ToString("C2");
        }

        // Validate account number using check digit
        private bool IsValidAccountNumber(string accountNumber)
        {
            if (accountNumber.Length != 8)
            {
                return false;
            }

            int sum = 0;
            for (int i = 0; i < 7; i++)
            {
                sum += int.Parse(accountNumber[i].ToString());
            }

            int checkDigit = sum % 10;
            return checkDigit == int.Parse(accountNumber[7].ToString());
        }
    }
}
