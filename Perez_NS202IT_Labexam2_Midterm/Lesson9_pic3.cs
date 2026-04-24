using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perez_NS202IT_Labexam2_Midterm
{
    public partial class Lesson9_pic3 : Form
    {
        public Lesson9_pic3()
        {
            InitializeComponent();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void Lesson9_pic3_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {

        }

        private void displaypicturebox_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {

        }

        private void CalculateBtn_Click(object sender, EventArgs e)
        {

            double cash_given, change, total_amountPaid;

            double.TryParse(totalbillstxtbox.Text, out total_amountPaid);

            double.TryParse(cash_giventxtbox.Text, out cash_given);
            if (cash_giventxtbox.Text.Length == 0 || cash_given < total_amountPaid)
            {
                MessageBox.Show("Please verify amount provided.");
                cash_giventxtbox.Focus();
            }
            else
            {
                change = cash_given - total_amountPaid;
                changetxtbox.Text = change.ToString("");
                displaylistbox.Items.Add($"Total No. of Items: {totalqtytxtbox.Text}");
                displaylistbox.Items.Add($"Total Bills: {totalbillstxtbox.Text}");
                displaylistbox.Items.Add($"Cash Given: {cash_giventxtbox.Text}");
                displaylistbox.Items.Add($"Change: {changetxtbox.Text}");
                displaylistbox.Items.Add("");
            }
        }

        private void NewBtn_Click(object sender, EventArgs e)
        {
            pricetxtbox.Clear();
            qtytxtbox.Clear();

            foreach (CheckBox cb in this.Controls.OfType<CheckBox>())
            {
                if (cb is CheckBox)
                    cb.Checked = false;
            }

            displaylistbox.Items.Clear();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PrintBtn_Click(object sender, EventArgs e)
        {
        }

        private void RemoveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                displaylistbox.Items.RemoveAt(displaylistbox.SelectedIndex);
            }
            catch (Exception)
            {
                MessageBox.Show("Please select an item to remove.");
            }
        }
    }
}
