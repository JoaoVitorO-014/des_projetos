using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ProjetodsJoao
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, System.EventArgs e)
        {

        }

        private void btnvoltar_Click(object sender, System.EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }

        private void btnSenha_Click(object sender, System.EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;database=bdpetshop;uid=root;pwd=''");
            MySqlCommand comando = new MySqlCommand();
            comando.Connection = conn;
            comando.CommandText = ("update usuario set senha=@senha where login=@login");
            comando.Parameters.AddWithValue("@login", txtLogin.Text);
            comando.Parameters.AddWithValue("@senha", txtSenha.Text);
            conn.Open();
            comando.ExecuteNonQuery();
            MessageBox.Show("Senha alterada com sucesso");
        }

        private void chSenha_CheckedChanged(object sender, System.EventArgs e)
        {
            if (checkBox1.Checked==true)
            {
                txtSenha.UseSystemPasswordChar = false;         
            }
            if(checkBox1.Checked == false)
            {
                txtSenha.UseSystemPasswordChar = true;
            }
        }

        private void btnLogar_Click(object sender, System.EventArgs e)
        {

            string login;
            MySqlDataReader reg = null;


            MySqlConnection conn = new MySqlConnection("server=localhost; database=bdpetshop;uid=root;pwd=;");


            MySqlCommand comando = new MySqlCommand();
            comando.Connection = conn;
            comando.CommandText = "SELECT * FROM usuario WHERE login = @login AND Senha = @senha";
            comando.Parameters.AddWithValue("@login", txtLogin.Text);
            comando.Parameters.AddWithValue("@senha", txtSenha.Text);

            conn.Open();
            reg = comando.ExecuteReader();

            if (reg.Read())
            {
                login = reg["login"].ToString();
                MessageBox.Show("Acesso permitido! Usuário logado");
                frmMenu menu = new frmMenu();
                this.Hide();
                menu.ShowDialog();
            }
            else
            {
                MessageBox.Show("Login/Usuário não conferem");
            }

            conn.Close();
        }

        private void txtLogin_Leave(object sender, System.EventArgs e)
        {
            string senha;
            MySqlDataReader reg = null;
            MySqlConnection conn = new MySqlConnection("server=localhost; database=bdpetshop; uid=root; pwd=''");
            MySqlCommand comando = new MySqlCommand();
            comando.Connection = conn;
            comando.CommandText = "SELECT * FROM usuario WHERE login=@login";
            comando.Parameters.AddWithValue("@login", txtLogin.Text);

            conn.Open();
            reg = comando.ExecuteReader();

            if (reg.Read())
            {
                senha = reg["senha"].ToString();
                txtSenha.Text = senha;
                txtSenha.UseSystemPasswordChar = true;
            }
            else
            {
                MessageBox.Show("Usuário não encontrado");
            }

    
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.F2)
            {
                txtLogin.Enabled = true;
                txtSenha.Enabled = true;
                txtSenha.Focus();

            }
        }

        private void txtLogin_BorderStyleChanged(object sender, System.EventArgs e)
        {

        }

        private void btnVoltar_Click_1(object sender, System.EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }
    }
}
