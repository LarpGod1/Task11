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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Пж оцените сервис от 1 до 5!");
            }
            else
            {
                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }

            DataStore.Current.Rating = Convert.ToInt32(comboBox1.SelectedItem);
            DataStore.AllFeedbacks.Add(DataStore.Current);
            DataStore.Current = new Feedback();
        }
    }
}
