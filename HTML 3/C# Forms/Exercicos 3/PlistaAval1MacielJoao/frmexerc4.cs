using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PlistaAval1MacielJoao
{
    public partial class frmexerc4 : Form
    {
        public frmexerc4()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            int numDiarias;
            double total;

          
            if (int.TryParse(txtDiaria.Text, out numDiarias) && numDiarias >= 0)
            {
              
                double precoDiaria = 60.00;

                
                double taxaServico;
                if (numDiarias > 15)
                {
                    taxaServico = 5.50;
                }
                else if (numDiarias == 15)
                {
                    taxaServico = 6.00;
                }
                else
                {
                    taxaServico = 8.00; 
                }

               
                total = (numDiarias * precoDiaria) + (numDiarias * taxaServico);


                txtTotal.Text = "R$ " + total.ToString("F2");
            }
            else
            {
                
                MessageBox.Show("Por favor, insira um número válido de diárias.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtDiaria.Text = String.Empty;
            txtNome.Text = String.Empty;
            txtTotal.Text = String.Empty;
        }
    }
}
