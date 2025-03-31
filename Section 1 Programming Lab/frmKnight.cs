using KnightLab_Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KnightLab_Project
{
    public partial class frmKnight : Form
    {
        // Store the original label text and color
        private string originalLabelText;
        private Color originalLabelBackColor;

        public frmKnight()
        {
            InitializeComponent();

            // This saves the label's original properties when the form loads
            originalLabelText = lblTheDominator.Text;
            originalLabelBackColor = lblTheDominator.BackColor;
        }

        private void btnClr_Click(object sender, EventArgs e)
        {
            // This button resets the label's text and background color
            lblTheDominator.Text = originalLabelText;
            lblTheDominator.BackColor = originalLabelBackColor;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // This button closes and terminates the program
            Application.Exit();
        }

        //These are the color buttons for changing the label's background color
        private void btnYlw_Click(object sender, EventArgs e)
        {
            lblTheDominator.BackColor= Color.Yellow;
        }

        private void btnBrwn_Click(object sender, EventArgs e)
        {
            lblTheDominator.BackColor= Color.SaddleBrown;
        }

        private void btnCyan_Click(object sender, EventArgs e)
        {
            lblTheDominator.BackColor = Color.Cyan;
        }

        //This button is setting the label background color to green
        private void btnGrn_Click(object sender, EventArgs e)
        {
            lblTheDominator.BackColor = Color.Green;
        }

        //This button is setting the label background color to fuchsia
        private void btnPink_Click(object sender, EventArgs e)
        {
            lblTheDominator.BackColor = Color.Fuchsia;
        }

        private void btnRed_Click(object sender, EventArgs e)
        {
            lblTheDominator.BackColor = Color.Red;
        }

        private void btnOrange_Click(object sender, EventArgs e)
        {
            lblTheDominator.BackColor = Color.Orange;
        }

        private void btnBlue_Click(object sender, EventArgs e)
        {
            lblTheDominator.BackColor = Color.Blue;
        }

        private void btnGrey_Click(object sender, EventArgs e)
        {
            lblTheDominator.BackColor = Color.Gray;
        }
        // These are the number buttons for printing a number to the label
        private void btnDigit1_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = btnDigit1.Text;
        }

        private void btnDigit2_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = btnDigit2.Text;
        }

        private void btnDigit3_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = btnDigit3.Text;
        }

        //This button is setting the label text to 4
        private void btnDigit4_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = btnDigit4.Text;
        }

        private void btnDigit5_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = btnDigit5.Text;
        }

        private void btnDigit6_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = btnDigit6.Text;
        }

        private void btnDigit7_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = btnDigit7.Text;
        }

        private void btnDigit8_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = btnDigit8.Text;
        }


        //This button is setting the label text to 9
        private void btnDigit9_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = btnDigit9.Text;
        }
    }
}
