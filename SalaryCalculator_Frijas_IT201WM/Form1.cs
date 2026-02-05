using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalaryCalculator_Frijas_IT201WM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        { 
           double value1 = Convert.ToDouble(maskedTextBox1.Text);
            double value2 = Convert.ToDouble(maskedTextBox2.Text);
            double grossSalary = value1 * value2;
            double tax = grossSalary * 0.20; 
            double netSalary = grossSalary - tax;
            label1.Text = "Gross Salary: " + grossSalary.ToString("C") + "\n" +

                          "Tax (20%): " + tax.ToString("C") + "\n" +

                          "Net Salary: " + netSalary.ToString("C");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            maskedTextBox1.Clear();
            maskedTextBox2.Clear();
            maskedTextBox3.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

