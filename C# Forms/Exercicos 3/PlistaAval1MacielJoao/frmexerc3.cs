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
    public partial class frmexerc3 : Form
    {
        public frmexerc3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            int saldoMedio;
            if (int.TryParse(textBox1.Text, out saldoMedio))
            {
                decimal credito = 0;

                
                if (saldoMedio >= 0 && saldoMedio <= 200)
                {
                    credito = 0;
                }
                else if (saldoMedio >= 201 && saldoMedio <= 400)
                {
                    credito = saldoMedio * 0.20m;
                }
                else if (saldoMedio >= 401)
                {
                    credito = saldoMedio * 0.30m; 
                }

             
                MessageBox.Show($"Saldo Médio: R${saldoMedio:F2}\nValor do Crédito: R${credito:F2}", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                
                MessageBox.Show("Por favor, insira um valor válido para o saldo médio.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            textBox1.Text = String.Empty;
            
        }
    }
}
