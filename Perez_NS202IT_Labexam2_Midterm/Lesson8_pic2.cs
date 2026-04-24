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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private (int, double) quantity_Price_Convert()
        {
            int qty;
            double price;
            int.TryParse(textBox2.Text, out qty);
            double.TryParse(textBox3.Text, out price);
            return (qty, price);

        }

        private void computation_Formula_and_DisplayData(double discount)
        {
            double discount_amt, discounted_amt;
            var (qty, price) = quantity_Price_Convert();
            discount_amt = (qty * price) * discount;

            discounted_amt = (qty * price) - discount_amt;
            textBox4.Text = discount_amt.ToString("f2");
            textBox5.Text = discounted_amt.ToString("f2");
        }

        private void quantityTxtbox()
        {
            textBox2.Clear();
            textBox2.Focus();
        }

        public void price_item_TextValue(string itemname, string price)
        {
            textBox1.Text = itemname;
            textBox3.Text = price;
        }

        private void Title_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                computation_Formula_and_DisplayData(0.30);

                radioButton2.Checked = false;
                radioButton3.Checked = false;
                radioButton4.Checked = false;
            }


            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
                quantityTxtbox();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                computation_Formula_and_DisplayData(0.15);

                radioButton1.Checked = false;
                radioButton2.Checked = false;
                radioButton4.Checked = false;
            }


            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
                quantityTxtbox();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                computation_Formula_and_DisplayData(0.30);

                radioButton1.Checked = false;
                radioButton3.Checked = false;
                radioButton4.Checked = false;
            }


            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
                quantityTxtbox();
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

                computation_Formula_and_DisplayData(0);
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                radioButton3.Checked = false;
            }


            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
                quantityTxtbox();
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Meal A", "67Php");
            quantityTxtbox();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Meal F", "73Php");
            quantityTxtbox();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Meal B", "68Php");
            quantityTxtbox();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Meal C", "69Php");
            quantityTxtbox();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Meal D", "70Php");
            quantityTxtbox();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Meal G", "74Php");
            quantityTxtbox();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Meal H", "70Php");
            quantityTxtbox();
        }
    }
}
