using System;
using System.Data.SQLite;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace projeUygulamsi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) => DbHelper.VeritabaniHazirla();

        private void btnKayit_Click(object sender, EventArgs e)
        {
            string kadi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrWhiteSpace(kadi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // En az 3 karakter, en az 1 harf içermeli ve boşluk/özel karakter olmamalı
            if (kadi.Length < 3 || !Regex.IsMatch(kadi, @"^(?=.*[a-zA-ZğüşıöçĞÜŞİÖÇ])[a-zA-Z0-9ğüşıöçĞÜŞİÖÇ_]+$"))
            {
                MessageBox.Show("Kullanıcı adı en az 3 karakter olmalı, en az bir harf içermeli ve boşluk/özel karakter barındırmamalıdır!", "Geçersiz Kullanıcı Adı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKullaniciAdi.Focus();
                return;
            }

            // Şifre en az 6 karakter olmalı
            if (sifre.Length < 6)
            {
                MessageBox.Show("Şifre en az 6 karakter uzunluğunda olmalıdır!", "Geçersiz Şifre", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifre.Focus();
                return;
            }

            try
            {
                using (var conn = DbHelper.BaglantiGetir())
                {
                    conn.Open();
                    using (var cmd = new SQLiteCommand("INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES (@kadi, @sifre)", conn))
                    {
                        cmd.Parameters.AddWithValue("@kadi", kadi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch { MessageBox.Show("Bu kullanıcı adı zaten alınmış.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            using (var conn = DbHelper.BaglantiGetir())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT Id, KullaniciAdi FROM Kullanicilar WHERE KullaniciAdi=@kadi AND Sifre=@sifre", conn))
                {
                    cmd.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim());
                    cmd.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            DbHelper.AktifKullaniciId = Convert.ToInt32(dr["Id"]);
                            DbHelper.AktifKullaniciAdi = dr["KullaniciAdi"].ToString();
                            new FrmAnaMenu().Show();
                            this.Hide();
                        }
                        else MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
