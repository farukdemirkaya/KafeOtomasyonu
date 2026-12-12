using KafeOtomasyonu.Core;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace KafeOtomasyonu
{
    public partial class FrmGecmisKasaRaporlari : Form
    {
        public FrmGecmisKasaRaporlari()
        {
            InitializeComponent();
        }

        private readonly VeriTabani _vt = new VeriTabani();
        private DataRow _seciliRaporSatiri;

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void FrmGecmisKasaRaporlari_Load(object sender, EventArgs e)
        {
            AyarlariHazirla();
            Son30GunuYukle();
        }

        private void AyarlariHazirla()
        {
            dgvKapanislar.ReadOnly = true;
            dgvKapanislar.AllowUserToAddRows = false;
            dgvKapanislar.AllowUserToDeleteRows = false;
            dgvKapanislar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKapanislar.MultiSelect = false;
            dgvKapanislar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKapanislar.ScrollBars = ScrollBars.Vertical;
            dgvKapanislar.RowHeadersVisible = false;
            dgvKapanislar.BackgroundColor = Color.White;
        }

        private void Son30GunuYukle()
        {
            dtpBitis.Value = DateTime.Today;
            dtpBaslangic.Value = DateTime.Today.AddDays(-30);
            KapanislariListele(dtpBaslangic.Value.Date, dtpBitis.Value.Date);
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            DateTime baslangic = dtpBaslangic.Value.Date;
            DateTime bitis = dtpBitis.Value.Date;

            if (baslangic > bitis)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden büyük olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            KapanislariListele(baslangic, bitis);
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void KapanislariListele(DateTime baslangic, DateTime bitis)
        {
            try
            {
                string sql = @"SELECT
                                    k.KapanisID,
                                    CAST(k.KapanisGunu AS DATE) AS KapanisGunu,
                                    ISNULL(k.BankaYatirilacakTutar, 0) AS BankaYatirilacakTutar,
                                    ISNULL(k.NakitFark, 0) AS NakitFark,
                                    ISNULL(k.KrediKartiFark, 0) AS KrediKartiFark,
                                    ISNULL(p.AdSoyad, N'Bilinmiyor') AS PersonelAdi,
                                    k.DevirFloat,
                                    k.GunlukGiderler,
                                    k.FizikiNakitSayimi,
                                    k.PosZRaporuToplami,
                                    k.SistemNakitCirosu,
                                    k.SistemKrediCirosu,
                                    k.Aciklama,
                                    k.KayitZamani
                               FROM [dbo].[KasaKapanislari] k
                               LEFT JOIN [dbo].[Personel] p ON k.PersonelID = p.PersonelID
                               WHERE CAST(k.KapanisGunu AS DATE) BETWEEN @Baslangic AND @Bitis
                               ORDER BY CAST(k.KapanisGunu AS DATE) DESC, k.KapanisID DESC";

                SqlParameter[] parametreler =
                {
                    new SqlParameter("@Baslangic", SqlDbType.Date) { Value = baslangic },
                    new SqlParameter("@Bitis", SqlDbType.Date) { Value = bitis }
                };

                DataTable dt = _vt.VeriGetir(sql, parametreler);
                dgvKapanislar.DataSource = dt;

                KolonBasliklariniDuzenle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Geçmiş kasa kapanışları yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RaporSayfasiniCiz(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            if (_seciliRaporSatiri == null) return;

            Graphics g = e.Graphics;

            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            g.PageUnit = GraphicsUnit.Point;

            using (Font baslikFont = new Font("Segoe UI", 16, FontStyle.Bold))
            using (Font altBaslikFont = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (Font etiketFont = new Font("Segoe UI", 10, FontStyle.Regular))
            using (Font degerFont = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Pen ayiriciKalem = new Pen(Color.FromArgb(60, 60, 60), 1f))
            {
                float solX = 45f;
                float degerX = 240f;
                float y = 40f;
                float satirAraligi = 21f;

                DateTime kapanisGunu = Convert.ToDateTime(_seciliRaporSatiri["KapanisGunu"]);
                string personelAdi = _seciliRaporSatiri["PersonelAdi"] != DBNull.Value && !string.IsNullOrWhiteSpace(_seciliRaporSatiri["PersonelAdi"].ToString())
                    ? _seciliRaporSatiri["PersonelAdi"].ToString()
                    : "-";
                decimal devirFloat = _seciliRaporSatiri["DevirFloat"] != DBNull.Value ? Convert.ToDecimal(_seciliRaporSatiri["DevirFloat"]) : 0m;
                decimal giderler = _seciliRaporSatiri["GunlukGiderler"] != DBNull.Value ? Convert.ToDecimal(_seciliRaporSatiri["GunlukGiderler"]) : 0m;
                decimal kasaSayimi = _seciliRaporSatiri["FizikiNakitSayimi"] != DBNull.Value ? Convert.ToDecimal(_seciliRaporSatiri["FizikiNakitSayimi"]) : 0m;
                decimal posRaporu = _seciliRaporSatiri["PosZRaporuToplami"] != DBNull.Value ? Convert.ToDecimal(_seciliRaporSatiri["PosZRaporuToplami"]) : 0m;
                decimal bankaYatan = _seciliRaporSatiri["BankaYatirilacakTutar"] != DBNull.Value ? Convert.ToDecimal(_seciliRaporSatiri["BankaYatirilacakTutar"]) : 0m;
                decimal sistemNakit = _seciliRaporSatiri["SistemNakitCirosu"] != DBNull.Value ? Convert.ToDecimal(_seciliRaporSatiri["SistemNakitCirosu"]) : 0m;
                decimal sistemKredi = _seciliRaporSatiri["SistemKrediCirosu"] != DBNull.Value ? Convert.ToDecimal(_seciliRaporSatiri["SistemKrediCirosu"]) : 0m;
                decimal nakitFark = _seciliRaporSatiri["NakitFark"] != DBNull.Value ? Convert.ToDecimal(_seciliRaporSatiri["NakitFark"]) : 0m;
                decimal krediFark = _seciliRaporSatiri["KrediKartiFark"] != DBNull.Value ? Convert.ToDecimal(_seciliRaporSatiri["KrediKartiFark"]) : 0m;
                string aciklama = _seciliRaporSatiri["Aciklama"] != DBNull.Value && !string.IsNullOrWhiteSpace(_seciliRaporSatiri["Aciklama"].ToString())
                    ? _seciliRaporSatiri["Aciklama"].ToString()
                    : "-";
                string kayitZamani = _seciliRaporSatiri["KayitZamani"] != DBNull.Value
                    ? Convert.ToDateTime(_seciliRaporSatiri["KayitZamani"]).ToString("dd.MM.yyyy HH:mm")
                    : "-";

                void SatirCiz(string etiket, string deger, Brush degerRenk = null, bool degerKalin = true)
                {
                    g.DrawString(etiket, etiketFont, Brushes.Black, solX, y);
                    g.DrawString(deger, degerKalin ? degerFont : etiketFont, degerRenk ?? Brushes.Black, degerX, y);
                    y += satirAraligi;
                }

                g.DrawString("GÜNLÜK KASA KAPANIŞI (Z-RAPORU)", baslikFont, Brushes.Black, solX, y);
                y += 28f;

                SatirCiz("Kapanış Günü", $"{kapanisGunu:dd.MM.yyyy}");
                SatirCiz("Kapanışı Yapan", personelAdi);
                SatirCiz("Kayıt Zamanı", kayitZamani, Brushes.DimGray, degerKalin: false);

                y += 4f;
                g.DrawLine(ayiriciKalem, solX, y, solX + 490f, y);
                y += 12f;

                g.DrawString("KASA & SAYIM BİLGİLERİ", altBaslikFont, Brushes.Black, solX, y);
                y += 23f;

                SatirCiz("Devir Float", $"{devirFloat:C2}");
                SatirCiz("Fiziki Kasa Sayımı", $"{kasaSayimi:C2}");
                SatirCiz("Günlük Nakit Giderler", $"{giderler:C2}");
                SatirCiz("Bankaya Yatırılan", $"{bankaYatan:C2}");
                SatirCiz("POS Z-Raporu Toplamı", $"{posRaporu:C2}");

                y += 6f;
                g.DrawLine(ayiriciKalem, solX, y, solX + 490f, y);
                y += 12f;

                g.DrawString("SİSTEM CİRO VE MUTABAKAT FARKLARI", altBaslikFont, Brushes.Black, solX, y);
                y += 23f;

                SatirCiz("Sistem Nakit Cirosu", $"{sistemNakit:C2}");
                SatirCiz("Sistem Kredi Cirosu", $"{sistemKredi:C2}");
                SatirCiz("Nakit Farkı", $"{nakitFark:C2}", nakitFark < 0m ? Brushes.Firebrick : (nakitFark > 0m ? Brushes.DarkGoldenrod : Brushes.ForestGreen));
                SatirCiz("Kredi Kartı Farkı", $"{krediFark:C2}", krediFark < 0m ? Brushes.Firebrick : (krediFark > 0m ? Brushes.DarkGoldenrod : Brushes.ForestGreen));

                y += 6f;
                g.DrawLine(ayiriciKalem, solX, y, solX + 490f, y);
                y += 12f;

                g.DrawString("Açıklama / Fark Notu", altBaslikFont, Brushes.Black, solX, y);
                y += 21f;

                RectangleF aciklamaKutusu = new RectangleF(solX, y, 490f, 80f);
                g.DrawString(aciklama, etiketFont, Brushes.Black, aciklamaKutusu);
            }
        }

        private void KolonBasliklariniDuzenle()
        {
            if (dgvKapanislar.Columns.Count == 0) return;

            string[] gizlenecekKolonlar =
            {
                "KapanisID",
                "DevirFloat",
                "GunlukGiderler",
                "FizikiNakitSayimi",
                "PosZRaporuToplami",
                "SistemNakitCirosu",
                "SistemKrediCirosu",
                "Aciklama",
                "KayitZamani"
            };

            foreach (string kolon in gizlenecekKolonlar)
            {
                if (dgvKapanislar.Columns[kolon] != null)
                    dgvKapanislar.Columns[kolon].Visible = false;
            }

            if (dgvKapanislar.Columns["KapanisGunu"] != null)
            {
                dgvKapanislar.Columns["KapanisGunu"].HeaderText = "Kapanış Günü";
                dgvKapanislar.Columns["KapanisGunu"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvKapanislar.Columns["KapanisGunu"].FillWeight = 18;
            }

            if (dgvKapanislar.Columns["BankaYatirilacakTutar"] != null)
            {
                dgvKapanislar.Columns["BankaYatirilacakTutar"].HeaderText = "Bankaya Yatan Tutar";
                dgvKapanislar.Columns["BankaYatirilacakTutar"].DefaultCellStyle.Format = "C2";
                dgvKapanislar.Columns["BankaYatirilacakTutar"].FillWeight = 22;
            }

            if (dgvKapanislar.Columns["NakitFark"] != null)
            {
                dgvKapanislar.Columns["NakitFark"].HeaderText = "Nakit Açık";
                dgvKapanislar.Columns["NakitFark"].DefaultCellStyle.Format = "C2";
                dgvKapanislar.Columns["NakitFark"].FillWeight = 18;
            }

            if (dgvKapanislar.Columns["KrediKartiFark"] != null)
            {
                dgvKapanislar.Columns["KrediKartiFark"].HeaderText = "Kart Açık";
                dgvKapanislar.Columns["KrediKartiFark"].DefaultCellStyle.Format = "C2";
                dgvKapanislar.Columns["KrediKartiFark"].FillWeight = 18;
            }

            if (dgvKapanislar.Columns["PersonelAdi"] != null)
            {
                dgvKapanislar.Columns["PersonelAdi"].HeaderText = "Personel";
                dgvKapanislar.Columns["PersonelAdi"].FillWeight = 24;
            }
        }

        private void btnPdfGoster_Click(object sender, EventArgs e)
        {
            if (dgvKapanislar.CurrentRow == null || dgvKapanislar.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Lütfen raporunu görüntülemek için listeden bir kapanış satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView drv = dgvKapanislar.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;

            _seciliRaporSatiri = drv.Row;

            System.Drawing.Printing.PrintDocument pd = new System.Drawing.Printing.PrintDocument();
            pd.DocumentName = $"Z_Raporu_{Convert.ToDateTime(_seciliRaporSatiri["KapanisGunu"]):dd.MM.yyyy}";
            pd.PrintPage += RaporSayfasiniCiz;

            PrintPreviewDialog onizleme = new PrintPreviewDialog
            {
                Document = pd,
                Width = 820,
                Height = 900,
                Text = "Z-Raporu Önizleme ve Yazdır / PDF Kaydet"
            };
            onizleme.PrintPreviewControl.Zoom = 1.0;
            pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            onizleme.ShowDialog();
        }
    }
}