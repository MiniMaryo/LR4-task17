using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LR4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Отобразить выбранный метод в textBox2
            if (listBox1.SelectedIndex != -1)
            {
                textBox2.Text = listBox1.SelectedItem.ToString();
            }

            Calculate();
        }

        private void Calculate()
        {
            double x;

            // Проверка правильности ввода числа
            bool rez = double.TryParse(textBox1.Text, out x);

            if (rez == false)
            {
                textBox3.Text = "";
                return;
            }

            // Проверка выбран ли метод
            if (listBox1.SelectedIndex == -1)
            {
                return;
            }

            double result = 0;
            string operation = listBox1.SelectedItem.ToString();

            if (operation == "sin")
            {
                result = Math.Sin(x);
            }
            else if (operation == "cos")
            {
                result = Math.Cos(x);
            }
            else if (operation == "tg")
            {
                result = Math.Tan(x);
            }

            textBox3.Text = result.ToString();
        }
    }
}
