using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MakarovLB3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Создаем переменные для чисел x, y и результата
            double x, y, result;

            // 2. Считываем данные из текстовых полей с проверкой на правильность ввода
            if (double.TryParse(textBox1.Text, out x) && double.TryParse(textBox2.Text, out y))
            {
                // 3. Считаем само уравнение
                // В C# функции Sin и Cos находятся в классе Math
                // Углы должны быть в радианах
                result = (3 * Math.Sin(x) + 6 * Math.Cos(y)) / 2;

                // 4. Выводим результат в Label4, округлив до 2 знаков для красоты
                label4.Text = result.ToString("F2");
            }
            else
            {
                // Если пользователь ввел буквы вместо чисел
                MessageBox.Show("Пожалуйста, введите корректные числа в поля X и Y");
            }
        }
    }
}
