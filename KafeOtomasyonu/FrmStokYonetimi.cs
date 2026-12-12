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
    public partial class FrmStokYonetimi : Form
    {
        private readonly VeriTabani _vt = new VeriTabani();

        private string _seciliKaynakTablo = string.Empty;
        private int _seciliKayitId = 0;
        private string _seciliUrunAdi = string.Empty;
        private string _seciliBirim = string.Empty;
        private decimal _seciliStokMiktari = 0m;
        public FrmStokYonetimi()
        {
            InitializeComponent();
        }
        private void GridAyarlariniYap()
        {
            dgvUrunler.ReadOnly = true;
            dgvUrunler.AllowUserToAddRows = false;
            dgvUrunler.AllowUserToDeleteRows = false;
            dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUrunler.MultiSelect = false;
            dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUrunler.RowHeadersVisible = false;
            dgvUrunler.BackgroundColor = Color.White;
        }

        private void UrunleriYukle(string aramaMetni = "")
        {
            try
            {
                string sql = @"SELECT
                                    KaynakTablo,
                                    KayitID,
                                    UrunAdi,
                                    Kategori,
                                    Birim,
                                    StokMiktari,
                                    MinStokSiniri,
                                    SonSayimTarihi
                               FROM
                               (
                                   SELECT
                                       N'Urunler' AS KaynakTablo,
                                       u.UrunID AS KayitID,
                                       u.UrunAdi,
                                       k.KategoriAdi AS Kategori,
                                       N'Adet' AS Birim,
                                       CAST(ISNULL(u.StokMiktari, 0) AS DECIMAL(18,2)) AS StokMiktari,
                                       CAST(ISNULL(u.MinStokSiniri, 0) AS DECIMAL(18,2)) AS MinStokSiniri,
                                       u.SonSayimTarihi
                                   FROM [dbo].[Urunler] u
                                   LEFT JOIN [dbo].[Kategoriler] k ON u.KategoriID = k.KategoriID
                                   WHERE u.KategoriID IN (3, 12, 14)

                                   UNION ALL

                                   SELECT
                                       N'DepoStoklari' AS KaynakTablo,
                                       d.DepoUrunID AS KayitID,
                                       d.UrunAdi,
                                       d.Kategori,
                                       d.Birim,
                                       CAST(ISNULL(d.StokMiktari, 0) AS DECIMAL(18,2)) AS StokMiktari,
                                       CAST(ISNULL(d.MinStokSiniri, 0) AS DECIMAL(18,2)) AS MinStokSiniri,
                                       d.SonSayimTarihi
                                   FROM [dbo].[DepoStoklari] d
                                   WHERE d.AktifMi = 1
                               ) BirlesikStok
                               WHERE (@Arama = '' OR UrunAdi LIKE '%' + @Arama + '%' OR Kategori LIKE '%' + @Arama + '%')
                               ORDER BY KaynakTablo DESC, UrunAdi ASC";

                SqlParameter[] parametreler =
                {
                    new SqlParameter("@Arama", SqlDbType.NVarChar, 150) { Value = (aramaMetni ?? string.Empty).Trim() }
                };

                DataTable dt = _vt.VeriGetir(sql, parametreler);
                dgvUrunler.DataSource = dt;

                KolonlariDuzenle();
                KritikStoklariVurgula();

                if (dgvUrunler.Rows.Count > 0)
                {
                    if (_seciliKayitId > 0 && !string.IsNullOrEmpty(_seciliKaynakTablo))
                    {
                        foreach (DataGridViewRow row in dgvUrunler.Rows)
                        {
                            if (row.Cells["KayitID"].Value != null &&
                                row.Cells["KaynakTablo"].Value != null &&
                                Convert.ToInt32(row.Cells["KayitID"].Value) == _seciliKayitId &&
                                row.Cells["KaynakTablo"].Value.ToString() == _seciliKaynakTablo)
                            {
                                row.Selected = true;
                                dgvUrunler.CurrentCell = row.Cells["UrunAdi"];
                                break;
                            }
                        }
                    }

                    SeciliSatiriOku();
                }
                else
                {
                    _seciliKaynakTablo = string.Empty;
                    _seciliKayitId = 0;
                    _seciliUrunAdi = string.Empty;
                    _seciliBirim = string.Empty;
                    _seciliStokMiktari = 0m;
                    lblSeciliUrun.Text = "Seçili Kalem: -";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok listesi yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       

        private void KolonlariDuzenle()
        {
            if (dgvUrunler.Columns.Count == 0) return;

            if (dgvUrunler.Columns["KaynakTablo"] != null)
                dgvUrunler.Columns["KaynakTablo"].Visible = false;

            if (dgvUrunler.Columns["KayitID"] != null)
                dgvUrunler.Columns["KayitID"].Visible = false;

            if (dgvUrunler.Columns["UrunAdi"] != null)
                dgvUrunler.Columns["UrunAdi"].HeaderText = "Ürün / Malzeme Adı";

            if (dgvUrunler.Columns["Kategori"] != null)
                dgvUrunler.Columns["Kategori"].HeaderText = "Kategori";

            if (dgvUrunler.Columns["Birim"] != null)
                dgvUrunler.Columns["Birim"].HeaderText = "Birim";

            if (dgvUrunler.Columns["StokMiktari"] != null)
            {
                dgvUrunler.Columns["StokMiktari"].HeaderText = "Mevcut Stok";
                dgvUrunler.Columns["StokMiktari"].DefaultCellStyle.Format = "N2";
            }

            if (dgvUrunler.Columns["MinStokSiniri"] != null)
            {
                dgvUrunler.Columns["MinStokSiniri"].HeaderText = "Min. Stok";
                dgvUrunler.Columns["MinStokSiniri"].DefaultCellStyle.Format = "N2";
            }

            if (dgvUrunler.Columns["SonSayimTarihi"] != null)
            {
                dgvUrunler.Columns["SonSayimTarihi"].HeaderText = "Son Sayım";
                dgvUrunler.Columns["SonSayimTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }
        }

        private void KritikStoklariVurgula()
        {
            foreach (DataGridViewRow row in dgvUrunler.Rows)
            {
                if (row.IsNewRow) continue;

                decimal stok = row.Cells["StokMiktari"].Value != DBNull.Value
                    ? Convert.ToDecimal(row.Cells["StokMiktari"].Value)
                    : 0m;

                decimal minStok = row.Cells["MinStokSiniri"].Value != DBNull.Value
                    ? Convert.ToDecimal(row.Cells["MinStokSiniri"].Value)
                    : 0m;

                if (minStok > 0m && stok <= minStok)
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void SeciliSatiriOku()
        {
            if (dgvUrunler.CurrentRow == null || dgvUrunler.CurrentRow.DataBoundItem == null)
                return;

            DataRowView drv = dgvUrunler.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;

            DataRow row = drv.Row;
            _seciliKaynakTablo = row["KaynakTablo"].ToString();
            _seciliKayitId = Convert.ToInt32(row["KayitID"]);
            _seciliUrunAdi = row["UrunAdi"].ToString();
            _seciliBirim = row["Birim"] != DBNull.Value ? row["Birim"].ToString() : "Adet";
            _seciliStokMiktari = row["StokMiktari"] != DBNull.Value ? Convert.ToDecimal(row["StokMiktari"]) : 0m;

            lblSeciliUrun.Text = $"Seçili Kalem: {_seciliUrunAdi}  |  Mevcut Stok: {_seciliStokMiktari:N2} {_seciliBirim}";
        }

        private bool MiktarAl(out decimal miktar)
        {
            miktar = 0m;

            if (_seciliKayitId <= 0 || string.IsNullOrEmpty(_seciliKaynakTablo))
            {
                MessageBox.Show("Lütfen önce listeden bir ürün veya malzeme seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string ham = txtMiktar.Text.Trim();
            if (string.IsNullOrWhiteSpace(ham))
            {
                MessageBox.Show("Lütfen miktar girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMiktar.Focus();
                return false;
            }

            if (!decimal.TryParse(ham, NumberStyles.Any, CultureInfo.CurrentCulture, out miktar) &&
                !decimal.TryParse(ham.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out miktar))
            {
                MessageBox.Show("Geçerli bir sayısal miktar girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMiktar.Focus();
                return false;
            }

            if (miktar <= 0m)
            {
                MessageBox.Show("Miktar sıfırdan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMiktar.Focus();
                return false;
            }

            return true;
        }

        private void StokHareketiIsle(string islemTipi, decimal miktar, string aciklama)
        {
            try
            {
                string okuSql = _seciliKaynakTablo == "Urunler"
                    ? "SELECT CAST(ISNULL(StokMiktari, 0) AS DECIMAL(18,2)) FROM [dbo].[Urunler] WHERE UrunID = @ID"
                    : "SELECT CAST(ISNULL(StokMiktari, 0) AS DECIMAL(18,2)) FROM [dbo].[DepoStoklari] WHERE DepoUrunID = @ID";

                DataTable dtMevcut = _vt.VeriGetir(okuSql, new[] { new SqlParameter("@ID", SqlDbType.Int) { Value = _seciliKayitId } });

                if (dtMevcut == null || dtMevcut.Rows.Count == 0)
                {
                    MessageBox.Show("Seçili kayıt bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                decimal oncekiStok = Convert.ToDecimal(dtMevcut.Rows[0][0]);
                decimal sonrakiStok = oncekiStok;

                if (islemTipi == "Ekle")
                {
                    sonrakiStok = oncekiStok + miktar;
                }
                else if (islemTipi == "Azalt" || islemTipi == "Zayi")
                {
                    if (miktar > oncekiStok)
                    {
                        MessageBox.Show(
                            $"Mevcut stok ({oncekiStok:N2} {_seciliBirim}) yetersiz. İşlem iptal edildi.",
                            "Stok Yetersiz",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    sonrakiStok = oncekiStok - miktar;
                }

                string guncelleSql = _seciliKaynakTablo == "Urunler"
                    ? @"UPDATE [dbo].[Urunler]
                        SET StokMiktari = @YeniStok,
                            SonSayimTarihi = GETDATE()
                        WHERE UrunID = @ID"
                    : @"UPDATE [dbo].[DepoStoklari]
                        SET StokMiktari = @YeniStok,
                            SonSayimTarihi = GETDATE()
                        WHERE DepoUrunID = @ID";

                SqlParameter[] guncelleParam =
                {
                    new SqlParameter("@YeniStok", SqlDbType.Decimal) { Value = sonrakiStok },
                    new SqlParameter("@ID", SqlDbType.Int) { Value = _seciliKayitId }
                };

                _vt.KomutCalistir(guncelleSql, guncelleParam);

                // --- TAM BURAYA EKLENECEK ---
                string hareketSql = @"INSERT INTO [dbo].[StokHareketleri]
                                     (UrunID, DepoUrunID, KaynakTablo, IslemTipi, Miktar, OncekiStok, SonrakiStok, Aciklama, IslemTarihi)
                                     VALUES
                                     (@UrunID, @DepoUrunID, @KaynakTablo, @IslemTipi, @Miktar, @OncekiStok, @SonrakiStok, @Aciklama, GETDATE())";

                object logUrunId = _seciliKaynakTablo == "Urunler" ? (object)_seciliKayitId : DBNull.Value;
                object logDepoUrunId = _seciliKaynakTablo == "DepoStoklari" ? (object)_seciliKayitId : DBNull.Value;
                string logAciklama = _seciliKaynakTablo == "DepoStoklari"
                    ? $"[Depo #{_seciliKayitId} - {_seciliUrunAdi}] {aciklama}"
                    : aciklama;

                SqlParameter[] hareketParam =
                {
                    new SqlParameter("@UrunID", SqlDbType.Int) { Value = logUrunId },
                    new SqlParameter("@DepoUrunID", SqlDbType.Int) { Value = logDepoUrunId },
                    new SqlParameter("@KaynakTablo", SqlDbType.NVarChar, 30) { Value = _seciliKaynakTablo },
                    new SqlParameter("@IslemTipi", SqlDbType.NVarChar, 20) { Value = islemTipi },
                    new SqlParameter("@Miktar", SqlDbType.Decimal) { Value = miktar },
                    new SqlParameter("@OncekiStok", SqlDbType.Decimal) { Value = oncekiStok },
                    new SqlParameter("@SonrakiStok", SqlDbType.Decimal) { Value = sonrakiStok },
                    new SqlParameter("@Aciklama", SqlDbType.NVarChar, 300) { Value = string.IsNullOrWhiteSpace(logAciklama) ? (object)DBNull.Value : logAciklama.Trim() }
                };

                _vt.KomutCalistir(hareketSql, hareketParam);
                // --- BURAYA KADAR ---

                txtMiktar.Clear();
                UrunleriYukle(txtAra.Text);
                ZayiKayitlariniYukle(dtpBaslangic.Value, dtpBitis.Value);

                string mesaj = islemTipi == "Zayi"
                    ? $"Zayi kaydı işlendi. Yeni stok: {sonrakiStok:N2} {_seciliBirim}"
                    : $"Stok güncellendi ({islemTipi}). Yeni stok: {sonrakiStok:N2} {_seciliBirim}";

                MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ZayiAciklamasiIste(string urunAdi, decimal miktar)
        {
            using (Form dialog = new Form())
            {
                dialog.Text = "Zayi Açıklaması";
                dialog.Width = 420;
                dialog.Height = 190;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label lblBilgi = new Label
                {
                    Left = 15,
                    Top = 15,
                    Width = 375,
                    Height = 36,
                    Text = $"{urunAdi} için {miktar:N2} {_seciliBirim} zayi çıkış nedeni girin:"
                };

                TextBox txtNot = new TextBox
                {
                    Left = 15,
                    Top = 58,
                    Width = 375
                };

                Button btnTamam = new Button
                {
                    Text = "Kaydet",
                    Left = 210,
                    Top = 102,
                    Width = 85,
                    DialogResult = DialogResult.OK
                };

                Button btnIptal = new Button
                {
                    Text = "İptal",
                    Left = 305,
                    Top = 102,
                    Width = 85,
                    DialogResult = DialogResult.Cancel
                };

                dialog.Controls.AddRange(new Control[] { lblBilgi, txtNot, btnTamam, btnIptal });
                dialog.AcceptButton = btnTamam;
                dialog.CancelButton = btnIptal;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return null;

                if (string.IsNullOrWhiteSpace(txtNot.Text))
                {
                    MessageBox.Show("Zayi işlemi için kısa bir açıklama girmelisiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                return txtNot.Text.Trim();
            }
        }

        private void ZayiGridAyarlariniYap()
        {
        
            if (dgvZayi == null) return;

            dgvZayi.ReadOnly = true;
            dgvZayi.AllowUserToAddRows = false;
            dgvZayi.AllowUserToDeleteRows = false;
            dgvZayi.RowHeadersVisible = false;
            dgvZayi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvZayi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvZayi.ScrollBars = ScrollBars.Vertical;

            if (dgvZayi.Columns.Count >= 3)
            {
                dgvZayi.Columns[0].FillWeight = 24; // Zayi Tarihi
                dgvZayi.Columns[1].FillWeight = 52; // Açıklama
                dgvZayi.Columns[2].FillWeight = 24; // Zayi Adedi
            }
        
        }

        private void ZayiFiltresiniSifirlaVeYukle()
        {
            dtpBaslangic.Value = DateTime.Today.AddDays(-30);
            dtpBitis.Value = DateTime.Today;
            ZayiKayitlariniYukle(dtpBaslangic.Value, dtpBitis.Value);
        }

        private void ZayiKayitlariniYukle(DateTime baslangicTarihi, DateTime bitisTarihi)
        {
            try
            {
                DateTime baslangic = baslangicTarihi.Date;
                DateTime bitisSonrasi = bitisTarihi.Date.AddDays(1);

                string sql = @"SELECT
                            sh.IslemTarihi AS ZayiTarihi,
                            CASE
                                WHEN u.UrunAdi IS NOT NULL AND ISNULL(sh.Aciklama, N'') <> N''
                                    THEN u.UrunAdi + N' - ' + sh.Aciklama
                                WHEN u.UrunAdi IS NOT NULL
                                    THEN u.UrunAdi
                                ELSE ISNULL(sh.Aciklama, N'Zayi Kaydı')
                            END AS Aciklama,
                            CAST(ISNULL(sh.Miktar, 0) AS DECIMAL(18,2)) AS ZayiAdedi
                       FROM [dbo].[StokHareketleri] sh
                       LEFT JOIN [dbo].[Urunler] u ON sh.UrunID = u.UrunID
                       WHERE sh.IslemTipi = N'Zayi'
                         AND sh.IslemTarihi >= @Baslangic
                         AND sh.IslemTarihi < @BitisSonrasi
                       ORDER BY sh.IslemTarihi DESC";

                SqlParameter[] parametreler =
                {
            new SqlParameter("@Baslangic", SqlDbType.DateTime) { Value = baslangic },
            new SqlParameter("@BitisSonrasi", SqlDbType.DateTime) { Value = bitisSonrasi }
        };

                DataTable dt = _vt.VeriGetir(sql, parametreler);
                dgvZayi.DataSource = dt;

                ZayiKolonlariniDuzenle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Zayi kayıtları yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ZayiKolonlariniDuzenle()
        {
            if (dgvZayi.Columns.Count == 0) return;

            if (dgvZayi.Columns["ZayiTarihi"] != null)
            {
                dgvZayi.Columns["ZayiTarihi"].HeaderText = "Zayi Tarihi";
                dgvZayi.Columns["ZayiTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy"; // Saat istemiyorsan bunu kullan
                dgvZayi.Columns["ZayiTarihi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvZayi.Columns["ZayiTarihi"].FillWeight = 22;
                dgvZayi.Columns["ZayiTarihi"].MinimumWidth = 110;
            }

            if (dgvZayi.Columns["Aciklama"] != null)
            {
                dgvZayi.Columns["Aciklama"].HeaderText = "Açıklama";
                dgvZayi.Columns["Aciklama"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvZayi.Columns["Aciklama"].FillWeight = 53;
                dgvZayi.Columns["Aciklama"].MinimumWidth = 160;
            }

            if (dgvZayi.Columns["ZayiAdedi"] != null)
            {
                dgvZayi.Columns["ZayiAdedi"].HeaderText = "Zayi Adedi";
                dgvZayi.Columns["ZayiAdedi"].DefaultCellStyle.Format = "N2";
                dgvZayi.Columns["ZayiAdedi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvZayi.Columns["ZayiAdedi"].FillWeight = 25;
                dgvZayi.Columns["ZayiAdedi"].MinimumWidth = 100;
            }
        }

        private void btnStokEkle_Click(object sender, EventArgs e)
        {
            if (!MiktarAl(out decimal miktar)) return;
            StokHareketiIsle("Ekle", miktar, "Manuel stok girişi");
        }
        private void FrmStokYonetimi_Load(object sender, EventArgs e)
        {
            GridAyarlariniYap();
            UrunleriYukle();
            ZayiFiltresiniSifirlaVeYukle();
            ZayiGridAyarlariniYap();
        }

        private void dgvUrunler_SelectionChanged(object sender, EventArgs e)
        {
            SeciliSatiriOku();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            UrunleriYukle(txtAra.Text);
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            txtMiktar.Clear();
            UrunleriYukle();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStokEkle_Click_1(object sender, EventArgs e)
        {
            if (!MiktarAl(out decimal miktar)) return;
            StokHareketiIsle("Ekle", miktar, "Manuel stok girişi");
        }

        private void btnStokAzalt_Click(object sender, EventArgs e)
        {
            if (!MiktarAl(out decimal miktar)) return;
            StokHareketiIsle("Azalt", miktar, "Manuel stok çıkışı");
        }

        private void btnZayiDus_Click(object sender, EventArgs e)
        {
            if (!MiktarAl(out decimal miktar)) return;

            string aciklama = ZayiAciklamasiIste(_seciliUrunAdi, miktar);
            if (aciklama == null) return;

            StokHareketiIsle("Zayi", miktar, aciklama);
        }

        private void btnZayiAra_Click(object sender, EventArgs e)
        {
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden büyük olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ZayiKayitlariniYukle(dtpBaslangic.Value, dtpBitis.Value);
        }

        private void btnZayiTemizle_Click(object sender, EventArgs e)
        {
            ZayiFiltresiniSifirlaVeYukle();
        }
    }
}
