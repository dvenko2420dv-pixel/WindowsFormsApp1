using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitiaLizeComponet();

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double x, y, result;

            // пытаемся преобразовать строку из textBox1.Text в число с плавающей точкой
            bool rez1 = double.TryParse(textBox1.Text, out x);
            if (rez1 == false) // если возникла ошибка преобразования
            {
                // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа " + textBox1.Text + "!");
                return; // заканчиваем работу метода
            }

            // пытаемся преобразовать строку из textBox2.Text в число с плавающей точкой
            bool rez2 = double.TryParse(textBox2.Text, out y);
            if (rez2 == false) // если возникла ошибка преобразования
            {
                // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа " + textBox2.Text + "!");
                return; // заканчиваем работу метода
            }
            // вычисляем выражение (6 * x + 13 * y) * 2
            result = (6 * (x) + 13 * (y)) * 2;
            // преобразуем результат в строку
            string resultStr = result.ToString();

            // выводим результат в label2
            textBox3.Text = resultStr;

            return; // заканчиваем работу метода
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}



