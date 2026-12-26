using System;
using System.Windows.Forms;

namespace PlistaAval1MacielJoao
{
    public partial class frmexerc1 : Form
    {
        public frmexerc1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            
            {
                int num1 = Convert.ToInt32(txtNum1.Text);
                int num2 = Convert.ToInt32(txtNum2.Text);
                int num3 = Convert.ToInt32(txtNum3.Text);

                int maior1, maior2;

                if (num1 >= num2 && num1 >= num3)
                {
                    maior1 = num1;
                    maior2 = num2 >= num3 ? num2 : num3;
                }
                else if (num2 >= num1 && num2 >= num3)
                {
                    maior1 = num2;
                    maior2 = num1 >= num3 ? num1 : num3;
                }
                else
                {
                    maior1 = num3;
                    maior2 = num1 >= num2 ? num1 : num2;
                }

                int resultado = maior1 * maior2;

                MessageBox.Show("A multiplicação dos dois maiores números é: " + resultado, "Resultado");
            }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNum1.Text = String.Empty;
            txtNum2.Text = String.Empty;
            txtNum3.Text = String.Empty;
        }
    }
}
