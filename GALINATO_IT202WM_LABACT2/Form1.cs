using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GALINATO_IT202WM_LABACT2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            double n1, n2, n3, n4, n5;

            double.TryParse(textBox1.Text, out n1);
            double.TryParse(textBox2.Text, out n2);
            double.TryParse(textBox3.Text, out n3);
            double.TryParse(textBox4.Text, out n4);
            double.TryParse(textBox5.Text, out n5);


            double absoluteValue1 = Math.Abs(n1);
            double absoluteValue2 = Math.Abs(n2);
            double absoluteValue3 = Math.Abs(n3);
            double absoluteValue4 = Math.Abs(n4);
            double absoluteValue5 = Math.Abs(n5);

            double squareRoot1 = Math.Sqrt(n1);
            double squareRoot2 = Math.Sqrt(n2);
            double squareRoot3 = Math.Sqrt(n3);
            double squareRoot4 = Math.Sqrt(n4);
            double squareRoot5 = Math.Sqrt(n5);

            double floorValue1 = Math.Floor(n1);
            double floorValue2 = Math.Floor(n2);
            double floorValue3 = Math.Floor(n3);
            double floorValue4 = Math.Floor(n4);
            double floorValue5 = Math.Floor(n5);


            double max = Math.Max(Math.Max(Math.Max(Math.Max(n1, n2), n3), n4), n5);
            double min = Math.Min(Math.Min(Math.Min(Math.Min(n1, n2), n3), n4), n5);


            MessageBox.Show(
    $"Absolute Values:\n{absoluteValue1}, {absoluteValue2}, {absoluteValue3}, {absoluteValue4}, {absoluteValue5}\n\n" +
    $"Square Roots:\n{squareRoot1}, {squareRoot2}, {squareRoot3}, {squareRoot4}, {squareRoot5}\n\n" +
    $"Floor Values:\n{floorValue1}, {floorValue2}, {floorValue3}, {floorValue4}, {floorValue5}\n\n" +
    $"Maximum Value: {max}\n" +
    $"Minimum Value: {min}"


            );
        }

        private void lblresult_Click(object sender, EventArgs e)
        {

        }
    }
}
