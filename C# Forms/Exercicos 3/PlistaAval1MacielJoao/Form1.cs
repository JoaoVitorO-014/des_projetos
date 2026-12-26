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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Exercicio_Opening(object sender, CancelEventArgs e)
        {

        }

        private void exerc1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmexerc1 exerc1 = new frmexerc1();
            exerc1.Show();
            this.Hide();
        }

        private void exerc2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmexerc2 exerc2 = new frmexerc2();
            exerc2.Show();
            this.Hide();
        }

        private void exerc3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmexerc3 exerc3 = new frmexerc3();
            exerc3.Show();
            this.Hide();
        }

        private void exerc4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmexerc4 exerc4 = new frmexerc4();
            exerc4.Show();
            this.Hide();
        }

        private void exercíciosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
