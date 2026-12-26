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
    public partial class frmExerc3 : Form
    {
        public frmExerc3()
        {
            InitializeComponent();
        }

        private void frmExerc3_Load(object sender, EventArgs e)
        {

        }

        private void btnValor_Click(object sender, EventArgs e)
        {
            int tempo;
            double total;
            tempo =Convert.ToInt32 (txttempo.Text);
            if (tempo <= 5)
            {
                total = 20000;
            }
            else if ((tempo>=6) && (tempo<=10))
            {
                total = 23000;
            }
            else
            {
                total = 25000;
            }
            MessageBox.Show("valor do seguro:" + total);
        }
    }
}
