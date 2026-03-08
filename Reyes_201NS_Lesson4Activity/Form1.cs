using System;
using System.Windows.Forms;

namespace Reyes_201NS_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Calculate button: demonstrates exception handling for invalid numeric input
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Use Parse inside try/catch to illustrate exception handling as requested
                decimal rate = decimal.Parse(txtRatePerHour.Text.Trim());
                decimal hours = decimal.Parse(txtNoOfHours.Text.Trim());

                // Basic computation
                decimal gross = rate * hours;

                // Placeholder: no deductions implemented — net = gross for now
                decimal net = gross;

                txtGrossIncome.Text = gross.ToString("F2");
                txtNetIncome.Text = net.ToString("F2");
            }
            catch (FormatException)
            {
                // show friendly message when user types characters instead of numbers
                MessageBox.Show("Please enter valid numeric values for Rate per Hour and No. of Hours.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Set focus back to first invalid field (try to place cursor in rate)
                txtRatePerHour.Focus();
            }
            catch (OverflowException)
            {
                MessageBox.Show("The entered number is too large. Enter smaller numeric values.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Generic fallback
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtRatePerHour.Clear();
            txtNoOfHours.Clear();
            txtGrossIncome.Clear();
            txtNetIncome.Clear();
            txtRatePerHour.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
