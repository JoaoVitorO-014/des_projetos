using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PListaVisual1
{
    public partial class frmExerc1 : Form
    {
        public frmExerc1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int plano;
            double salario, salReajustado, salAnual;
            plano = Convert.ToInt32(txtPlano.Text);
            salario = Convert.ToDouble(txtSalario.Text);
            if (plano == 1)
            {
                salReajustado = salario + (salario * 0.10);
            }
            else if (plano == 2)
            {
                salReajustado = salario + (salario * 0.15);
            }
            else
            {
                salReajustado = salario + (salario * 0.2);
            }

            txtSalReajustado.Text = Convert.ToString(salReajustado);
            salAnual = salReajustado * 12;
            txtSalAnual.Text = Convert.ToString(salAnual);
        }
    }
}
