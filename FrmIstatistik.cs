using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace projeUygulamsi
{
    public partial class FrmIstatistik : Form
    {
        public FrmIstatistik()
        {
            InitializeComponent();
        }

        private void FrmIstatistik_Load(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            chart1.Series["Oyun Puanları"].Points.Clear();

            using (var conn = DbHelper.BaglantiGetir())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT Seviye, Puan, Tarih FROM Skorlar WHERE KullaniciId=@kid ORDER BY Id ASC", conn))
                {
                    cmd.Parameters.AddWithValue("@kid", DbHelper.AktifKullaniciId);
                    using (var dr = cmd.ExecuteReader())
                    {
                        int oyunNo = 1;
                        while (dr.Read())
                        {
                            string seviye = dr["Seviye"].ToString();
                            int puan = Convert.ToInt32(dr["Puan"]);
                            string tarih = dr["Tarih"].ToString();

                            ListViewItem item = new ListViewItem(seviye);
                            item.SubItems.Add(puan.ToString());
                            item.SubItems.Add(tarih);
                            listView1.Items.Add(item);

                            chart1.Series["Oyun Puanları"].Points.AddXY("Oyun " + oyunNo, puan);
                            oyunNo++;
                        }
                    }
                }
            }
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "Metin Dosyası (*.txt)|*.txt", FileName = DbHelper.AktifKullaniciAdi + "_Skorlar.txt" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    sw.WriteLine($"Oyuncu: {DbHelper.AktifKullaniciAdi} - Skor Raporu");
                    sw.WriteLine("------------------------------------------");
                    foreach (ListViewItem item in listView1.Items)
                        sw.WriteLine($"{item.Text} | Puan: {item.SubItems[1].Text} | Tarih: {item.SubItems[2].Text}");
                }
                MessageBox.Show("Skorlar başarıyla dosyaya kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
