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
    public partial class frmExerc2 : Form
    {
        public frmExerc2()
        {
            InitializeComponent();
        }

        private void frmExerc2_Load(object sender, EventArgs e)
        {
            int idade;
            double total;
            idade = Convert.ToInt32(txtIdade.text);
            if (idade<10)
            {
                total = 180;
            }
            else if ((idade >=10) && (idade<=30))
            {

                total = 150;
            }
            else if ((idade >=31) && (idade <=60))
            {
                total = 195;
            }
            {
                total = 230;
            }
            txtTotal.Text =Convert.ToString(total);
        
        }
    }
}
