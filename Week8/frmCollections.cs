using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/*  Class:      ITD-2343
 *  Name:       Elijah Knight
 *  Due Date:   March 5, 2025
 */


namespace module8_Knight_Project
{
    public partial class frmCollections: Form
 
        {
            private const int MinValue = -1217;
            private const int MaxValue = 1217;
            private const int MaxElements = 17;
            private int[] numberCollection = new int[MaxElements];
            private int count = 0;

            public frmCollections()
            {
                InitializeComponent();
                this.AcceptButton = btnAddNumber;
                this.CancelButton = btnExit;
            }

            private void btnExit_Click(object sender, EventArgs e)
            {
                Application.Exit();
            }

        private void btnAddNumber_Click(object sender, EventArgs e)
        {
            if (count >= MaxElements)
            {
                rtbStatsDisplay.Text = "The Collection is Full.";
                txtNumberInput.Clear();
                return;
            }

            if (int.TryParse(txtNumberInput.Text, out int number))
            {
                if (number < MinValue)
                {
                    rtbStatsDisplay.Text = "Value Out Of Range Error: Number too small.";
                }
                else if (number > MaxValue)
                {
                    rtbStatsDisplay.Text = "Value Out Of Range Error: Number too big.";
                }
                else
                {
                    numberCollection[count++] = number;
                    rtbStatsDisplay.Text = "Number added successfully.";
                    if (count <= MaxElements)
                    {
                        rtbCollectionDisplay.AppendText(number + Environment.NewLine);
                    }
                }
            }
            else
            {
                rtbStatsDisplay.Text = "Invalid input. Please enter an integer.";
            }

            txtNumberInput.Clear();
        }

        private void btnShowStats_Click(object sender, EventArgs e)
            {
                if (count == 0)
                {
                    rtbStatsDisplay.Text = "No numbers in collection to display statistics.";
                    return;
                }

                rtbCollectionDisplay.Clear();
                for (int i = 0; i < count; i++)
                {
                    rtbCollectionDisplay.AppendText(numberCollection[i] + Environment.NewLine);
                }

                int sum = 0;
                int high = numberCollection[0];
                int low = numberCollection[0];

                for (int i = 0; i < count; i++)
                {
                    sum += numberCollection[i];
                    if (numberCollection[i] > high) high = numberCollection[i];
                    if (numberCollection[i] < low) low = numberCollection[i];
                }

                double average = (double)sum / count;

                rtbStatsDisplay.Text = $"High Number: {high}{Environment.NewLine}" +
                                       $"Low Number: {low}{Environment.NewLine}" +
                                       $"Average: {average:F4}{Environment.NewLine}" +
                                       $"Total Numbers: {count}";

                Array.Clear(numberCollection, 0, numberCollection.Length);
                count = 0;
        }

            private void btnReset_Click(object sender, EventArgs e)
            {
                Array.Clear(numberCollection, 0, numberCollection.Length);
                count = 0;
                txtNumberInput.Clear();
                rtbCollectionDisplay.Clear();
                rtbStatsDisplay.Text = "Collection has been cleared.";
            }

    }

}
