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
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void exec1ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void excToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exec2ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exec1ToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form1 exerc1 = new Form1();
            exerc1.Show();
            this.Hide();
        }

        private void exec2ToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form3 exerc1 = new Form3();
            exerc1.Show();
            this.Hide();
        }

        private void exec3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 exerc1 = new Form2();
            exerc1.Show();
            this.Hide();
        }

        private void exec4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 exerc1 = new Form4();
            exerc1.Show();
            this.Hide();
        }
    }
}
