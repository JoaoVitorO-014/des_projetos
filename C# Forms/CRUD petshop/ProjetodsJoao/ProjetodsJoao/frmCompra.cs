using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ProjetodsJoao
{
    public partial class frmCompra : Form
    {
        String coditem;
        int cont = 1;
        public frmCompra()
        {
            InitializeComponent();
        }

        private void frmCompra_Load(object sender, EventArgs e)
        {
            mskData.Text = Convert.ToString(DateTime.Now);
            MySqlConnection conn = new MySqlConnection("server=localhost;database=bdpetshop;uid=root;pwd=''");
            MySqlCommand comando = new MySqlCommand();
            comando.Connection = conn;
            comando.CommandText = "select count(idvenda) + 1 from vendas";
            conn.Open();
            comando.ExecuteNonQuery();
            numVen.Text = Convert.ToString(comando.ExecuteScalar());
        }
        private void SomarTotalGrid()
        {
            double soma = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[4].Value != null)
                {
                    double valor;
                    if (double.TryParse(row.Cells[4].Value.ToString(), out valor))
                    {
                        soma += valor;
                    }
                }
            }

            txtValVenda.Text = soma.ToString();
        }

        private void mskvendas_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            mskData.Text = Convert.ToString(DateTime.Now);
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;database=bdpetshop;uid=root;pwd=''");
            conn.Open();

            MySqlCommand comando = new MySqlCommand();
            comando.Connection = conn;
            comando.CommandText = "INSERT INTO vendas (idvenda, ValorServ, Animal, NomeServ,ValorTotal) " +
                    "VALUES (@idvenda, @ValorServ, @Animal, @NomeServ, @ValorTotal)";

            comando.Parameters.AddWithValue("@idvenda", coditem);
            comando.Parameters.AddWithValue("@ValorServ", txtvalll.Text);
            comando.Parameters.AddWithValue("@Animal", txtValor.Text);
            comando.Parameters.AddWithValue("@NomeServ", txtnome.Text);
            comando.Parameters.AddWithValue("@ValorTotal", txtValVenda.Text);

            comando.ExecuteNonQuery();

            MessageBox.Show("Compra cadastrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);



        }


        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;database=bdpetshop;uid=root;pwd=''");

            MySqlCommand comando = new MySqlCommand();
            comando.Connection = conn;
            string SQL = "SELECT * FROM tiposerv where upper(descricaoserv) like '" + (txtnome.Text) + "%'";
            MySqlDataAdapter da = new MySqlDataAdapter(SQL, conn);
                     
            DataSet ds = new DataSet();
            da.Fill(ds);

            DataTable dt = new DataTable();
            dt = ds.Tables[0];
            dataGridView2.DataSource = dt;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Venda.SelectedTab = tabPage1;
            coditem = numVen.Text + "." + cont;
            string[] Produto = { coditem, txtvalll.Text, txtValor.Text, txtnome.Text, txttotal.Text };
            dataGridView1.Rows.Add(Produto);
            cont = cont + 1;
            SomarTotalGrid();
        }

        private void totalVen_TextChanged(object sender, EventArgs e)
        {

        }

        private void CodClien_TextChanged(object sender, EventArgs e)
        {

        }

        private void numVen_TextChanged(object sender, EventArgs e)
        {

        }

        private void mskData_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            txtID.Text = dataGridView2.CurrentRow.Cells[0].Value.ToString();
            txtnome.Text = dataGridView2.CurrentRow.Cells[1].Value.ToString();
            txtvalll.Text = dataGridView2.CurrentRow.Cells[2].Value.ToString();
            txtValor.Text = dataGridView2.CurrentRow.Cells[3].Value.ToString();

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            double total;

            total = Convert.ToDouble(txtvalll.Text) * Convert.ToDouble(txtquantAnimais.Text);
            txttotal.Text = Convert.ToString(total);
        }

        private void txtValor_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtQuanti_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNome_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_2(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();

        }
    }
}
