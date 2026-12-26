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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            String login;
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

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmUsuario user = new frmUsuario();
            user.Show();
            this.Hide();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 AlterS = new Form1();
            AlterS.Show();
            this.Hide();
        }
    }
}

