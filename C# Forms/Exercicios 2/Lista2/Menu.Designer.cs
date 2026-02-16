
namespace Lista2
{
    partial class Menu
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exec1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exec2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exec3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exec4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 24);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(800, 24);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exec1ToolStripMenuItem,
            this.exec2ToolStripMenuItem,
            this.exec3ToolStripMenuItem,
            this.exec4ToolStripMenuItem});
            this.menuToolStripMenuItem.ForeColor = System.Drawing.Color.Blue;
            this.menuToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.White;
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(50, 20);
            this.menuToolStripMenuItem.Text = "Menu";
            this.menuToolStripMenuItem.Click += new System.EventHandler(this.menuToolStripMenuItem_Click);
            // 
            // exec1ToolStripMenuItem
            // 
            this.exec1ToolStripMenuItem.Name = "exec1ToolStripMenuItem";
            this.exec1ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exec1ToolStripMenuItem.Text = "Exec 1";
            this.exec1ToolStripMenuItem.Click += new System.EventHandler(this.exec1ToolStripMenuItem_Click_1);
            // 
            // exec2ToolStripMenuItem
            // 
            this.exec2ToolStripMenuItem.Name = "exec2ToolStripMenuItem";
            this.exec2ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exec2ToolStripMenuItem.Text = "Exec 2";
            this.exec2ToolStripMenuItem.Click += new System.EventHandler(this.exec2ToolStripMenuItem_Click_1);
            // 
            // exec3ToolStripMenuItem
            // 
            this.exec3ToolStripMenuItem.Name = "exec3ToolStripMenuItem";
            this.exec3ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exec3ToolStripMenuItem.Text = "Exec 3";
            this.exec3ToolStripMenuItem.Click += new System.EventHandler(this.exec3ToolStripMenuItem_Click);
            // 
            // exec4ToolStripMenuItem
            // 
            this.exec4ToolStripMenuItem.Name = "exec4ToolStripMenuItem";
            this.exec4ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exec4ToolStripMenuItem.Text = "Exec 4";
            this.exec4ToolStripMenuItem.Click += new System.EventHandler(this.exec4ToolStripMenuItem_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Menu";
            this.Text = "Menu";
            this.Load += new System.EventHandler(this.Menu_Load);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exec1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exec2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exec3ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exec4ToolStripMenuItem;
    }
}