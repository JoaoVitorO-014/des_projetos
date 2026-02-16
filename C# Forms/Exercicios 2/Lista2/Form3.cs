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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            double chopp, refeicao, petisco, totalChopp, totalPetisco, totalRefeicao, totalParcial, servico, total;

            chopp = Convert.ToDouble(txtChopp.Text);
            petisco = Convert.ToDouble(txtPetisco.Text);
            refeicao = Convert.ToDouble(txtRefericao.Text);

            totalChopp = 0;
            totalParcial = 0;
            totalPetisco = 0;
            totalRefeicao = 0;
            servico = 0;
            total = 0;

            if (chkChoop.Checked)
            {
                totalChopp = chopp * 4.5;
            }

            if (chkPetiscos.Checked)
            {
                totalPetisco = petisco * 7.9;
            }

            if (chkRefeicao.Checked)
            {
                totalRefeicao = refeicao * 15.90;
            }

            totalParcial = totalChopp + totalPetisco + totalRefeicao;
            txtParcial.Text = Convert.ToString(totalParcial);
            servico = totalParcial * 0.08;
            txtServico.Text = Convert.ToString(servico);
            total = totalParcial + servico;
            txtTotal.Text = Convert.ToString(total);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtChopp.Text = "0";
            txtmesa.Text = "";
            txtPetisco.Text = "0";
            txtRefericao.Text = "0";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Menu Form1 = new Menu();
            Form1.Show();
            this.Hide();
        }
    }
}
