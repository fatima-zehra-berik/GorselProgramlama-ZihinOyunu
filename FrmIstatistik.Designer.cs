namespace projeUygulamsi
{
    partial class FrmIstatistik
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.listView1 = new System.Windows.Forms.ListView();
            this.colSeviye = new System.Windows.Forms.ColumnHeader();
            this.colPuan = new System.Windows.Forms.ColumnHeader();
            this.colTarih = new System.Windows.Forms.ColumnHeader();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnDisaAktar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();

            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colSeviye, this.colPuan, this.colTarih });
            this.listView1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.Location = new System.Drawing.Point(20, 20);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(360, 330);
            this.listView1.View = System.Windows.Forms.View.Details;

            this.colSeviye.Text = "Seviye";
            this.colSeviye.Width = 130;
            this.colPuan.Text = "Puan";
            this.colPuan.Width = 70;
            this.colTarih.Text = "Tarih";
            this.colTarih.Width = 145;

            chartArea1.Name = "MainArea";
            this.chart1.ChartAreas.Add(chartArea1);
            this.chart1.Location = new System.Drawing.Point(400, 20);
            this.chart1.Name = "chart1";
            series1.ChartArea = "MainArea";
            series1.Color = System.Drawing.Color.FromArgb(16, 172, 132);
            series1.IsValueShownAsLabel = true;
            series1.Name = "Oyun Puanları";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(385, 330);

            this.btnDisaAktar.BackColor = System.Drawing.Color.FromArgb(46, 134, 222);
            this.btnDisaAktar.FlatAppearance.BorderSize = 0;
            this.btnDisaAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisaAktar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDisaAktar.ForeColor = System.Drawing.Color.White;
            this.btnDisaAktar.Location = new System.Drawing.Point(20, 365);
            this.btnDisaAktar.Name = "btnDisaAktar";
            this.btnDisaAktar.Size = new System.Drawing.Size(360, 40);
            this.btnDisaAktar.Text = "Skorları Metin Dosyasına (.txt) Aktar";
            this.btnDisaAktar.UseVisualStyleBackColor = false;
            this.btnDisaAktar.Click += new System.EventHandler(this.btnDisaAktar_Click);

            this.BackColor = System.Drawing.Color.FromArgb(30, 39, 46);
            this.ClientSize = new System.Drawing.Size(804, 421);
            this.Controls.Add(this.btnDisaAktar);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.listView1);
            this.Name = "FrmIstatistik";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İstatistikler ve Puan Grafiği";
            this.Load += new System.EventHandler(this.FrmIstatistik_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader colSeviye;
        private System.Windows.Forms.ColumnHeader colPuan;
        private System.Windows.Forms.ColumnHeader colTarih;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button btnDisaAktar;
    }
}
