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
 Name:      Elijah Knight
 Class:     ITD-2343
 Due Date:  2-9-2025
 */

namespace Project5Knight
{
    public partial class frmChoices : Form
    {
        public frmChoices()
        {
            InitializeComponent();
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear the textboxes
            txtboxLeftNum.Text = "";
            txtboxRightNum.Text = "";
            txtboxNumChecked.Text = "";

            // Clear the message label
            lblUserMessage.Text = "";

            // Set focus back to the first textbox
            txtboxLeftNum.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            // Try to parse the numbers entered by the user
            bool isLeftValid = int.TryParse(txtboxLeftNum.Text, out int leftNum);
            bool isRightValid = int.TryParse(txtboxRightNum.Text, out int rightNum);
            bool isCheckValid = int.TryParse(txtboxNumChecked.Text, out int checkNum);

            // Check for invalid inputs
            if (!isLeftValid || !isRightValid || !isCheckValid)
            {
                lblUserMessage.Text = "Please enter valid numbers in all fields.";
                txtboxNumChecked.Clear();  // Clear the checked value textbox
                txtboxNumChecked.Focus();  // Return focus to the checked value textbox
                return;
            }

            // Ensure the right number is larger than the left number
            if (rightNum <= leftNum)
            {
                lblUserMessage.Text = "The right number must be larger than the left number.";
                txtboxNumChecked.Clear();
                txtboxNumChecked.Focus();
                return;
            }

            // Now, check the position of the checkNum
            if (checkNum == leftNum)
            {
                lblUserMessage.Text = $"The number is equal to the Lower End of the range ({leftNum}).";
            }
            else if (checkNum == rightNum)
            {
                lblUserMessage.Text = $"The number is equal to the Upper End of the range ({rightNum}).";
            }
            else if (checkNum < leftNum)
            {
                lblUserMessage.Text = $"The number is lower than the low end of the range ({leftNum}).";
            }
            else if (checkNum > rightNum)
            {
                lblUserMessage.Text = $"The number is greater than the high end of the range ({rightNum}).";
            }
            else
            {
                lblUserMessage.Text = $"The number is within the range of {leftNum} and {rightNum}.";
            }

            // Clear the checked number and refocus for quick entry
            txtboxNumChecked.Clear();
            txtboxNumChecked.Focus();
        }


    }
}
