using KafeOtomasyonu.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KafeOtomasyonu
{
    public partial class FrmSatisIptal : Form
    {
        private readonly VeriTabani _vt = new VeriTabani();
        private readonly CultureInfo _trCulture = new CultureInfo("tr-TR");

        // Doğrudan stok geri iadesi sorulacak kategoriler:
        // 3: Tatlılar & Unlu ..., 12: Perakende, 14: Kasa Önü
        private readonly int[] _stokIadeSorulacakKategoriler = { 3, 12, 14 };

        private int _seciliSatisId = 0;
        public FrmSatisIptal()
        {
            InitializeComponent();
        }

        private void GridleriAyarla()
        {
            this.Height += 55;

            foreach (var grid in new[] { dgvSatislar, dgvSatisDetay })
            {
                grid.ReadOnly = true;
                grid.AllowUserToAddRows = false;
                grid.AllowUserToDeleteRows = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.MultiSelect = false;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.RowHeadersVisible = false;
                grid.BackgroundColor = Color.White;
            }
        }

        private void SatislariListele(DateTime tarih)
        {
            DateTime baslangic = tarih.Date;
            DateTime bitisSonrasi = tarih.Date.AddDays(1);

            string sql = @"SELECT
                               s.SatisID,
                               s.SatisTarihi,
                               CASE
                                   WHEN s.OdemeTipID = 1 THEN N'Nakit'
                                   WHEN s.OdemeTipID = 2 THEN N'Kredi Kartı'
                                   ELSE N'Diğer'
                               END AS OdemeTipi,
                               s.ToplamTutar,
                               s.SatisDurumu
                           FROM [dbo].[Satislar] s
                           WHERE s.SatisTarihi >= @Baslangic
                             AND s.SatisTarihi < @BitisSonrasi
                             AND s.IptalTarihi IS NULL
                             AND ISNULL(CAST(s.SatisDurumu AS NVARCHAR(30)), N'') NOT IN (N'İptal', N'Iptal', N'0')
                           ORDER BY s.SatisTarihi DESC, s.SatisID DESC";

            SqlParameter[] parametreler =
            {
                new SqlParameter("@Baslangic", SqlDbType.DateTime) { Value = baslangic },
                new SqlParameter("@BitisSonrasi", SqlDbType.DateTime) { Value = bitisSonrasi }
            };

            DataTable dt = _vt.VeriGetir(sql, parametreler);
            dgvSatislar.DataSource = dt;
            SatisGridKolonlariniDuzenle();

            if (dt.Rows.Count > 0)
            {
                _seciliSatisId = Convert.ToInt32(dt.Rows[0]["SatisID"]);
                SatisDetaylariniListele(_seciliSatisId);
            }
            else
            {
                _seciliSatisId = 0;
                dgvSatisDetay.DataSource = null;
            }
        }

        private void SatisGridKolonlariniDuzenle()
        {
            if (dgvSatislar.Columns.Count == 0) return;

            if (dgvSatislar.Columns["SatisID"] != null)
            {
                dgvSatislar.Columns["SatisID"].HeaderText = "Fiş No";
                dgvSatislar.Columns["SatisID"].FillWeight = 15;
            }

            if (dgvSatislar.Columns["SatisTarihi"] != null)
            {
                dgvSatislar.Columns["SatisTarihi"].HeaderText = "Tarih / Saat";
                dgvSatislar.Columns["SatisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                dgvSatislar.Columns["SatisTarihi"].FillWeight = 35;
            }

            if (dgvSatislar.Columns["OdemeTipi"] != null)
            {
                dgvSatislar.Columns["OdemeTipi"].HeaderText = "Ödeme Tipi";
                dgvSatislar.Columns["OdemeTipi"].FillWeight = 25;
            }

            if (dgvSatislar.Columns["ToplamTutar"] != null)
            {
                dgvSatislar.Columns["ToplamTutar"].HeaderText = "Tutar";
                dgvSatislar.Columns["ToplamTutar"].DefaultCellStyle.Format = "C2";
                dgvSatislar.Columns["ToplamTutar"].DefaultCellStyle.FormatProvider = _trCulture;
                dgvSatislar.Columns["ToplamTutar"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvSatislar.Columns["ToplamTutar"].FillWeight = 25;
            }

            if (dgvSatislar.Columns["SatisDurumu"] != null)
            {
                dgvSatislar.Columns["SatisDurumu"].Visible = false;
            }
        }

        private void SatisDetaylariniListele(int satisId)
        {
            string sql = @"SELECT
                               sd.SatisDetayID,
                               sd.UrunID,
                               ISNULL(u.KategoriID, 0) AS KategoriID,
                               ISNULL(u.UrunAdi, N'Bilinmeyen Ürün') AS UrunAdi,
                               sd.Miktar,
                               sd.BirimFiyat,
                               sd.AraToplam,
                               ISNULL(sd.IptalMi, 0) AS IptalMi,
                               ISNULL(sd.IptalNedeni, N'') AS IptalNedeni
                           FROM [dbo].[SatisDetaylari] sd
                           LEFT JOIN [dbo].[Urunler] u ON sd.UrunID = u.UrunID
                           WHERE sd.SatisID = @SatisID
                           ORDER BY sd.SatisDetayID ASC";

            SqlParameter[] parametreler =
            {
                new SqlParameter("@SatisID", SqlDbType.Int) { Value = satisId }
            };

            DataTable dt = _vt.VeriGetir(sql, parametreler);
            dgvSatisDetay.DataSource = dt;
            DetayGridKolonlariniDuzenle();
        }

        private void DetayGridKolonlariniDuzenle()
        {
            if (dgvSatisDetay.Columns.Count == 0) return;

            foreach (string gizliKolon in new[] { "SatisDetayID", "UrunID", "KategoriID" })
            {
                if (dgvSatisDetay.Columns[gizliKolon] != null)
                    dgvSatisDetay.Columns[gizliKolon].Visible = false;
            }

            if (dgvSatisDetay.Columns["UrunAdi"] != null)
            {
                dgvSatisDetay.Columns["UrunAdi"].HeaderText = "Ürün";
                dgvSatisDetay.Columns["UrunAdi"].FillWeight = 35;
            }

            if (dgvSatisDetay.Columns["Miktar"] != null)
            {
                dgvSatisDetay.Columns["Miktar"].HeaderText = "Adet";
                dgvSatisDetay.Columns["Miktar"].FillWeight = 13;
            }

            if (dgvSatisDetay.Columns["BirimFiyat"] != null)
            {
                dgvSatisDetay.Columns["BirimFiyat"].HeaderText = "Birim Fiyat";
                dgvSatisDetay.Columns["BirimFiyat"].DefaultCellStyle.Format = "C2";
                dgvSatisDetay.Columns["BirimFiyat"].DefaultCellStyle.FormatProvider = _trCulture;
                dgvSatisDetay.Columns["BirimFiyat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvSatisDetay.Columns["BirimFiyat"].FillWeight = 17;
            }

            if (dgvSatisDetay.Columns["AraToplam"] != null)
            {
                dgvSatisDetay.Columns["AraToplam"].HeaderText = "Ara Toplam";
                dgvSatisDetay.Columns["AraToplam"].DefaultCellStyle.Format = "C2";
                dgvSatisDetay.Columns["AraToplam"].DefaultCellStyle.FormatProvider = _trCulture;
                dgvSatisDetay.Columns["AraToplam"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvSatisDetay.Columns["AraToplam"].FillWeight = 17;
            }

            if (dgvSatisDetay.Columns["IptalMi"] != null)
            {
                dgvSatisDetay.Columns["IptalMi"].HeaderText = "İptal";
                dgvSatisDetay.Columns["IptalMi"].FillWeight = 10;
            }

            if (dgvSatisDetay.Columns["IptalNedeni"] != null)
            {
                dgvSatisDetay.Columns["IptalNedeni"].HeaderText = "İptal Nedeni";
                dgvSatisDetay.Columns["IptalNedeni"].FillWeight = 28;
            }
        }

        private void FrmSatisIptal_Load(object sender, EventArgs e)
        {
            GridleriAyarla();
            dtpIptalTarih.Value = DateTime.Today;
            SatislariListele(dtpIptalTarih.Value);
        }

        private void btnSatisGetir_Click(object sender, EventArgs e)
        {
            SatislariListele(dtpIptalTarih.Value);
        }

        private void dgvSatislar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSatislar.CurrentRow == null) return;

            object idObj = dgvSatislar.CurrentRow.Cells["SatisID"].Value;
            if (idObj != null && int.TryParse(idObj.ToString(), out int satisId))
            {
                _seciliSatisId = satisId;
                SatisDetaylariniListele(_seciliSatisId);
            }
        }

        private void btnSeciliUrunIptal_Click(object sender, EventArgs e)
        {
            if (dgvSatisDetay.CurrentRow == null || _seciliSatisId <= 0)
            {
                MessageBox.Show("Lütfen önce iptal edilecek ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string iptalNedeni = txtIptalNedeni.Text.Trim();
            if (string.IsNullOrWhiteSpace(iptalNedeni))
            {
                MessageBox.Show("İptal nedeni zorunludur. Lütfen bir açıklama girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIptalNedeni.Focus();
                return;
            }

            DataRowView seciliSatir = dgvSatisDetay.CurrentRow.DataBoundItem as DataRowView;
            if (seciliSatir == null) return;

            bool zatenIptal = seciliSatir["IptalMi"] != DBNull.Value && Convert.ToBoolean(seciliSatir["IptalMi"]);
            if (zatenIptal)
            {
                MessageBox.Show("Bu ürün kalemi zaten iptal edilmiş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int detayId = Convert.ToInt32(seciliSatir["SatisDetayID"]);
            int urunId = Convert.ToInt32(seciliSatir["UrunID"]);
            int kategoriId = Convert.ToInt32(seciliSatir["KategoriID"]);
            string urunAdi = seciliSatir["UrunAdi"].ToString();
            decimal mevcutMiktar = Convert.ToDecimal(seciliSatir["Miktar"]);
            decimal birimFiyat = Convert.ToDecimal(seciliSatir["BirimFiyat"]);

            decimal iptalAdedi = mevcutMiktar;

            // Adet 1'den büyükse kısmi veya tam iptal adedi sor
            if (mevcutMiktar > 1m)
            {
                int maxAdet = Convert.ToInt32(Math.Floor(mevcutMiktar));
                if (!IptalAdediSor(urunAdi, maxAdet, out int secilenAdet))
                {
                    return;
                }
                iptalAdedi = secilenAdet;
            }

            decimal iptalTutar = Math.Round(iptalAdedi * birimFiyat, 2);

            bool stokGeriEklensinMi = false;
            if (_stokIadeSorulacakKategoriler.Contains(kategoriId))
            {
                DialogResult stokKarari = MessageBox.Show(
                    $"'{urunAdi}' için {iptalAdedi:0.##} adet stoğa geri eklensin mi?",
                    "Stok İade Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                stokGeriEklensinMi = (stokKarari == DialogResult.Yes);
            }
            else
            {
                MessageBox.Show(
                    "Bu ürün doğrudan stok kalemi değil, hazırlık/sarf ürünüdür; stok geri eklenmeyecek.",
                    "Stok Bilgilendirme",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            UrunKaleminiIptalEt(
                detayId,
                _seciliSatisId,
                urunId,
                mevcutMiktar,
                iptalAdedi,
                birimFiyat,
                iptalTutar,
                iptalNedeni,
                stokGeriEklensinMi);
        }

        private bool IptalAdediSor(string urunAdi, int maxAdet, out int secilenAdet)
        {
            secilenAdet = 1;

            using (Form dlg = new Form())
            using (Label lbl = new Label())
            using (NumericUpDown num = new NumericUpDown())
            using (Button btnTamam = new Button())
            using (Button btnIptal = new Button())
            {
                dlg.Text = "İptal Adedi Seç";
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ClientSize = new Size(320, 145);
                dlg.MinimizeBox = false;
                dlg.MaximizeBox = false;

                lbl.Text = $"'{urunAdi}' için kaç adet iptal edilecek? (En fazla {maxAdet})";
                lbl.SetBounds(16, 16, 288, 36);

                num.Minimum = 1;
                num.Maximum = Math.Max(1, maxAdet);
                num.Value = 1;
                num.SetBounds(16, 58, 120, 26);

                btnTamam.Text = "Tamam";
                btnTamam.DialogResult = DialogResult.OK;
                btnTamam.SetBounds(132, 100, 82, 30);

                btnIptal.Text = "Vazgeç";
                btnIptal.DialogResult = DialogResult.Cancel;
                btnIptal.SetBounds(222, 100, 82, 30);

                dlg.AcceptButton = btnTamam;
                dlg.CancelButton = btnIptal;
                dlg.Controls.AddRange(new Control[] { lbl, num, btnTamam, btnIptal });

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    secilenAdet = Convert.ToInt32(num.Value);
                    return true;
                }

                return false;
            }
        }

        private void UrunKaleminiIptalEt(
            int detayId,
            int satisId,
            int urunId,
            decimal mevcutMiktar,
            decimal iptalAdedi,
            decimal birimFiyat,
            decimal iptalTutar,
            string iptalNedeni,
            bool stokGeriEklensinMi)
        {
            using (SqlConnection baglanti = _vt.BaglantiOlustur())
            {
                baglanti.Open();
                using (SqlTransaction transaction = baglanti.BeginTransaction())
                {
                    try
                    {
                        bool kismiIptal = iptalAdedi < mevcutMiktar;

                        if (kismiIptal)
                        {
                            decimal kalanMiktar = mevcutMiktar - iptalAdedi;

                            // 1a) Mevcut satırı sadece kalan adet ile güncelle (AraToplam computed column ise otomatik hesaplanır)
                            string kalanGuncelleSql = @"UPDATE [dbo].[SatisDetaylari]
                                      SET Miktar = @KalanMiktar
                                      WHERE SatisDetayID = @DetayID
                                        AND ISNULL(IptalMi, 0) = 0";

                            using (SqlCommand cmdKalan = new SqlCommand(kalanGuncelleSql, baglanti, transaction))
                            {
                                cmdKalan.Parameters.Add("@KalanMiktar", SqlDbType.Decimal).Value = kalanMiktar;
                                cmdKalan.Parameters.Add("@DetayID", SqlDbType.Int).Value = detayId;

                                if (cmdKalan.ExecuteNonQuery() == 0)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Kalem güncellenemedi veya zaten iptal edilmiş.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            // 1b) İptal edilen kısım için ayrı iptal satırı ekle (AraToplam yazmadan)
                            string iptalSatirEkleSql = @"INSERT INTO [dbo].[SatisDetaylari]
                                      (SatisID, UrunID, Miktar, BirimFiyat, IptalMi, IptalNedeni, IptalTarihi)
                                      VALUES
                                      (@SatisID, @UrunID, @IptalMiktar, @BirimFiyat, 1, @IptalNedeni, GETDATE())";

                            using (SqlCommand cmdEkle = new SqlCommand(iptalSatirEkleSql, baglanti, transaction))
                            {
                                cmdEkle.Parameters.Add("@SatisID", SqlDbType.Int).Value = satisId;
                                cmdEkle.Parameters.Add("@UrunID", SqlDbType.Int).Value = urunId;
                                cmdEkle.Parameters.Add("@IptalMiktar", SqlDbType.Decimal).Value = iptalAdedi;
                                cmdEkle.Parameters.Add("@BirimFiyat", SqlDbType.Decimal).Value = birimFiyat;
                                cmdEkle.Parameters.Add("@IptalNedeni", SqlDbType.NVarChar, 250).Value = iptalNedeni;
                                cmdEkle.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Tamamı iptal ediliyorsa mevcut satırı iptal olarak işaretle
                            string detayGuncelleSql = @"UPDATE [dbo].[SatisDetaylari]
                                                      SET IptalMi = 1,
                                                          IptalNedeni = @IptalNedeni,
                                                          IptalTarihi = GETDATE()
                                                      WHERE SatisDetayID = @DetayID
                                                        AND ISNULL(IptalMi, 0) = 0";

                            using (SqlCommand cmdDetay = new SqlCommand(detayGuncelleSql, baglanti, transaction))
                            {
                                cmdDetay.Parameters.Add("@IptalNedeni", SqlDbType.NVarChar, 250).Value = iptalNedeni;
                                cmdDetay.Parameters.Add("@DetayID", SqlDbType.Int).Value = detayId;
                                int etkilenen = cmdDetay.ExecuteNonQuery();

                                if (etkilenen == 0)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Kalem iptal edilemedi veya zaten iptal edilmiş.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }

                        // 2) Stok geri eklenecekse iptal edilen adet kadar artır
                        if (stokGeriEklensinMi)
                        {
                            string stokArtirSql = @"UPDATE [dbo].[Urunler]
                                            SET StokMiktari = ISNULL(StokMiktari, 0) + @Miktar
                                            WHERE UrunID = @UrunID";

                            using (SqlCommand cmdStok = new SqlCommand(stokArtirSql, baglanti, transaction))
                            {
                                cmdStok.Parameters.Add("@Miktar", SqlDbType.Decimal).Value = iptalAdedi;
                                cmdStok.Parameters.Add("@UrunID", SqlDbType.Int).Value = urunId;
                                cmdStok.ExecuteNonQuery();
                            }
                        }

                        // 3) Satış toplamını iptal edilen tutar kadar düşür
                        string satisGuncelleSql = @"UPDATE [dbo].[Satislar]
                                              SET ToplamTutar = CASE
                                                  WHEN ISNULL(ToplamTutar, 0) - @IptalTutar < 0 THEN 0
                                                  ELSE ISNULL(ToplamTutar, 0) - @IptalTutar
                                              END
                                              WHERE SatisID = @SatisID";

                        using (SqlCommand cmdSatis = new SqlCommand(satisGuncelleSql, baglanti, transaction))
                        {
                            cmdSatis.Parameters.Add("@IptalTutar", SqlDbType.Decimal).Value = iptalTutar;
                            cmdSatis.Parameters.Add("@SatisID", SqlDbType.Int).Value = satisId;
                            cmdSatis.ExecuteNonQuery();
                        }

                        // 4) Fişte aktif kalem kalmadıysa satışı iptale çek
                        string kalanAktifSql = @"SELECT COUNT(*)
                                         FROM [dbo].[SatisDetaylari]
                                         WHERE SatisID = @SatisID
                                           AND ISNULL(IptalMi, 0) = 0";

                        int aktifKalemSayisi;
                        using (SqlCommand cmdSay = new SqlCommand(kalanAktifSql, baglanti, transaction))
                        {
                            cmdSay.Parameters.Add("@SatisID", SqlDbType.Int).Value = satisId;
                            aktifKalemSayisi = Convert.ToInt32(cmdSay.ExecuteScalar());
                        }

                        if (aktifKalemSayisi == 0)
                        {
                            string fisIptalSql = @"UPDATE [dbo].[Satislar]
                                          SET SatisDurumu = N'İptal',
                                              IptalTarihi = GETDATE()
                                          WHERE SatisID = @SatisID";

                            using (SqlCommand cmdFisIptal = new SqlCommand(fisIptalSql, baglanti, transaction))
                            {
                                cmdFisIptal.Parameters.Add("@SatisID", SqlDbType.Int).Value = satisId;
                                cmdFisIptal.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();

                        txtIptalNedeni.Clear();
                        MessageBox.Show("İptal işlemi başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        SatislariListele(dtpIptalTarih.Value);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("İptal işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }



        private void btnTumSatisIptal_Click(object sender, EventArgs e)
        {
            if (_seciliSatisId <= 0 || dgvSatisDetay.Rows.Count == 0)
            {
                MessageBox.Show("Lütfen önce iptal edilecek satışı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string iptalNedeni = txtIptalNedeni.Text.Trim();
            if (string.IsNullOrWhiteSpace(iptalNedeni))
            {
                MessageBox.Show("İptal nedeni zorunludur. Lütfen bir açıklama girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIptalNedeni.Focus();
                return;
            }

            DialogResult onay = MessageBox.Show(
                $"#{_seciliSatisId} numaralı satışın tüm aktif kalemleri iptal edilecek. Emin misiniz?",
                "Tüm Satışı İptal Et",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes) return;

            using (SqlConnection baglanti = _vt.BaglantiOlustur())
            {
                baglanti.Open();
                using (SqlTransaction transaction = baglanti.BeginTransaction())
                {
                    try
                    {
                        DataTable detayDt = new DataTable();
                        string detayGetirSql = @"SELECT
                                                   sd.SatisDetayID,
                                                   sd.UrunID,
                                                   ISNULL(u.KategoriID, 0) AS KategoriID,
                                                   ISNULL(u.UrunAdi, N'Bilinmeyen Ürün') AS UrunAdi,
                                                   sd.Miktar
                                               FROM [dbo].[SatisDetaylari] sd
                                               LEFT JOIN [dbo].[Urunler] u ON sd.UrunID = u.UrunID
                                               WHERE sd.SatisID = @SatisID
                                                 AND ISNULL(sd.IptalMi, 0) = 0";

                        using (SqlCommand cmdGetir = new SqlCommand(detayGetirSql, baglanti, transaction))
                        {
                            cmdGetir.Parameters.Add("@SatisID", SqlDbType.Int).Value = _seciliSatisId;
                            using (SqlDataAdapter da = new SqlDataAdapter(cmdGetir))
                            {
                                da.Fill(detayDt);
                            }
                        }

                        if (detayDt.Rows.Count == 0)
                        {
                            transaction.Rollback();
                            MessageBox.Show("Bu satışta iptal edilecek aktif kalem bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        foreach (DataRow row in detayDt.Rows)
                        {
                            int detayId = Convert.ToInt32(row["SatisDetayID"]);
                            int urunId = Convert.ToInt32(row["UrunID"]);
                            int kategoriId = Convert.ToInt32(row["KategoriID"]);
                            string urunAdi = row["UrunAdi"].ToString();
                            decimal miktar = Convert.ToDecimal(row["Miktar"]);

                            string kalemIptalSql = @"UPDATE [dbo].[SatisDetaylari]
                                                    SET IptalMi = 1,
                                                        IptalNedeni = @IptalNedeni,
                                                        IptalTarihi = GETDATE()
                                                    WHERE SatisDetayID = @DetayID";

                            using (SqlCommand cmdKalem = new SqlCommand(kalemIptalSql, baglanti, transaction))
                            {
                                cmdKalem.Parameters.Add("@IptalNedeni", SqlDbType.NVarChar, 250).Value = iptalNedeni;
                                cmdKalem.Parameters.Add("@DetayID", SqlDbType.Int).Value = detayId;
                                cmdKalem.ExecuteNonQuery();
                            }

                            if (_stokIadeSorulacakKategoriler.Contains(kategoriId))
                            {
                                DialogResult stokKarari = MessageBox.Show(
                                    $"'{urunAdi}' ({miktar} adet) stoğa geri eklensin mi?",
                                    "Stok İade Onayı",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);

                                if (stokKarari == DialogResult.Yes)
                                {
                                    string stokArtirSql = @"UPDATE [dbo].[Urunler]
                                                            SET StokMiktari = ISNULL(StokMiktari, 0) + @Miktar
                                                            WHERE UrunID = @UrunID";

                                    using (SqlCommand cmdStok = new SqlCommand(stokArtirSql, baglanti, transaction))
                                    {
                                        cmdStok.Parameters.Add("@Miktar", SqlDbType.Decimal).Value = miktar;
                                        cmdStok.Parameters.Add("@UrunID", SqlDbType.Int).Value = urunId;
                                        cmdStok.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        string anaSatisIptalSql = @"UPDATE [dbo].[Satislar]
                                                   SET ToplamTutar = 0,
                                                       SatisDurumu = N'İptal',
                                                       IptalTarihi = GETDATE()
                                                   WHERE SatisID = @SatisID";

                        using (SqlCommand cmdAna = new SqlCommand(anaSatisIptalSql, baglanti, transaction))
                        {
                            cmdAna.Parameters.Add("@SatisID", SqlDbType.Int).Value = _seciliSatisId;
                            cmdAna.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        txtIptalNedeni.Clear();
                        MessageBox.Show("Satış tamamen iptal edildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        SatislariListele(dtpIptalTarih.Value);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Satış iptal edilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
