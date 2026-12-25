namespace projeUygulamsi
{
    partial class FrmAnaMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuIstatistik = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCikis = new System.Windows.Forms.ToolStripMenuItem();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.btnSeviye1 = new System.Windows.Forms.Button();
            this.btnSeviye2 = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();

            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(45, 52, 54);
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuIstatistik, this.menuCikis });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(464, 27);

            this.menuIstatistik.ForeColor = System.Drawing.Color.White;
            this.menuIstatistik.Name = "menuIstatistik";
            this.menuIstatistik.Size = new System.Drawing.Size(158, 23);
            this.menuIstatistik.Text = "İstatistikler & Grafik";
            this.menuIstatistik.Click += new System.EventHandler(this.menuIstatistik_Click);

            this.menuCikis.ForeColor = System.Drawing.Color.White;
            this.menuCikis.Name = "menuCikis";
            this.menuCikis.Size = new System.Drawing.Size(51, 23);
            this.menuCikis.Text = "Çıkış";
            this.menuCikis.Click += new System.EventHandler(this.menuCikis_Click);

            this.lblHosgeldin.AutoSize = true;
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.ForeColor = System.Drawing.Color.FromArgb(0, 210, 211);
            this.lblHosgeldin.Location = new System.Drawing.Point(40, 55);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(170, 25);
            this.lblHosgeldin.Text = "Hoş geldin, Oyuncu";

            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAciklama.ForeColor = System.Drawing.Color.LightGray;
            this.lblAciklama.Location = new System.Drawing.Point(40, 95);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(268, 19);
            this.lblAciklama.Text = "Oynamak istediğiniz zorluk seviyesini seçin:";

            this.btnSeviye1.BackColor = System.Drawing.Color.FromArgb(16, 172, 132);
            this.btnSeviye1.FlatAppearance.BorderSize = 0;
            this.btnSeviye1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeviye1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSeviye1.ForeColor = System.Drawing.Color.White;
            this.btnSeviye1.Location = new System.Drawing.Point(40, 140);
            this.btnSeviye1.Name = "btnSeviye1";
            this.btnSeviye1.Size = new System.Drawing.Size(380, 55);
            this.btnSeviye1.Text = "SEVİYE 1 (KOLAY - Toplama)";
            this.btnSeviye1.UseVisualStyleBackColor = false;
            this.btnSeviye1.Click += new System.EventHandler(this.btnSeviye1_Click);

            this.btnSeviye2.BackColor = System.Drawing.Color.FromArgb(238, 82, 83);
            this.btnSeviye2.FlatAppearance.BorderSize = 0;
            this.btnSeviye2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeviye2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSeviye2.ForeColor = System.Drawing.Color.White;
            this.btnSeviye2.Location = new System.Drawing.Point(40, 215);
            this.btnSeviye2.Name = "btnSeviye2";
            this.btnSeviye2.Size = new System.Drawing.Size(380, 55);
            this.btnSeviye2.Text = "SEVİYE 2 (ZOR - Çarpma)";
            this.btnSeviye2.UseVisualStyleBackColor = false;
            this.btnSeviye2.Click += new System.EventHandler(this.btnSeviye2_Click);

            this.BackColor = System.Drawing.Color.FromArgb(30, 39, 46);
            this.ClientSize = new System.Drawing.Size(464, 321);
            this.Controls.Add(this.btnSeviye2);
            this.Controls.Add(this.btnSeviye1);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.lblHosgeldin);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "FrmAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana Menü - Zihin Egzersizi";
            this.Load += new System.EventHandler(this.FrmAnaMenu_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmAnaMenu_FormClosed);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuIstatistik;
        private System.Windows.Forms.ToolStripMenuItem menuCikis;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Button btnSeviye1;
        private System.Windows.Forms.Button btnSeviye2;
    }
}
