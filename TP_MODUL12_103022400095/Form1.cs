using System;
using System.Windows.Forms;

namespace TP_MODUL12_103022400095
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public string CariTandaBilangan(int a)
        {
            if (a < 0)
            {
                return "Negatif";
            }
            else if (a > 0)
            {
                return "Positif";
            }
            else
            {
                return "Nol";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int angka = Convert.ToInt32(textBox1.Text);

            label1.Text = CariTandaBilangan(angka);
        }
    }
}