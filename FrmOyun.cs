using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace projeUygulamsi
{
    public partial class FrmOyun : Form
    {
        private string secilenSeviye;
        private int kalanSure = 30;
        private int puan = 0;
        private int dogruCevap = 0;
        private Random rnd = new Random();

        public FrmOyun(string seviye)
        {
            InitializeComponent();
            secilenSeviye = seviye;
        }

        private void FrmOyun_Load(object sender, EventArgs e)
        {
            this.Text = "Oyun Ekranı - " + secilenSeviye;
            lblSeviye.Text = secilenSeviye;
            YeniSoruUret();
            timer1.Start();
        }

        private void YeniSoruUret()
        {
            int s1, s2;
            if (secilenSeviye.Contains("Seviye 1"))
            {
                s1 = rnd.Next(1, 25); s2 = rnd.Next(1, 25);
                dogruCevap = s1 + s2;
                lblSoru.Text = $"{s1} + {s2} = ?";
            }
            else
            {
                s1 = rnd.Next(6, 20); s2 = rnd.Next(3, 12);
                dogruCevap = s1 * s2;
                lblSoru.Text = $"{s1} x {s2} = ?";
            }
            txtCevap.Clear();
            txtCevap.Focus();
        }

        private void btnCevapla_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtCevap.Text, out int girilen))
            {
                if (girilen == dogruCevap)
                {
                    puan += secilenSeviye.Contains("Seviye 1") ? 10 : 20;
                    lblPuan.Text = "Puan: " + puan;
                }
                YeniSoruUret();
            }
        }

        private void txtCevap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnCevapla.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            kalanSure--;
            lblSure.Text = "Süre: " + kalanSure;
            if (kalanSure <= 0)
            {
                timer1.Stop();
                SkoruKaydet();
                MessageBox.Show($"Süre doldu! Toplam Puanınız: {puan}", "Oyun Bitti", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void FrmOyun_FormClosing(object sender, FormClosingEventArgs e) => timer1.Stop();

        private void SkoruKaydet()
        {
            using (var conn = DbHelper.BaglantiGetir())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("INSERT INTO Skorlar (KullaniciId, Seviye, Puan, Tarih) VALUES (@kid, @seviye, @puan, @tarih)", conn))
                {
                    cmd.Parameters.AddWithValue("@kid", DbHelper.AktifKullaniciId);
                    cmd.Parameters.AddWithValue("@seviye", secilenSeviye);
                    cmd.Parameters.AddWithValue("@puan", puan);
                    cmd.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
