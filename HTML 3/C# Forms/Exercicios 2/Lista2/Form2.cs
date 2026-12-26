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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            {
                double carroNovo = Convert.ToDouble(txtValCarroNovo.Text);
                double carroUsado = Convert.ToDouble(txtValCarroUsado.Text);
                double valPagar = carroNovo - carroUsado;
                double acrescimo = 0;
                double totalFinal = 0;

                txtValPagar.Text = valPagar.ToString("F2");

                if (radioButton1.Checked)
                {
                    acrescimo = valPagar * 0.03;
                }
                else if (radioButton2.Checked)
                {
                    acrescimo = valPagar / 0.12;
                }
                else if (radioButton3.Checked)
                {
                    acrescimo = valPagar / 0.24;
                }

                totalFinal = valPagar + acrescimo;
                txtParcela.Text = totalFinal.ToString("F2");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtValCarroNovo.Text = "";
            txtValCarroUsado.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Menu Form1 = new Menu();
            Form1.Show();
            this.Hide();
        }
    }
}
