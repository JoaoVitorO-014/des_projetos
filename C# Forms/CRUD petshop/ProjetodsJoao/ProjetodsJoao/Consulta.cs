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
    public partial class Consulta : Form
    {
        public Consulta()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            {
                MySqlConnection conn = new MySqlConnection("server=localhost;database=bdpetshop;uid=root;pwd=''");
                MySqlCommand comando = new MySqlCommand();

                comando.Connection = conn;
                comando.CommandText = "UPDATE cliente SET nome = @nome,telefone = @telefone, cep = @cep, " +
                                      "nome_do_animal = @nome_do_animal,idade = @idade,genero = @genero,email = @email " +
                                      "WHERE cpf = @cpf";

                comando.Parameters.AddWithValue("@nome", txtNome.Text);
                comando.Parameters.AddWithValue("@genero", txtGenero.Text);
                comando.Parameters.AddWithValue("@idade", txtIdade.Text);
                comando.Parameters.AddWithValue("@telefone", txtTell.Text);
                comando.Parameters.AddWithValue("@email", txtEmail.Text);
                comando.Parameters.AddWithValue("@cpf", txtCPF.Text);
                comando.Parameters.AddWithValue("@cep", txtCep.Text);
                comando.Parameters.AddWithValue("@nome_do_animal", txtAnimal.Text);

                conn.Open();
                comando.ExecuteNonQuery();
                MessageBox.Show("Conta atualizada com sucesso!");



                txtNome.Text = "";
                txtGenero.Text = "";
                txtIdade.Text = "";
                txtTell.Text = "";
                txtEmail.Text = "";
                txtCPF.Text = "";
                txtCep.Text = "";
                txtAnimal.Text = "";
            }
        }


        private void txtConsulta_TextChanged(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("server=localhost; database=bdpetshop; uid=root;pwd=''");
            String SQL = ("select * from cliente where nome like '%" + txtConsulta.Text + "%'");
            MySqlDataAdapter da = new MySqlDataAdapter(SQL, conn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            DataTable dt = new DataTable();
            dt = ds.Tables[0];
            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNome.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtGenero.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            txtIdade.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txtTell.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtEmail.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
            txtCPF.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtCep.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString(); 
            txtAnimal.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();

        }

        private void txtTell_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtCPF_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtCep_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            txtNome.Enabled = true;
            txtGenero.Enabled = true;
            txtIdade.Enabled = true;
            txtTell.Enabled = true;
            txtEmail.Enabled = true;
            txtCPF.Enabled = true;
            txtCep.Enabled = true;
            txtAnimal.Enabled = true;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAnimal_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtIdade_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGenero_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }

        private void btnexcluir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja excluir este registro? ", "Exclusão de dados", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                MySqlConnection conn = new MySqlConnection("server=localhost; database=bdpetshop; uid=root;pwd=''");
                MySqlCommand comando = new MySqlCommand();
                comando.Connection = conn;
                comando.CommandText = "delete from cliente where cpf=@cpf";
                comando.Parameters.AddWithValue("@cpf", txtCPF.Text);
                conn.Open();
                comando.ExecuteNonQuery();
                conn.Close();

                txtNome.Text = "";
                txtGenero.Text = "";
                txtIdade.Text = "";
                txtTell.Text = "";
                txtEmail.Text = "";
                txtCPF.Text = "";
                txtCep.Text = "";
                txtAnimal.Text = "";
            }


        }
    }
}
