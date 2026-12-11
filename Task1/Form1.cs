using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task1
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

        

        

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Пж выберите категорию отзыва!");
            }
            else if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Пж введите ФИО / никнейм!");
            }
            else
            {
                Form2 form2 = new Form2();
                form2.Show();
            }

            DataStore.Current.FullName = textBox1.Text.Trim();
            DataStore.Current.Date = dateTimePicker1.Value;
            DataStore.Current.Category = comboBox1.SelectedItem?.ToString() ?? "";
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }
    }
}
