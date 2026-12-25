using System;
using System.Windows.Forms;

namespace projeUygulamsi
{
    public partial class FrmAnaMenu : Form
    {
        public FrmAnaMenu()
        {
            InitializeComponent();
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e) => lblHosgeldin.Text = "Hoş geldin, " + DbHelper.AktifKullaniciAdi;
        private void btnSeviye1_Click(object sender, EventArgs e) => new FrmOyun("Seviye 1 (Kolay)").Show();
        private void btnSeviye2_Click(object sender, EventArgs e) => new FrmOyun("Seviye 2 (Zor)").Show();
        private void menuIstatistik_Click(object sender, EventArgs e) => new FrmIstatistik().Show();
        private void menuCikis_Click(object sender, EventArgs e) => Application.Exit();
        private void FrmAnaMenu_FormClosed(object sender, FormClosedEventArgs e) => Application.Exit();
    }
}
