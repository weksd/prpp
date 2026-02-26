using System;
using System.Windows.Forms;
namespace ArraySumApp
{
    public partial class Form1 : Form
    {
        public int[] numbers = new int[10];

        public Form1()
        {
            InitializeComponent();
        }
        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                numbers[0] = int.Parse(textBox1.Text);
                numbers[1] = int.Parse(textBox2.Text);
                numbers[2] = int.Parse(textBox3.Text);
                numbers[3] = int.Parse(textBox4.Text);
                numbers[4] = int.Parse(textBox5.Text);
                numbers[5] = int.Parse(textBox6.Text);
                numbers[6] = int.Parse(textBox7.Text);
                numbers[7] = int.Parse(textBox8.Text);
                numbers[8] = int.Parse(textBox9.Text);
                numbers[9] = int.Parse(textBox10.Text);
                int sum = 0;
                foreach (int num in numbers)
                {
                    sum += num;
                }
                labelResult.Text = $"Сумма элементов массива: {sum}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите только целые числа во все поля!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
