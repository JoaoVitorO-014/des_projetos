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
    public partial class frmexerc2 : Form
    {
        public frmexerc2()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string produto = txt1.Text;
            double valorProduto = Convert.ToDouble(txt2.Text);
            decimal tipoPagamento = Convert.ToInt32(txt3.Text); 

            double totalAPagar = 0;

            if (tipoPagamento == 1)
            {
                totalAPagar = valorProduto - (valorProduto * 0.05);
            }
            else if (tipoPagamento == 2) 
            {
                totalAPagar = valorProduto + (valorProduto * 0.08);
            }
            else if (tipoPagamento == 3)
            {
                totalAPagar = valorProduto + (valorProduto * 0.10);
            }
            else
            {
                MessageBox.Show("Opção de pagamento inválida!", "Erro");
                return;
            }

            MessageBox.Show($"Produto: {produto}\nTotal a Pagar: R${totalAPagar:F2}", "Resultado");

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txt2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txt1.Text = String.Empty;
            txt2.Text = String.Empty;
            txt3.Text = String.Empty;
        }
    }
}
