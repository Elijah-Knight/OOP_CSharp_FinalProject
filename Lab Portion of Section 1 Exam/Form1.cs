using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

//  Name:       Elijah Knight
//  Trimester:  Spring 2025
//  Class:      ITD-2343
//  Due Date:   February 2, 2025

namespace week04_Knight_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void btnA_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "A";
        }

        private void btnE_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "E";
        }

        private void btnI_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "I";
        }

        private void btnO_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "O";
        }

        private void btnU_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "U";
        }

        private void btnY_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "Y";
        }

        private void btnT_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "T";
        }

        private void btnS_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "S";
        }

        private void btnR_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "R";
        }

        private void btnF_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "F";
        }

        private void btnL_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "L";
        }

        private void btnG_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "G";
        }

        private void btnH_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "H";
        }

        private void btnJ_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "J";
        }

        private void btnK_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "K";
        }

        private void btnZ_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "Z";
        }

        private void btnW_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "W";
        }

        private void btnP_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "P";
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "X";
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "C";
        }

        private void btnV_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "V";
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "D";
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "B";
        }

        private void btnN_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "N";
        }

        private void btnM_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "M";
        }

        private void btnQ_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "Q";
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += "0";
        }

        private void btnPeriod_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += ".";
        }

        private void btnBlank_Click(object sender, EventArgs e)
        {
            txtbxMessage.Text += " ";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtbxMessage.Clear();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            lblReader.Text += txtbxMessage.Text + "\r\t";
            txtbxMessage.Clear();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
