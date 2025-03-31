using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Module3Exercise2Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Updated this to btnR_Click
        private void btnR_Click(object sender, EventArgs e)
        {
            lblMessage.Text = btnR.Text;
        }
        //Updated this to btnRed_Click
        private void btnRed_Click(object sender, EventArgs e)
        {
            lblMessage.BackColor = btnRed.BackColor;
        }
        //Updated this to btnBlue_Click
        private void btnBlue_Click(object sender, EventArgs e)
        {
            lblMessage.BackColor = btnBlue.BackColor;

        }

        private void btnL_Click(object sender, EventArgs e)
        {
            lblMessage.Text = button4.Text;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
