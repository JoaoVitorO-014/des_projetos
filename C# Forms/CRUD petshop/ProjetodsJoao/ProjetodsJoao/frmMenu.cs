using System.Windows.Forms;

namespace ProjetodsJoao
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void cadastroToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            frmUsuario user = new frmUsuario();
            user.Show();
            this.Hide();
        }

        private void telasToolStripMenuItem_Click(object sender, System.EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, System.EventArgs e)
        {

        }

        private void button1_Click(object sender, System.EventArgs e)
        {
            frmUsuario user = new frmUsuario();
            user.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, System.EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }

		private void button1_Click_2(object sender, System.EventArgs e)
		{
            Frmcadastro2 cadastro = new Frmcadastro2();
            cadastro.Show();
            this.Hide();
        }

        private void button2_Click(object sender, System.EventArgs e)
        {
            Consulta consultar = new Consulta();
            consultar.Show();
            this.Hide();
        }

        private void button3_Click(object sender, System.EventArgs e)
        {
            frmCompra compra = new frmCompra();
            compra.Show();
            this.Hide();
        }
    }
}
