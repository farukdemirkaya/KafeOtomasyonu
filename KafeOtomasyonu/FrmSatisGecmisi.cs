using KafeOtomasyonu.Core;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace KafeOtomasyonu
{
    public partial class FrmSatisGecmisi : Form
    {
        private readonly VeriTabani _vt = new VeriTabani();
        private readonly CultureInfo _trCulture = new CultureInfo("tr-TR");

        public FrmSatisGecmisi()
        {
            InitializeComponent();
        }

        private void FrmSatisGecmisi_Load(object sender, EventArgs e)
        {
            GridAyarlariniYap();
            FiltreyiSifirlaVeYukle();
        }

        private void GridAyarlariniYap()
        {
            dgvSatisOzet.ReadOnly = true;
            dgvSatisOzet.AllowUserToAddRows = false;
            dgvSatisOzet.AllowUserToDeleteRows = false;
            dgvSatisOzet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSatisOzet.MultiSelect = false;
            dgvSatisOzet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSatisOzet.ScrollBars = ScrollBars.Vertical;
            dgvSatisOzet.RowHeadersVisible = false;
            dgvSatisOzet.BackgroundColor = Color.White;
        }

        private void FiltreyiSifirlaVeYukle()
        {
            dtpBaslangic.Value = DateTime.Today.AddDays(-30);
            dtpBitis.Value = DateTime.Today;
            SatisGecmisiniYukle(dtpBaslangic.Value, dtpBitis.Value);
        }

        private void SatisGecmisiniYukle(DateTime baslangicTarihi, DateTime bitisTarihi)
        {
            DateTime basTarih = baslangicTarihi.Date;
            DateTime bitisSonrasi = bitisTarihi.Date.AddDays(1);

            try
            {
                string ozetSql = @"SELECT
                               CONCAT(
                                   CAST(SUM(sd.Miktar) AS INT),
                                   N' adet ',
                                   u.UrunAdi
                               ) AS SatisOzeti,
                               SUM(ISNULL(sd.AraToplam, sd.Miktar * sd.BirimFiyat)) AS ToplamTutar
                           FROM [dbo].[SatisDetaylari] sd
                           INNER JOIN [dbo].[Satislar] s ON sd.SatisID = s.SatisID
                           INNER JOIN [dbo].[Urunler] u ON sd.UrunID = u.UrunID
                           WHERE s.SatisTarihi >= @Baslangic
                             AND s.SatisTarihi < @BitisSonrasi
                             AND ISNULL(sd.IptalMi, 0) = 0
                             AND s.IptalTarihi IS NULL
                             AND ISNULL(CAST(s.SatisDurumu AS NVARCHAR(30)), N'') NOT IN (N'İptal', N'Iptal', N'0')
                           GROUP BY u.UrunID, u.UrunAdi
                           ORDER BY ToplamTutar DESC, u.UrunAdi ASC";

                SqlParameter[] parametreler =
                {
            new SqlParameter("@Baslangic", SqlDbType.DateTime) { Value = basTarih },
            new SqlParameter("@BitisSonrasi", SqlDbType.DateTime) { Value = bitisSonrasi }
        };

                DataTable dtOzet = _vt.VeriGetir(ozetSql, parametreler);
                dgvSatisOzet.DataSource = dtOzet;
                KolonlariDuzenle();

                OdemeToplamlariniGetir(basTarih, bitisSonrasi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış geçmişi yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OdemeToplamlariniGetir(DateTime basTarih, DateTime bitisSonrasi)
        {
            string odemeSql = @"SELECT
                                    ISNULL(SUM(CASE WHEN s.OdemeTipID = 1 THEN s.ToplamTutar ELSE 0 END), 0) AS NakitToplam,
                                    ISNULL(SUM(CASE WHEN s.OdemeTipID <> 1 THEN s.ToplamTutar ELSE 0 END), 0) AS KrediToplam
                                FROM [dbo].[Satislar] s
                                WHERE s.SatisTarihi >= @Baslangic
                                  AND s.SatisTarihi < @BitisSonrasi
                                  AND s.IptalTarihi IS NULL
                                  AND ISNULL(CAST(s.SatisDurumu AS NVARCHAR(30)), N'') NOT IN (N'İptal', N'Iptal', N'0')";

            SqlParameter[] parametreler =
            {
                new SqlParameter("@Baslangic", SqlDbType.DateTime) { Value = basTarih },
                new SqlParameter("@BitisSonrasi", SqlDbType.DateTime) { Value = bitisSonrasi }
            };

            DataTable dtOdeme = _vt.VeriGetir(odemeSql, parametreler);
            decimal nakitToplam = 0m;
            decimal krediToplam = 0m;

            if (dtOdeme.Rows.Count > 0)
            {
                nakitToplam = dtOdeme.Rows[0]["NakitToplam"] != DBNull.Value
                    ? Convert.ToDecimal(dtOdeme.Rows[0]["NakitToplam"])
                    : 0m;
                krediToplam = dtOdeme.Rows[0]["KrediToplam"] != DBNull.Value
                    ? Convert.ToDecimal(dtOdeme.Rows[0]["KrediToplam"])
                    : 0m;
            }

            if (lblNakitToplam != null)
                lblNakitToplam.Text = $"Nakit Satış Toplamı: {nakitToplam.ToString("C2", _trCulture)}";

            if (lblKrediliToplam != null)
                lblKrediliToplam.Text = $"Kredili Satış Toplamı: {krediToplam.ToString("C2", _trCulture)}";
        }

        private void KolonlariDuzenle()
        {
            if (dgvSatisOzet.Columns.Count == 0) return;

            if (dgvSatisOzet.Columns["SatisOzeti"] != null)
            {
                dgvSatisOzet.Columns["SatisOzeti"].HeaderText = "Satılan Ürün Özeti";
                dgvSatisOzet.Columns["SatisOzeti"].FillWeight = 70;
            }

            if (dgvSatisOzet.Columns["ToplamTutar"] != null)
            {
                dgvSatisOzet.Columns["ToplamTutar"].HeaderText = "Toplam Tutar";
                dgvSatisOzet.Columns["ToplamTutar"].DefaultCellStyle.Format = "C2";
                dgvSatisOzet.Columns["ToplamTutar"].DefaultCellStyle.FormatProvider = _trCulture;
                dgvSatisOzet.Columns["ToplamTutar"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvSatisOzet.Columns["ToplamTutar"].FillWeight = 30;
            }
        }

        private void dtpBitis_ValueChanged(object sender, EventArgs e)
        {
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden büyük olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SatisGecmisiniYukle(dtpBaslangic.Value, dtpBitis.Value);
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FiltreyiSifirlaVeYukle();
        }
    }
}