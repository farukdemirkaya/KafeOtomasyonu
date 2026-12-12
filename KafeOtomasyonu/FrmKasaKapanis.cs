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
    public partial class FrmKasaKapanis : Form
    {
        private readonly VeriTabani _vt = new VeriTabani();
        private decimal _dunDevirFloat = 0m;
        private decimal _sistemNakitCiro = 0m;
        private decimal _sistemKrediCiro = 0m;
        private bool _bankaTutarManuelDegisti = false;
        private bool _otomatikYaziliyor = false;
        public FrmKasaKapanis()
        {
            InitializeComponent();
        }

        private void FrmKasaKapanis_Load(object sender, EventArgs e)
        {
            dtpKapanisGunu.ValueChanged -= dtpKapanisGunu_ValueChanged;
            dtpKapanisGunu.ValueChanged += dtpKapanisGunu_ValueChanged;
            dtpKapanisGunu.Value = DateTime.Today;
            _bankaTutarManuelDegisti = false;
            OzetVerileriYukle();
            MutabakatiHesapla(bankaOnerisiGuncelle: true);
        }

        private void dtpKapanisGunu_ValueChanged(object sender, EventArgs e)
        {
            _bankaTutarManuelDegisti = false;
            OzetVerileriYukle();
            MutabakatiHesapla(bankaOnerisiGuncelle: true);
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            MutabakatiHesapla(bankaOnerisiGuncelle: !_bankaTutarManuelDegisti);
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OzetVerileriYukle()
        {
            try
            {
                DateTime secilenGun = dtpKapanisGunu.Value.Date;

                // 1. Seçilen günden önceki son kapanışın DevirFloat değeri
                string floatSorgu = @"SELECT TOP 1 ISNULL(DevirFloat, 0)
                              FROM KasaKapanislari
                              WHERE CAST(KapanisGunu AS DATE) < @SecilenGun
                              ORDER BY CAST(KapanisGunu AS DATE) DESC, KapanisID DESC";

                SqlParameter[] floatParam = { new SqlParameter("@SecilenGun", SqlDbType.Date) { Value = secilenGun } };
                DataTable dtFloat = _vt.VeriGetir(floatSorgu, floatParam);

                _dunDevirFloat = (dtFloat != null && dtFloat.Rows.Count > 0 && dtFloat.Rows[0][0] != DBNull.Value)
                    ? Convert.ToDecimal(dtFloat.Rows[0][0])
                    : 0m;

                lblDunFloatBilgi.Text = $"Dün Devir Float: {_dunDevirFloat:C2}";

                // 2. Seçilen günün Sistem Nakit ve Kredi Cirosu (OdemeTipID: 1=Nakit, 2=Kredi Kartı)
                string ciroSorgu = @"SELECT
                                ISNULL(SUM(CASE WHEN OdemeTipID = 1 THEN ToplamTutar ELSE 0 END), 0) AS NakitCiro,
                                ISNULL(SUM(CASE WHEN OdemeTipID = 2 THEN ToplamTutar ELSE 0 END), 0) AS KrediCiro
                             FROM Satislar
                             WHERE CAST(SatisTarihi AS DATE) = @SecilenGun
                               AND ISNULL(SatisDurumu, '') <> 'İptal'";

                SqlParameter[] ciroParam = { new SqlParameter("@SecilenGun", SqlDbType.Date) { Value = secilenGun } };
                DataTable dtCiro = _vt.VeriGetir(ciroSorgu, ciroParam);

                if (dtCiro != null && dtCiro.Rows.Count > 0)
                {
                    _sistemNakitCiro = dtCiro.Rows[0]["NakitCiro"] != DBNull.Value ? Convert.ToDecimal(dtCiro.Rows[0]["NakitCiro"]) : 0m;
                    _sistemKrediCiro = dtCiro.Rows[0]["KrediCiro"] != DBNull.Value ? Convert.ToDecimal(dtCiro.Rows[0]["KrediCiro"]) : 0m;
                }
                else
                {
                    _sistemNakitCiro = 0m;
                    _sistemKrediCiro = 0m;
                }

                lblSistemNakitCiro.Text = $"Sistem Nakit Cirosu :{Environment.NewLine}{_sistemNakitCiro:C2}";
                if (lblSistemKrediCiro != null)
                {
                    lblSistemKrediCiro.Text = $"Sistem Kredi Cirosu :{Environment.NewLine}{_sistemKrediCiro:C2}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kapanış verileri yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal TutarOku(TextBox txt)
        {
            if (txt == null || string.IsNullOrWhiteSpace(txt.Text))
                return 0m;

            string ham = txt.Text.Trim().Replace("₺", "").Trim();
            if (decimal.TryParse(ham, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal sonuc))
                return sonuc;

            if (decimal.TryParse(ham.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out sonuc))
                return sonuc;

            return 0m;
        }

        private void MutabakatiHesapla(bool bankaOnerisiGuncelle = false)
        {
            decimal devirFloat = TutarOku(txtDevirFloat);
            decimal gunlukGider = TutarOku(txtGunlukGider);
            decimal fizikiNakit = TutarOku(txtFizikiNakit);
            decimal posZRaporu = TutarOku(txtPosZRaporu);

            // Giren Nakit = Fiziki Kasa Sayımı - Dün Akşamki Devir Float
            decimal girenNakit = fizikiNakit - _dunDevirFloat;

            // Beklenen Net Nakit = Sistem Nakit Cirosu - Günlük Nakit Giderler
            decimal beklenenNetNakit = _sistemNakitCiro - gunlukGider;

            // Nakit Farkı (+ fazla / - eksik)
            decimal nakitFark = girenNakit - beklenenNetNakit;

            // Kredi Kartı Farkı (+ fazla / - eksik)
            decimal krediFark = posZRaporu - _sistemKrediCiro;

            // Otomatik Banka Önerisi (kasada kalan akşam devir float ayrıldıktan sonraki tutar)
            if (bankaOnerisiGuncelle && !_bankaTutarManuelDegisti)
            {
                decimal onerilenBanka = Math.Max(0m, fizikiNakit - devirFloat);
                _otomatikYaziliyor = true;
                txtBankaTutar.Text = onerilenBanka.ToString("N2", CultureInfo.CurrentCulture);
                _otomatikYaziliyor = false;
            }

            lblGirenNakit.Text = $"Giren Nakit (Sayım - Dün Float) :{Environment.NewLine}{girenNakit:C2}";
            lblNakitFark.Text = $"Nakit Farkı :{Environment.NewLine}{nakitFark:C2} (Beklenen: {beklenenNetNakit:C2})";
            lblKrediFark.Text = $"Kredi Kartı Farkı :{Environment.NewLine}{krediFark:C2}";

            lblNakitFark.ForeColor = nakitFark < 0m ? Color.Firebrick : (nakitFark > 0m ? Color.DarkGoldenrod : Color.ForestGreen);
            lblKrediFark.ForeColor = krediFark < 0m ? Color.Firebrick : (krediFark > 0m ? Color.DarkGoldenrod : Color.ForestGreen);

            if (devirFloat < 400m || devirFloat > 700m)
            {
                lblFloatUyari.Text = $"Float Aralığı :{Environment.NewLine}Önerilen (400 - 700 TL) Dışı!";
                lblFloatUyari.ForeColor = Color.DarkOrange;
            }
            else
            {
                lblFloatUyari.Text = $"Float Aralığı :{Environment.NewLine}Normal (400 - 700 TL)";
                lblFloatUyari.ForeColor = Color.ForestGreen;
            }
        }

        private void txtBankaTutar_TextChanged(object sender, EventArgs e)
        {
            if (!_otomatikYaziliyor)
            {
                _bankaTutarManuelDegisti = true;
            }
        }

        private void btnGecmisRaporlar_Click(object sender, EventArgs e)
        {
            // RolID kontrolünü kendi yönetici/admin RolID değerine göre uyarla (örn. RolID == 1)
            bool yoneticiMi = UserSession.RolID == 1;

            if (!yoneticiMi)
            {
                MessageBox.Show("Geçmiş kasa raporlarını yalnızca yönetici görüntüleyebilir.", "Yetki Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (FrmGecmisKasaRaporlari frm = new FrmGecmisKasaRaporlari())
            {
                frm.ShowDialog();
            }

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                MutabakatiHesapla(bankaOnerisiGuncelle: !_bankaTutarManuelDegisti);

                DateTime kapanisGunu = dtpKapanisGunu.Value.Date;
                decimal devirFloat = TutarOku(txtDevirFloat);
                decimal gunlukGider = TutarOku(txtGunlukGider);
                decimal fizikiNakit = TutarOku(txtFizikiNakit);
                decimal posZRaporu = TutarOku(txtPosZRaporu);
                decimal bankaTutar = TutarOku(txtBankaTutar);
                string aciklama = txtAciklama.Text.Trim();

                if (devirFloat < 0 || gunlukGider < 0 || fizikiNakit < 0 || posZRaporu < 0 || bankaTutar < 0)
                {
                    MessageBox.Show("Tutar alanları negatif olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal girenNakit = fizikiNakit - _dunDevirFloat;
                decimal beklenenNetNakit = _sistemNakitCiro - gunlukGider;
                decimal nakitFark = girenNakit - beklenenNetNakit;
                decimal krediFark = posZRaporu - _sistemKrediCiro;

                if ((nakitFark != 0m || krediFark != 0m) && string.IsNullOrWhiteSpace(aciklama))
                {
                    DialogResult farkOnay = MessageBox.Show(
                        "Nakit veya kredi kartı farkı bulunuyor ancak açıklama boş. Yine de kaydetmek istiyor musunuz?",
                        "Fark Uyarısı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (farkOnay != DialogResult.Yes)
                        return;
                }

                string kontrolSql = "SELECT COUNT(*) FROM KasaKapanislari WHERE KapanisGunu = @KapanisGunu";
                DataTable dtKontrol = _vt.VeriGetir(kontrolSql, new[] { new SqlParameter("@KapanisGunu", SqlDbType.Date) { Value = kapanisGunu } });
                int mevcutKayit = (dtKontrol != null && dtKontrol.Rows.Count > 0) ? Convert.ToInt32(dtKontrol.Rows[0][0]) : 0;

                string sql;
                if (mevcutKayit > 0)
                {
                    DialogResult guncelleOnay = MessageBox.Show(
                        $"{kapanisGunu:dd.MM.yyyy} tarihi için zaten bir kasa kapanışı kayıtlı. Üzerine güncellensin mi?",
                        "Kayıt Mevcut",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (guncelleOnay != DialogResult.Yes)
                        return;

                    sql = @"UPDATE KasaKapanislari
                            SET KayitZamani = GETDATE(),
                                PersonelID = @PersonelID,
                                DevirFloat = @DevirFloat,
                                GunlukGiderler = @GunlukGiderler,
                                FizikiNakitSayimi = @FizikiNakitSayimi,
                                PosZRaporuToplami = @PosZRaporuToplami,
                                BankaYatirilacakTutar = @BankaYatirilacakTutar,
                                SistemNakitCirosu = @SistemNakitCirosu,
                                SistemKrediCirosu = @SistemKrediCirosu,
                                NakitFark = @NakitFark,
                                KrediKartiFark = @KrediKartiFark,
                                Aciklama = @Aciklama
                            WHERE KapanisGunu = @KapanisGunu";
                }
                else
                {
                    sql = @"INSERT INTO KasaKapanislari
                            (KapanisGunu, KayitZamani, PersonelID, DevirFloat, GunlukGiderler,
                             FizikiNakitSayimi, PosZRaporuToplami, BankaYatirilacakTutar,
                             SistemNakitCirosu, SistemKrediCirosu, NakitFark, KrediKartiFark, Aciklama)
                            VALUES
                            (@KapanisGunu, GETDATE(), @PersonelID, @DevirFloat, @GunlukGiderler,
                             @FizikiNakitSayimi, @PosZRaporuToplami, @BankaYatirilacakTutar,
                             @SistemNakitCirosu, @SistemKrediCirosu, @NakitFark, @KrediKartiFark, @Aciklama)";
                }

                SqlParameter[] parametreler =
                {
                    new SqlParameter("@KapanisGunu", SqlDbType.Date) { Value = kapanisGunu },
                    new SqlParameter("@PersonelID", SqlDbType.Int) { Value = UserSession.PersonelID > 0 ? (object)UserSession.PersonelID : DBNull.Value },
                    new SqlParameter("@DevirFloat", SqlDbType.Decimal) { Value = devirFloat },
                    new SqlParameter("@GunlukGiderler", SqlDbType.Decimal) { Value = gunlukGider },
                    new SqlParameter("@FizikiNakitSayimi", SqlDbType.Decimal) { Value = fizikiNakit },
                    new SqlParameter("@PosZRaporuToplami", SqlDbType.Decimal) { Value = posZRaporu },
                    new SqlParameter("@BankaYatirilacakTutar", SqlDbType.Decimal) { Value = bankaTutar },
                    new SqlParameter("@SistemNakitCirosu", SqlDbType.Decimal) { Value = _sistemNakitCiro },
                    new SqlParameter("@SistemKrediCirosu", SqlDbType.Decimal) { Value = _sistemKrediCiro },
                    new SqlParameter("@NakitFark", SqlDbType.Decimal) { Value = nakitFark },
                    new SqlParameter("@KrediKartiFark", SqlDbType.Decimal) { Value = krediFark },
                    new SqlParameter("@Aciklama", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(aciklama) ? (object)DBNull.Value : aciklama }
                };

                _vt.KomutCalistir(sql, parametreler);

                MessageBox.Show("Kasa kapanışı (Z-Raporu) başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kasa kapanışı kaydedilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }


