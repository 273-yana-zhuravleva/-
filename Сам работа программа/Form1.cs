using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Самостоятельная_работа
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double k = 2.1366;
            listBox1.Items.Add("Сажени | Метры");
            listBox1.Items.Add("______________");

            for (int i = 0; i <= 10; i++)
            {
                double m = i * k;
                listBox1.Items.Add($"{i}      {m:F4}");
            }
        }
    }
}