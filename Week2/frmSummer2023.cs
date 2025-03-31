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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

/* Elijah Knight, 
 * ITD-2343 Object-Oriented Programming Using C#
 * Due January 19, 2025 */

namespace Week2_Knight_Project
{
    public partial class Summer_2023_Elijah_Knight : Form
    {
        public Summer_2023_Elijah_Knight()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Clears the large label in the middle
            LblBigText.Text = string.Empty;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Clears the text box
            txtInput.Text = string.Empty;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Closes the Application
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Saves the text in the text box to the large label in the middle
            LblBigText.Text = txtInput.Text;
        }
    }
}
