using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista2
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            {
                double horas = Convert.ToDouble(txtHoras.Text);
                double valorHora = 15.50;
                double total = 0;

                if (horas <= 2)
                {
                    total = horas * valorHora;
                }
                else
                {
                    double horasExtras = horas - 2;
                    total = (2 * valorHora) + (horasExtras * (valorHora * 0.5));
                }

                MessageBox.Show("Total a pagar: R$ " + total.ToString("F2"));
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtHoras.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Menu Form1 = new Menu();
            Form1.Show();
            this.Hide();
        }
    }
}
