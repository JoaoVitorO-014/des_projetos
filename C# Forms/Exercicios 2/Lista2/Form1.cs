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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            
            {
                string nome = txtnomeHospede.Text;
                int dias = Convert.ToInt32(txtnumDiarias.Text);
                double diaria = 0;
                double taxa = 0;
                double total = 0;

                if (rdbA.Checked)
                {
                    diaria = 350;
                }
                else if (rdbB.Checked)
                {
                    diaria = 280;
                }
                else if (rdbC.Checked)
                {
                    diaria = 200;
                }
                else if (rdbD.Checked)
                {
                    diaria = 170;
                }
                else
                {
                    MessageBox.Show("Selecione um tipo de quarto.");
                    
                }

                if (dias < 10)
                {
                    taxa = 15;
                }
                else
                {
                    taxa = 8;
                }

                total = (diaria * dias) + taxa;

                txtTotal.Text = "Hóspede: " + nome + "\nTotal a pagar: R$ " + total.ToString ("F2");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtnomeHospede.Text = "";
            txtnumDiarias.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Menu Form1 = new Menu();
            Form1.Show();
            this.Hide();
        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
