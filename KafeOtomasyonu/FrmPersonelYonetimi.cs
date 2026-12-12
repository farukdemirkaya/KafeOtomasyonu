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
    public partial class FrmPersonelYonetimi : Form
    {
        private readonly VeriTabani _vt = new VeriTabani();
        private readonly CultureInfo _trCulture = new CultureInfo("tr-TR");

        private const int TatliKategoriId = 3;

        private int _seciliPersonelId = 0;
        private string _seciliPersonelAd = "";
        public FrmPersonelYonetimi()
        {
            InitializeComponent();
        }



        private void GridVeKontrolleriAyarla()
        {
            if (dgvPersoneller != null)
            {
                dgvPersoneller.ReadOnly = true;
                dgvPersoneller.AllowUserToAddRows = false;
                dgvPersoneller.AllowUserToDeleteRows = false;
                dgvPersoneller.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPersoneller.MultiSelect = false;
                dgvPersoneller.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvPersoneller.RowHeadersVisible = false;
                dgvPersoneller.BackgroundColor = Color.White;
            }

            if (dtpRaporTarih != null)
            {
                dtpRaporTarih.Value = DateTime.Today;
            }

            OzetleriSifirla();
        }

        private void RollerYukle()
        {
            if (cmbGorev == null) return;

            string sql = @"SELECT RolID, RolAdi
                           FROM [dbo].[Roller]
                           ORDER BY RolID ASC";

            DataTable dt = _vt.VeriGetir(sql);
            cmbGorev.DisplayMember = "RolAdi";
            cmbGorev.ValueMember = "RolID";
            cmbGorev.DataSource = dt;
        }

        private void PersonelleriListele(int? odakPersonelId = null)
        {
            string sql = @"SELECT
                               p.PersonelID,
                               p.AdSoyad,
                               ISNULL(r.RolAdi, N'Tanımsız') AS Gorev,
                               p.RolID,
                               p.KullaniciAdi,
                               ISNULL(p.Telefon, N'') AS Telefon,
                               ISNULL(p.AktifMi, 1) AS AktifMi,
                               CASE WHEN ISNULL(p.AktifMi, 1) = 1 THEN N'Aktif' ELSE N'Pasif' END AS Durum
                           FROM [dbo].[Personel] p
                           LEFT JOIN [dbo].[Roller] r ON p.RolID = r.RolID
                           ORDER BY ISNULL(p.AktifMi, 1) DESC, p.AdSoyad ASC";

            DataTable dt = _vt.VeriGetir(sql);
            dgvPersoneller.DataSource = dt;
            PersonelGridKolonlariniDuzenle();

            if (dt.Rows.Count > 0)
            {
                int hedefIndex = 0;
                if (odakPersonelId.HasValue)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(dt.Rows[i]["PersonelID"]) == odakPersonelId.Value)
                        {
                            hedefIndex = i;
                            break;
                        }
                    }
                }

                dgvPersoneller.ClearSelection();
                dgvPersoneller.Rows[hedefIndex].Selected = true;
                dgvPersoneller.CurrentCell = dgvPersoneller.Rows[hedefIndex].Cells["AdSoyad"];

                SeciliPersoneliAlVeSatislariGetir(dgvPersoneller.Rows[hedefIndex]);
            }
            else
            {
                _seciliPersonelId = 0;
                _seciliPersonelAd = "";
                OzetleriSifirla();
            }
        }

        private void PersonelGridKolonlariniDuzenle()
        {
            if (dgvPersoneller.Columns.Count == 0) return;

            foreach (string gizli in new[] { "PersonelID", "RolID", "AktifMi" })
            {
                if (dgvPersoneller.Columns[gizli] != null)
                    dgvPersoneller.Columns[gizli].Visible = false;
            }

            if (dgvPersoneller.Columns["AdSoyad"] != null)
            {
                dgvPersoneller.Columns["AdSoyad"].HeaderText = "Ad Soyad";
                dgvPersoneller.Columns["AdSoyad"].FillWeight = 28;
            }

            if (dgvPersoneller.Columns["Gorev"] != null)
            {
                dgvPersoneller.Columns["Gorev"].HeaderText = "Görev";
                dgvPersoneller.Columns["Gorev"].FillWeight = 20;
            }

            if (dgvPersoneller.Columns["KullaniciAdi"] != null)
            {
                dgvPersoneller.Columns["KullaniciAdi"].HeaderText = "Kullanıcı Adı";
                dgvPersoneller.Columns["KullaniciAdi"].FillWeight = 20;
            }

            if (dgvPersoneller.Columns["Telefon"] != null)
            {
                dgvPersoneller.Columns["Telefon"].HeaderText = "Telefon";
                dgvPersoneller.Columns["Telefon"].FillWeight = 18;
            }

            if (dgvPersoneller.Columns["Durum"] != null)
            {
                dgvPersoneller.Columns["Durum"].HeaderText = "Durum";
                dgvPersoneller.Columns["Durum"].FillWeight = 14;
            }
        }





        private void SeciliPersoneliAlVeSatislariGetir(DataGridViewRow row)
        {
            DataRowView satir = row.DataBoundItem as DataRowView;
            if (satir == null) return;

            _seciliPersonelId = Convert.ToInt32(satir["PersonelID"]);
            _seciliPersonelAd = satir["AdSoyad"].ToString();
            bool aktifMi = satir["AktifMi"] != DBNull.Value && Convert.ToBoolean(satir["AktifMi"]);

            if (btnDurumDegistir != null)
            {
                btnDurumDegistir.Text = aktifMi ? "Pasife Al" : "Aktif Yap";
            }

            PersonelSatislariniGetir(_seciliPersonelId, _seciliPersonelAd, dtpRaporTarih.Value);
        }

        private void PersonelSatislariniGetir(int personelId, string adSoyad, DateTime tarih)
        {
            DateTime baslangic = tarih.Date;
            DateTime bitisSonrasi = tarih.Date.AddDays(1);

            string toplamSatisSql = @"SELECT
                                        ISNULL(SUM(ISNULL(sd.AraToplam, 0)), 0) AS ToplamSatis
                                    FROM [dbo].[SatisDetaylari] sd
                                    INNER JOIN [dbo].[Satislar] s ON sd.SatisID = s.SatisID
                                    WHERE s.PersonelID = @PersonelID
                                      AND s.SatisTarihi >= @Baslangic
                                      AND s.SatisTarihi < @BitisSonrasi
                                      AND ISNULL(sd.IptalMi, 0) = 0
                                      AND s.IptalTarihi IS NULL
                                      AND ISNULL(CAST(s.SatisDurumu AS NVARCHAR(30)), N'') NOT IN (N'İptal', N'Iptal', N'0')";

            string tatliSatisSql = @"SELECT
                                       ISNULL(SUM(ISNULL(sd.AraToplam, 0)), 0) AS TatliTutar,
                                       ISNULL(SUM(ISNULL(sd.Miktar, 0)), 0) AS TatliAdet
                                   FROM [dbo].[SatisDetaylari] sd
                                   INNER JOIN [dbo].[Satislar] s ON sd.SatisID = s.SatisID
                                   INNER JOIN [dbo].[Urunler] u ON sd.UrunID = u.UrunID
                                   WHERE s.PersonelID = @PersonelID
                                     AND s.SatisTarihi >= @Baslangic
                                     AND s.SatisTarihi < @BitisSonrasi
                                     AND u.KategoriID = @TatliKategoriID
                                     AND ISNULL(sd.IptalMi, 0) = 0
                                     AND s.IptalTarihi IS NULL
                                     AND ISNULL(CAST(s.SatisDurumu AS NVARCHAR(30)), N'') NOT IN (N'İptal', N'Iptal', N'0')";

            SqlParameter[] ortakParametreler =
            {
                new SqlParameter("@PersonelID", SqlDbType.Int) { Value = personelId },
                new SqlParameter("@Baslangic", SqlDbType.DateTime) { Value = baslangic },
                new SqlParameter("@BitisSonrasi", SqlDbType.DateTime) { Value = bitisSonrasi }
            };

            DataTable dtToplam = _vt.VeriGetir(toplamSatisSql, ortakParametreler);
            decimal toplamSatis = dtToplam.Rows.Count > 0 && dtToplam.Rows[0]["ToplamSatis"] != DBNull.Value
                ? Convert.ToDecimal(dtToplam.Rows[0]["ToplamSatis"])
                : 0m;

            SqlParameter[] tatliParametreler =
            {
                new SqlParameter("@PersonelID", SqlDbType.Int) { Value = personelId },
                new SqlParameter("@Baslangic", SqlDbType.DateTime) { Value = baslangic },
                new SqlParameter("@BitisSonrasi", SqlDbType.DateTime) { Value = bitisSonrasi },
                new SqlParameter("@TatliKategoriID", SqlDbType.Int) { Value = TatliKategoriId }
            };

            DataTable dtTatli = _vt.VeriGetir(tatliSatisSql, tatliParametreler);
            decimal tatliTutar = dtTatli.Rows.Count > 0 && dtTatli.Rows[0]["TatliTutar"] != DBNull.Value
                ? Convert.ToDecimal(dtTatli.Rows[0]["TatliTutar"])
                : 0m;
            decimal tatliAdet = dtTatli.Rows.Count > 0 && dtTatli.Rows[0]["TatliAdet"] != DBNull.Value
                ? Convert.ToDecimal(dtTatli.Rows[0]["TatliAdet"])
                : 0m;

            if (lblSeciliPersonel != null)
                lblSeciliPersonel.Text = $"{adSoyad} ({tarih:dd.MM.yyyy})";

            if (lblToplamSatis != null)
                lblToplamSatis.Text = $"Toplam Satış: {toplamSatis.ToString("C2", _trCulture)}";

            if (lblTatliSatis != null)
                lblTatliSatis.Text = $"Tatlı Satışı: {tatliTutar.ToString("C2", _trCulture)} ({tatliAdet:0.##} adet)";
        }

        private void OzetleriSifirla()
        {
            if (lblSeciliPersonel != null)
                lblSeciliPersonel.Text = "Personel Seçilmedi";

            if (lblToplamSatis != null)
                lblToplamSatis.Text = "Toplam Satış: ₺0,00";

            if (lblTatliSatis != null)
                lblTatliSatis.Text = "Tatlı Satışı: ₺0,00 (0 adet)";
        }

        private void GirisComboBoxlariniYenile()
        {
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm.Name.Contains("Giris") || openForm.Name.Contains("Login"))
                {
                    var refreshMethod = openForm.GetType().GetMethod("PersonelleriGetir")
                                      ?? openForm.GetType().GetMethod("PersonelleriYukle")
                                      ?? openForm.GetType().GetMethod("PersonelListesiniYenile");
                    refreshMethod?.Invoke(openForm, null);
                }
            }
        }

















        private void FrmPersonelYonetimi_Load(object sender, EventArgs e)
        {
            GridVeKontrolleriAyarla();
            RollerYukle();
            PersonelleriListele();
        }

        private void btnPersonelEkle_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string telefon = txtTelefon?.Text.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Ad Soyad, Kullanıcı Adı ve Şifre alanları zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbGorev.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir görev seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rolId = Convert.ToInt32(cmbGorev.SelectedValue);

            string kontrolSql = @"SELECT COUNT(*) FROM [dbo].[Personel] WHERE KullaniciAdi = @KullaniciAdi";
            DataTable kontrolDt = _vt.VeriGetir(kontrolSql, new[]
            {
                new SqlParameter("@KullaniciAdi", SqlDbType.NVarChar, 50) { Value = kullaniciAdi }
            });

            if (kontrolDt.Rows.Count > 0 && Convert.ToInt32(kontrolDt.Rows[0][0]) > 0)
            {
                MessageBox.Show("Bu kullanıcı adı zaten kayıtlı. Farklı bir kullanıcı adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string insertSql = @"INSERT INTO [dbo].[Personel]
                                 (AdSoyad, Telefon, Adres, IseGirisTarihi, RolID, KullaniciAdi, SifreHash, AktifMi)
                                 VALUES
                                 (@AdSoyad, @Telefon, @Adres, @IseGirisTarihi, @RolID, @KullaniciAdi, @SifreHash, 1);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";

            SqlParameter[] parametreler =
            {
                new SqlParameter("@AdSoyad", SqlDbType.NVarChar, 100) { Value = adSoyad },
                new SqlParameter("@Telefon", SqlDbType.NVarChar, 25) { Value = string.IsNullOrWhiteSpace(telefon) ? (object)DBNull.Value : telefon },
                new SqlParameter("@Adres", SqlDbType.NVarChar, 250) { Value = DBNull.Value },
                new SqlParameter("@IseGirisTarihi", SqlDbType.DateTime) { Value = DateTime.Today },
                new SqlParameter("@RolID", SqlDbType.Int) { Value = rolId },
                new SqlParameter("@KullaniciAdi", SqlDbType.NVarChar, 50) { Value = kullaniciAdi },
                new SqlParameter("@SifreHash", SqlDbType.NVarChar, 255) { Value = sifre }
            };

            try
            {
                DataTable eklenenDt = _vt.VeriGetir(insertSql, parametreler);
                int yeniId = (eklenenDt.Rows.Count > 0 && eklenenDt.Rows[0][0] != DBNull.Value)
                    ? Convert.ToInt32(eklenenDt.Rows[0][0])
                    : 0;

                txtAdSoyad.Clear();
                txtKullaniciAdi.Clear();
                txtSifre.Clear();
                if (txtTelefon != null) txtTelefon.Clear();

                PersonelleriListele(yeniId > 0 ? yeniId : (int?)null);
                GirisComboBoxlariniYenile();

                MessageBox.Show("Personel eklendi ve giriş listesi güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personel eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDurumDegistir_Click(object sender, EventArgs e)
        {
            if (dgvPersoneller.CurrentRow == null)
            {
                MessageBox.Show("Lütfen önce bir personel seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView satir = dgvPersoneller.CurrentRow.DataBoundItem as DataRowView;
            if (satir == null) return;

            int personelId = Convert.ToInt32(satir["PersonelID"]);
            string adSoyad = satir["AdSoyad"].ToString();
            bool mevcutAktif = satir["AktifMi"] != DBNull.Value && Convert.ToBoolean(satir["AktifMi"]);
            bool yeniAktif = !mevcutAktif;

            string islemAdi = yeniAktif ? "aktif hale getirmek" : "pasife almak";
            DialogResult onay = MessageBox.Show(
                $"'{adSoyad}' adlı personeli {islemAdi} istiyor musunuz?",
                "Durum Güncelleme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes) return;

            string updateSql = @"UPDATE [dbo].[Personel]
                                 SET AktifMi = @AktifMi
                                 WHERE PersonelID = @PersonelID";

            SqlParameter[] parametreler =
            {
                new SqlParameter("@AktifMi", SqlDbType.Bit) { Value = yeniAktif },
                new SqlParameter("@PersonelID", SqlDbType.Int) { Value = personelId }
            };

            try
            {
                _vt.VeriGetir(updateSql, parametreler);
                PersonelleriListele(personelId);
                GirisComboBoxlariniYenile();

                MessageBox.Show(
                    yeniAktif ? "Personel aktif yapıldı." : "Personel pasife alındı; giriş ekranından gizlendi.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Durum güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void dgvPersoneller_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPersoneller.CurrentRow == null) return;
            SeciliPersoneliAlVeSatislariGetir(dgvPersoneller.CurrentRow);
        }

        private void dtpRaporTarih_ValueChanged(object sender, EventArgs e)
        {
            if (_seciliPersonelId > 0)
            {
                PersonelSatislariniGetir(_seciliPersonelId, _seciliPersonelAd, dtpRaporTarih.Value);
            }
        }
    }
    }

