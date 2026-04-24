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
    public partial class Lesson8_Pic1 : Form
    {
        public Lesson8_Pic1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double price, quantity, amount_paid, cash_given, change;
            double.TryParse(textBox2.Text, out price);
            double.TryParse(textBox3.Text, out quantity);
            double.TryParse(textBox4.Text, out amount_paid);
            double.TryParse(textBox5.Text, out cash_given);
            double.TryParse(textBox6.Text, out change);

            amount_paid = price * quantity;
            change = cash_given - amount_paid;
            textBox4.Text = amount_paid.ToString();
            textBox6.Text = change.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
