
namespace PlistaAval1MacielJoao
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.exercíciosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exerc1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exerc2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exerc3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exerc4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exercíciosToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // exercíciosToolStripMenuItem
            // 
            this.exercíciosToolStripMenuItem.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.exercíciosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exerc1ToolStripMenuItem,
            this.exerc2ToolStripMenuItem,
            this.exerc3ToolStripMenuItem,
            this.exerc4ToolStripMenuItem,
            this.toolStripMenuItem1,
            this.sairToolStripMenuItem});
            this.exercíciosToolStripMenuItem.Name = "exercíciosToolStripMenuItem";
            this.exercíciosToolStripMenuItem.Size = new System.Drawing.Size(88, 24);
            this.exercíciosToolStripMenuItem.Text = "Exercícios";
            this.exercíciosToolStripMenuItem.Click += new System.EventHandler(this.exercíciosToolStripMenuItem_Click);
            // 
            // exerc1ToolStripMenuItem
            // 
            this.exerc1ToolStripMenuItem.Name = "exerc1ToolStripMenuItem";
            this.exerc1ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.exerc1ToolStripMenuItem.Text = "Exerc1";
            this.exerc1ToolStripMenuItem.Click += new System.EventHandler(this.exerc1ToolStripMenuItem_Click);
            // 
            // exerc2ToolStripMenuItem
            // 
            this.exerc2ToolStripMenuItem.Name = "exerc2ToolStripMenuItem";
            this.exerc2ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.exerc2ToolStripMenuItem.Text = "Exerc2";
            this.exerc2ToolStripMenuItem.Click += new System.EventHandler(this.exerc2ToolStripMenuItem_Click);
            // 
            // exerc3ToolStripMenuItem
            // 
            this.exerc3ToolStripMenuItem.Name = "exerc3ToolStripMenuItem";
            this.exerc3ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.exerc3ToolStripMenuItem.Text = "Exerc3";
            this.exerc3ToolStripMenuItem.Click += new System.EventHandler(this.exerc3ToolStripMenuItem_Click);
            // 
            // exerc4ToolStripMenuItem
            // 
            this.exerc4ToolStripMenuItem.Name = "exerc4ToolStripMenuItem";
            this.exerc4ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.exerc4ToolStripMenuItem.Text = "Exerc4";
            this.exerc4ToolStripMenuItem.Click += new System.EventHandler(this.exerc4ToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(221, 6);
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.sairToolStripMenuItem.Text = "Sair";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.ForeColor = System.Drawing.Color.Black;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Lista 1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem exercíciosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exerc1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exerc2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exerc3ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exerc4ToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
    }
}

