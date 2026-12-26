
namespace Lista2
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkRefeicao = new System.Windows.Forms.CheckBox();
            this.chkPetiscos = new System.Windows.Forms.CheckBox();
            this.chkChoop = new System.Windows.Forms.CheckBox();
            this.btnVerificar = new System.Windows.Forms.Button();
            this.txtmesa = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.txtParcial = new System.Windows.Forms.TextBox();
            this.txtServico = new System.Windows.Forms.TextBox();
            this.txtPetisco = new System.Windows.Forms.TextBox();
            this.txtChopp = new System.Windows.Forms.TextBox();
            this.txtRefericao = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(233, 115);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Quantidade";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(108, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "N de mesa";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(427, 112);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Total parcial";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(427, 158);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Taxa de serviço";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(427, 215);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Total a pagar";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkRefeicao);
            this.groupBox1.Controls.Add(this.chkPetiscos);
            this.groupBox1.Controls.Add(this.chkChoop);
            this.groupBox1.Location = new System.Drawing.Point(55, 128);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(137, 138);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Pedidos";
            // 
            // chkRefeicao
            // 
            this.chkRefeicao.AutoSize = true;
            this.chkRefeicao.Location = new System.Drawing.Point(6, 103);
            this.chkRefeicao.Name = "chkRefeicao";
            this.chkRefeicao.Size = new System.Drawing.Size(119, 17);
            this.chkRefeicao.TabIndex = 2;
            this.chkRefeicao.Text = "Refeiçao  R$ 15,90";
            this.chkRefeicao.UseVisualStyleBackColor = true;
            // 
            // chkPetiscos
            // 
            this.chkPetiscos.AutoSize = true;
            this.chkPetiscos.Location = new System.Drawing.Point(6, 63);
            this.chkPetiscos.Name = "chkPetiscos";
            this.chkPetiscos.Size = new System.Drawing.Size(110, 17);
            this.chkPetiscos.TabIndex = 1;
            this.chkPetiscos.Text = "Petiscos  R$ 7,90";
            this.chkPetiscos.UseVisualStyleBackColor = true;
            // 
            // chkChoop
            // 
            this.chkChoop.AutoSize = true;
            this.chkChoop.Location = new System.Drawing.Point(6, 30);
            this.chkChoop.Name = "chkChoop";
            this.chkChoop.Size = new System.Drawing.Size(98, 17);
            this.chkChoop.TabIndex = 0;
            this.chkChoop.Text = "Choop R$ 4,50";
            this.chkChoop.UseVisualStyleBackColor = true;
            // 
            // btnVerificar
            // 
            this.btnVerificar.Location = new System.Drawing.Point(111, 289);
            this.btnVerificar.Name = "btnVerificar";
            this.btnVerificar.Size = new System.Drawing.Size(111, 54);
            this.btnVerificar.TabIndex = 6;
            this.btnVerificar.Text = "Verificar";
            this.btnVerificar.UseVisualStyleBackColor = true;
            this.btnVerificar.Click += new System.EventHandler(this.btnVerificar_Click);
            // 
            // txtmesa
            // 
            this.txtmesa.Location = new System.Drawing.Point(192, 68);
            this.txtmesa.Name = "txtmesa";
            this.txtmesa.Size = new System.Drawing.Size(100, 20);
            this.txtmesa.TabIndex = 7;
            // 
            // txtTotal
            // 
            this.txtTotal.BackColor = System.Drawing.SystemColors.Info;
            this.txtTotal.Enabled = false;
            this.txtTotal.Location = new System.Drawing.Point(414, 231);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(100, 20);
            this.txtTotal.TabIndex = 8;
            // 
            // txtParcial
            // 
            this.txtParcial.BackColor = System.Drawing.SystemColors.Info;
            this.txtParcial.Enabled = false;
            this.txtParcial.Location = new System.Drawing.Point(414, 128);
            this.txtParcial.Name = "txtParcial";
            this.txtParcial.Size = new System.Drawing.Size(100, 20);
            this.txtParcial.TabIndex = 9;
            // 
            // txtServico
            // 
            this.txtServico.BackColor = System.Drawing.SystemColors.Info;
            this.txtServico.Enabled = false;
            this.txtServico.Location = new System.Drawing.Point(414, 177);
            this.txtServico.Name = "txtServico";
            this.txtServico.Size = new System.Drawing.Size(100, 20);
            this.txtServico.TabIndex = 10;
            // 
            // txtPetisco
            // 
            this.txtPetisco.Location = new System.Drawing.Point(212, 191);
            this.txtPetisco.Name = "txtPetisco";
            this.txtPetisco.Size = new System.Drawing.Size(100, 20);
            this.txtPetisco.TabIndex = 11;
            this.txtPetisco.Text = "0";
            // 
            // txtChopp
            // 
            this.txtChopp.Location = new System.Drawing.Point(212, 151);
            this.txtChopp.Name = "txtChopp";
            this.txtChopp.Size = new System.Drawing.Size(100, 20);
            this.txtChopp.TabIndex = 12;
            this.txtChopp.Text = "0";
            // 
            // txtRefericao
            // 
            this.txtRefericao.Location = new System.Drawing.Point(212, 231);
            this.txtRefericao.Name = "txtRefericao";
            this.txtRefericao.Size = new System.Drawing.Size(100, 20);
            this.txtRefericao.TabIndex = 13;
            this.txtRefericao.Text = "0";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(262, 289);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(109, 54);
            this.button1.TabIndex = 14;
            this.button1.Text = "Limpar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(414, 289);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(100, 54);
            this.button3.TabIndex = 15;
            this.button3.Text = "Voltar";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtRefericao);
            this.Controls.Add(this.txtChopp);
            this.Controls.Add(this.txtPetisco);
            this.Controls.Add(this.txtServico);
            this.Controls.Add(this.txtParcial);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.txtmesa);
            this.Controls.Add(this.btnVerificar);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkRefeicao;
        private System.Windows.Forms.CheckBox chkPetiscos;
        private System.Windows.Forms.CheckBox chkChoop;
        private System.Windows.Forms.Button btnVerificar;
        private System.Windows.Forms.TextBox txtmesa;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.TextBox txtParcial;
        private System.Windows.Forms.TextBox txtServico;
        private System.Windows.Forms.TextBox txtPetisco;
        private System.Windows.Forms.TextBox txtChopp;
        private System.Windows.Forms.TextBox txtRefericao;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
    }
}