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
    public partial class Frmcadastro2 : Form
    {
        private TextBox txtNome;
        private TextBox txtGenero;
        private TextBox txtIdade;
        private TextBox txtAnimal;
        private TextBox txtEmail;
        private Button btnSalvar;
        private Button btnNovo;
        private MaskedTextBox txtCep;
        private MaskedTextBox txtCPF;
        private MaskedTextBox txtTell;
        private Button btnvoltar;
        private PictureBox pictureBox1;

        public Frmcadastro2()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frmcadastro2));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtGenero = new System.Windows.Forms.TextBox();
            this.txtIdade = new System.Windows.Forms.TextBox();
            this.txtAnimal = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            this.txtCep = new System.Windows.Forms.MaskedTextBox();
            this.txtCPF = new System.Windows.Forms.MaskedTextBox();
            this.txtTell = new System.Windows.Forms.MaskedTextBox();
            this.btnvoltar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-2, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1373, 845);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(186, 191);
            this.txtNome.Multiline = true;
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(278, 22);
            this.txtNome.TabIndex = 1;
            this.txtNome.TextChanged += new System.EventHandler(this.txtNome_TextChanged);
            // 
            // txtGenero
            // 
            this.txtGenero.Location = new System.Drawing.Point(186, 279);
            this.txtGenero.Multiline = true;
            this.txtGenero.Name = "txtGenero";
            this.txtGenero.Size = new System.Drawing.Size(278, 22);
            this.txtGenero.TabIndex = 10;
            this.txtGenero.TextChanged += new System.EventHandler(this.txtGenero_TextChanged);
            // 
            // txtIdade
            // 
            this.txtIdade.Location = new System.Drawing.Point(186, 365);
            this.txtIdade.Multiline = true;
            this.txtIdade.Name = "txtIdade";
            this.txtIdade.Size = new System.Drawing.Size(278, 22);
            this.txtIdade.TabIndex = 12;
            this.txtIdade.TextChanged += new System.EventHandler(this.txtIdade_TextChanged);
            // 
            // txtAnimal
            // 
            this.txtAnimal.Location = new System.Drawing.Point(826, 460);
            this.txtAnimal.Multiline = true;
            this.txtAnimal.Name = "txtAnimal";
            this.txtAnimal.Size = new System.Drawing.Size(278, 22);
            this.txtAnimal.TabIndex = 16;
            this.txtAnimal.TextChanged += new System.EventHandler(this.txtAnimal_TextChanged);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(826, 191);
            this.txtEmail.Multiline = true;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(278, 22);
            this.txtEmail.TabIndex = 17;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(888, 507);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(151, 56);
            this.btnSalvar.TabIndex = 19;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // btnNovo
            // 
            this.btnNovo.Location = new System.Drawing.Point(888, 586);
            this.btnNovo.Margin = new System.Windows.Forms.Padding(4);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(147, 47);
            this.btnNovo.TabIndex = 20;
            this.btnNovo.Text = "Novo";
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            // 
            // txtCep
            // 
            this.txtCep.Location = new System.Drawing.Point(826, 367);
            this.txtCep.Mask = "00000-999";
            this.txtCep.Name = "txtCep";
            this.txtCep.Size = new System.Drawing.Size(278, 20);
            this.txtCep.TabIndex = 21;
            this.txtCep.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.txtCep_MaskInputRejected);
            // 
            // txtCPF
            // 
            this.txtCPF.Location = new System.Drawing.Point(826, 281);
            this.txtCPF.Mask = "000.000.000/00";
            this.txtCPF.Name = "txtCPF";
            this.txtCPF.Size = new System.Drawing.Size(278, 20);
            this.txtCPF.TabIndex = 22;
            this.txtCPF.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.txtCPF_MaskInputRejected);
            // 
            // txtTell
            // 
            this.txtTell.Location = new System.Drawing.Point(186, 448);
            this.txtTell.Mask = "(99) 00000-0000";
            this.txtTell.Name = "txtTell";
            this.txtTell.Size = new System.Drawing.Size(278, 20);
            this.txtTell.TabIndex = 23;
            this.txtTell.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.txtTell_MaskInputRejected);
            // 
            // btnvoltar
            // 
            this.btnvoltar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnvoltar.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnvoltar.Location = new System.Drawing.Point(101, 591);
            this.btnvoltar.Margin = new System.Windows.Forms.Padding(4);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(111, 36);
            this.btnvoltar.TabIndex = 26;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = false;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // Frmcadastro2
            // 
            this.ClientSize = new System.Drawing.Size(1244, 781);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.txtTell);
            this.Controls.Add(this.txtCPF);
            this.Controls.Add(this.txtCep);
            this.Controls.Add(this.btnNovo);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtAnimal);
            this.Controls.Add(this.txtIdade);
            this.Controls.Add(this.txtGenero);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Frmcadastro2";
            this.Load += new System.EventHandler(this.Frmcadastro2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Frmcadastro2_Load(object sender, EventArgs e)
        {
            txtNome.Enabled = false;
            txtGenero.Enabled = false;
            txtIdade.Enabled = false;
            txtTell.Enabled= false;
            txtEmail.Enabled= false;
            txtCPF.Enabled = false;
            txtCep.Enabled = false;
            txtAnimal.Enabled = false;


        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            {
                MySqlConnection conn = new MySqlConnection("server=localhost;database=bdpetshop;uid=root;pwd=''");
                MySqlCommand comando = new MySqlCommand();
                comando.Connection = conn;
                comando.CommandText = ("insert into cliente(nome,genero,idade,telefone,email,cpf,cep,nome_do_animal) values(@nome,@genero,@idade,@telefone,@email,@cpf,@cep,@nome_do_animal)");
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
                MessageBox.Show("Conta cadastrada com sucesso!");
            }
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

        private void btnExcluir_Click(object sender, EventArgs e)
        {

        }

        private void txtCep_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

       

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGenero_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtIdade_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAnimal_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCPF_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtTell_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
