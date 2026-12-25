namespace projeUygulamsi
{
    partial class FrmOyun
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblSeviye = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.lblPuan = new System.Windows.Forms.Label();
            this.lblSoru = new System.Windows.Forms.Label();
            this.txtCevap = new System.Windows.Forms.TextBox();
            this.btnCevapla = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();

            this.lblSeviye.AutoSize = true;
            this.lblSeviye.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSeviye.ForeColor = System.Drawing.Color.Gold;
            this.lblSeviye.Location = new System.Drawing.Point(25, 20);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(113, 19);
            this.lblSeviye.Text = "Seviye 1 (Kolay)";

            this.lblSure.AutoSize = true;
            this.lblSure.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSure.ForeColor = System.Drawing.Color.FromArgb(255, 107, 107);
            this.lblSure.Location = new System.Drawing.Point(25, 55);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(70, 21);
            this.lblSure.Text = "Süre: 30";

            this.lblPuan.AutoSize = true;
            this.lblPuan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPuan.ForeColor = System.Drawing.Color.FromArgb(29, 209, 161);
            this.lblPuan.Location = new System.Drawing.Point(310, 55);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(66, 21);
            this.lblPuan.Text = "Puan: 0";

            this.lblSoru.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblSoru.ForeColor = System.Drawing.Color.White;
            this.lblSoru.Location = new System.Drawing.Point(25, 105);
            this.lblSoru.Name = "lblSoru";
            this.lblSoru.Size = new System.Drawing.Size(380, 60);
            this.lblSoru.Text = "12 + 8 = ?";
            this.lblSoru.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.txtCevap.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.txtCevap.Location = new System.Drawing.Point(125, 180);
            this.txtCevap.Name = "txtCevap";
            this.txtCevap.Size = new System.Drawing.Size(180, 36);
            this.txtCevap.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCevap.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCevap_KeyDown);

            this.btnCevapla.BackColor = System.Drawing.Color.FromArgb(46, 134, 222);
            this.btnCevapla.FlatAppearance.BorderSize = 0;
            this.btnCevapla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCevapla.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCevapla.ForeColor = System.Drawing.Color.White;
            this.btnCevapla.Location = new System.Drawing.Point(125, 235);
            this.btnCevapla.Name = "btnCevapla";
            this.btnCevapla.Size = new System.Drawing.Size(180, 42);
            this.btnCevapla.Text = "CEVAPLA";
            this.btnCevapla.UseVisualStyleBackColor = false;
            this.btnCevapla.Click += new System.EventHandler(this.btnCevapla_Click);

            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);

            this.BackColor = System.Drawing.Color.FromArgb(30, 39, 46);
            this.ClientSize = new System.Drawing.Size(434, 301);
            this.Controls.Add(this.btnCevapla);
            this.Controls.Add(this.txtCevap);
            this.Controls.Add(this.lblSoru);
            this.Controls.Add(this.lblPuan);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.lblSeviye);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmOyun";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oyun Ekranı";
            this.Load += new System.EventHandler(this.FrmOyun_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmOyun_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblSoru;
        private System.Windows.Forms.TextBox txtCevap;
        private System.Windows.Forms.Button btnCevapla;
        private System.Windows.Forms.Timer timer1;
    }
}
