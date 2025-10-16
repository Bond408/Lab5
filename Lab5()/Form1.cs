using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5__
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

          private void button1_Click(object sender, EventArgs e)
        {
            string word = textBox1.Text.Trim();

            if (word.Length == 0)
            {
                label3.Text = "Введите слово.";
                return;
            }

            if (word.Length % 2 != 0)
            {
                int mid = word.Length / 2;
                char middleChar = word[mid];
                word = word.Insert(mid, middleChar.ToString());
            }

            label3.Text = "Результат (задание 1): " + word;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string input = textBox2.Text.Trim();

            if (input.Length == 0)
            {
                label6.Text = "Введите текст.";
                return;
            }

            if (input.EndsWith("."))
                input = input.Substring(0, input.Length - 1);

            string[] words = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string last = words.Last();
            int minLen = words.Min(w => w.Length);

            var result = words.Where(w => w.Length == minLen && w != last).ToArray();

            label6.Text = result.Length > 0
                ? "Результат (задание 2): " + string.Join(" ", result)
                : "Нет слов, удовлетворяющих условию.";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string s = textBox3.Text.ToLower().Trim();

            if (s.Length != 2)
            {
                label7.Text = "Введите позицию, например: e4";
                return;
            }

            char letter = s[0];
            char digit = s[1];
            string result = "";

            if (letter > 'a' && digit < '8')
                result += (char)(letter - 1) + "" + (char)(digit + 1) + " ";

            if (letter < 'h' && digit < '8')
                result += (char)(letter + 1) + "" + (char)(digit + 1);

            if (result == "")
                result = "Нет клеток под ударом.";

            label8.Text = "Результат (задание 3): " + result;
        }
    }
}
