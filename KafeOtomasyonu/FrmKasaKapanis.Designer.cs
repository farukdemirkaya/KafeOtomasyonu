namespace KafeOtomasyonu
{
    partial class FrmKasaKapanis
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblDunFloatBilgi = new System.Windows.Forms.Label();
            this.dtpKapanisGunu = new System.Windows.Forms.DateTimePicker();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlGirisler = new System.Windows.Forms.Panel();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.txtBankaTutar = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.lblBankaTutar = new System.Windows.Forms.Label();
            this.txtPosZRaporu = new System.Windows.Forms.TextBox();
            this.txtFizikiNakit = new System.Windows.Forms.TextBox();
            this.txtGunlukGider = new System.Windows.Forms.TextBox();
            this.lblPosZRaporu = new System.Windows.Forms.Label();
            this.lblFizikiNakit = new System.Windows.Forms.Label();
            this.lblGunlukGider = new System.Windows.Forms.Label();
            this.txtDevirFloat = new System.Windows.Forms.TextBox();
            this.lblDevirFloat = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblSistemKrediCiro = new System.Windows.Forms.Label();
            this.lblFloatUyari = new System.Windows.Forms.Label();
            this.lblKrediFark = new System.Windows.Forms.Label();
            this.lblNakitFark = new System.Windows.Forms.Label();
            this.lblGirenNakit = new System.Windows.Forms.Label();
            this.lblSistemNakitCiro = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnGecmisRaporlar = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnHesapla = new System.Windows.Forms.Button();
            this.pnlUst.SuspendLayout();
            this.pnlGirisler.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.Controls.Add(this.lblDunFloatBilgi);
            this.pnlUst.Controls.Add(this.dtpKapanisGunu);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Location = new System.Drawing.Point(3, 2);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(754, 66);
            this.pnlUst.TabIndex = 0;
            // 
            // lblDunFloatBilgi
            // 
            this.lblDunFloatBilgi.AutoSize = true;
            this.lblDunFloatBilgi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDunFloatBilgi.Location = new System.Drawing.Point(554, 39);
            this.lblDunFloatBilgi.Name = "lblDunFloatBilgi";
            this.lblDunFloatBilgi.Size = new System.Drawing.Size(189, 20);
            this.lblDunFloatBilgi.TabIndex = 2;
            this.lblDunFloatBilgi.Text = "Dün Devir Float: ₺0,00";
            // 
            // dtpKapanisGunu
            // 
            this.dtpKapanisGunu.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpKapanisGunu.Location = new System.Drawing.Point(560, 10);
            this.dtpKapanisGunu.Name = "dtpKapanisGunu";
            this.dtpKapanisGunu.Size = new System.Drawing.Size(189, 26);
            this.dtpKapanisGunu.TabIndex = 1;
            this.dtpKapanisGunu.ValueChanged += new System.EventHandler(this.dtpKapanisGunu_ValueChanged);
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(6, 11);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(520, 29);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "KASA KAPANIŞI MUTABAKAT (Z-RAPORU)";
            // 
            // pnlGirisler
            // 
            this.pnlGirisler.Controls.Add(this.txtAciklama);
            this.pnlGirisler.Controls.Add(this.txtBankaTutar);
            this.pnlGirisler.Controls.Add(this.lblAciklama);
            this.pnlGirisler.Controls.Add(this.lblBankaTutar);
            this.pnlGirisler.Controls.Add(this.txtPosZRaporu);
            this.pnlGirisler.Controls.Add(this.txtFizikiNakit);
            this.pnlGirisler.Controls.Add(this.txtGunlukGider);
            this.pnlGirisler.Controls.Add(this.lblPosZRaporu);
            this.pnlGirisler.Controls.Add(this.lblFizikiNakit);
            this.pnlGirisler.Controls.Add(this.lblGunlukGider);
            this.pnlGirisler.Controls.Add(this.txtDevirFloat);
            this.pnlGirisler.Controls.Add(this.lblDevirFloat);
            this.pnlGirisler.Controls.Add(this.label1);
            this.pnlGirisler.Location = new System.Drawing.Point(3, 74);
            this.pnlGirisler.Name = "pnlGirisler";
            this.pnlGirisler.Size = new System.Drawing.Size(374, 388);
            this.pnlGirisler.TabIndex = 1;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(184, 250);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(173, 77);
            this.txtAciklama.TabIndex = 11;
            // 
            // txtBankaTutar
            // 
            this.txtBankaTutar.Location = new System.Drawing.Point(257, 211);
            this.txtBankaTutar.Name = "txtBankaTutar";
            this.txtBankaTutar.Size = new System.Drawing.Size(100, 26);
            this.txtBankaTutar.TabIndex = 10;
            this.txtBankaTutar.TextChanged += new System.EventHandler(this.txtBankaTutar_TextChanged);
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new System.Drawing.Point(15, 250);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(163, 20);
            this.lblAciklama.TabIndex = 9;
            this.lblAciklama.Text = "Açıklama / Fark Notu :";
            // 
            // lblBankaTutar
            // 
            this.lblBankaTutar.AutoSize = true;
            this.lblBankaTutar.Location = new System.Drawing.Point(15, 211);
            this.lblBankaTutar.Name = "lblBankaTutar";
            this.lblBankaTutar.Size = new System.Drawing.Size(220, 20);
            this.lblBankaTutar.TabIndex = 9;
            this.lblBankaTutar.Text = "Bankaya Yatırılacak Tutar (₺) :";
            // 
            // txtPosZRaporu
            // 
            this.txtPosZRaporu.Location = new System.Drawing.Point(257, 169);
            this.txtPosZRaporu.Name = "txtPosZRaporu";
            this.txtPosZRaporu.Size = new System.Drawing.Size(100, 26);
            this.txtPosZRaporu.TabIndex = 8;
            // 
            // txtFizikiNakit
            // 
            this.txtFizikiNakit.Location = new System.Drawing.Point(257, 128);
            this.txtFizikiNakit.Name = "txtFizikiNakit";
            this.txtFizikiNakit.Size = new System.Drawing.Size(100, 26);
            this.txtFizikiNakit.TabIndex = 7;
            // 
            // txtGunlukGider
            // 
            this.txtGunlukGider.Location = new System.Drawing.Point(257, 91);
            this.txtGunlukGider.Name = "txtGunlukGider";
            this.txtGunlukGider.Size = new System.Drawing.Size(100, 26);
            this.txtGunlukGider.TabIndex = 6;
            // 
            // lblPosZRaporu
            // 
            this.lblPosZRaporu.AutoSize = true;
            this.lblPosZRaporu.Location = new System.Drawing.Point(11, 172);
            this.lblPosZRaporu.Name = "lblPosZRaporu";
            this.lblPosZRaporu.Size = new System.Drawing.Size(204, 20);
            this.lblPosZRaporu.TabIndex = 5;
            this.lblPosZRaporu.Text = "POS Z-Raporu Toplamı (₺) :";
            // 
            // lblFizikiNakit
            // 
            this.lblFizikiNakit.AutoSize = true;
            this.lblFizikiNakit.Location = new System.Drawing.Point(10, 131);
            this.lblFizikiNakit.Name = "lblFizikiNakit";
            this.lblFizikiNakit.Size = new System.Drawing.Size(243, 20);
            this.lblFizikiNakit.TabIndex = 5;
            this.lblFizikiNakit.Text = "Kasa Sayımı (Fiziki Nakit Net - ₺) :";
            // 
            // lblGunlukGider
            // 
            this.lblGunlukGider.AutoSize = true;
            this.lblGunlukGider.Location = new System.Drawing.Point(11, 94);
            this.lblGunlukGider.Name = "lblGunlukGider";
            this.lblGunlukGider.Size = new System.Drawing.Size(191, 20);
            this.lblGunlukGider.TabIndex = 5;
            this.lblGunlukGider.Text = "Günlük Nakit Giderler (₺) :";
            // 
            // txtDevirFloat
            // 
            this.txtDevirFloat.Location = new System.Drawing.Point(257, 55);
            this.txtDevirFloat.MaxLength = 12;
            this.txtDevirFloat.Name = "txtDevirFloat";
            this.txtDevirFloat.Size = new System.Drawing.Size(100, 26);
            this.txtDevirFloat.TabIndex = 4;
            // 
            // lblDevirFloat
            // 
            this.lblDevirFloat.AutoSize = true;
            this.lblDevirFloat.Location = new System.Drawing.Point(10, 58);
            this.lblDevirFloat.Name = "lblDevirFloat";
            this.lblDevirFloat.Size = new System.Drawing.Size(168, 20);
            this.lblDevirFloat.TabIndex = 3;
            this.lblDevirFloat.Text = "Yarınki Devir Float (₺) :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(297, 40);
            this.label1.TabIndex = 2;
            this.label1.Text = "Bilgi: Yarın sabaha bırakılacak devir float \r\ngenellikle 400 - 700 TL arasında ol" +
    "malıdır.";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblSistemKrediCiro);
            this.panel1.Controls.Add(this.lblFloatUyari);
            this.panel1.Controls.Add(this.lblKrediFark);
            this.panel1.Controls.Add(this.lblNakitFark);
            this.panel1.Controls.Add(this.lblGirenNakit);
            this.panel1.Controls.Add(this.lblSistemNakitCiro);
            this.panel1.Location = new System.Drawing.Point(383, 74);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(374, 388);
            this.panel1.TabIndex = 2;
            // 
            // lblSistemKrediCiro
            // 
            this.lblSistemKrediCiro.AutoSize = true;
            this.lblSistemKrediCiro.Location = new System.Drawing.Point(16, 51);
            this.lblSistemKrediCiro.Name = "lblSistemKrediCiro";
            this.lblSistemKrediCiro.Size = new System.Drawing.Size(212, 20);
            this.lblSistemKrediCiro.TabIndex = 5;
            this.lblSistemKrediCiro.Text = "Sistem Kredi Cirosu : \\n₺0,00";
            // 
            // lblFloatUyari
            // 
            this.lblFloatUyari.AutoSize = true;
            this.lblFloatUyari.Location = new System.Drawing.Point(16, 239);
            this.lblFloatUyari.Name = "lblFloatUyari";
            this.lblFloatUyari.Size = new System.Drawing.Size(270, 20);
            this.lblFloatUyari.TabIndex = 4;
            this.lblFloatUyari.Text = "Float Aralığı : \\nNormal (400 - 700 TL)";
            // 
            // lblKrediFark
            // 
            this.lblKrediFark.AutoSize = true;
            this.lblKrediFark.Location = new System.Drawing.Point(16, 190);
            this.lblKrediFark.Name = "lblKrediFark";
            this.lblKrediFark.Size = new System.Drawing.Size(185, 20);
            this.lblKrediFark.TabIndex = 3;
            this.lblKrediFark.Text = "Kredi Kartı Farkı : \\n₺0,00";
            // 
            // lblNakitFark
            // 
            this.lblNakitFark.AutoSize = true;
            this.lblNakitFark.Location = new System.Drawing.Point(16, 145);
            this.lblNakitFark.Name = "lblNakitFark";
            this.lblNakitFark.Size = new System.Drawing.Size(149, 20);
            this.lblNakitFark.TabIndex = 2;
            this.lblNakitFark.Text = "Nakit Farkı : \\n₺0,00";
            // 
            // lblGirenNakit
            // 
            this.lblGirenNakit.AutoSize = true;
            this.lblGirenNakit.Location = new System.Drawing.Point(16, 95);
            this.lblGirenNakit.Name = "lblGirenNakit";
            this.lblGirenNakit.Size = new System.Drawing.Size(293, 20);
            this.lblGirenNakit.TabIndex = 1;
            this.lblGirenNakit.Text = "Giren Nakit (Sayım - Dün Float) : \\n₺0,00";
            // 
            // lblSistemNakitCiro
            // 
            this.lblSistemNakitCiro.AutoSize = true;
            this.lblSistemNakitCiro.Location = new System.Drawing.Point(16, 11);
            this.lblSistemNakitCiro.Name = "lblSistemNakitCiro";
            this.lblSistemNakitCiro.Size = new System.Drawing.Size(212, 20);
            this.lblSistemNakitCiro.TabIndex = 0;
            this.lblSistemNakitCiro.Text = "Sistem Nakit Cirosu : \\n₺0,00";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnKapat);
            this.panel2.Controls.Add(this.btnGecmisRaporlar);
            this.panel2.Controls.Add(this.btnKaydet);
            this.panel2.Controls.Add(this.btnHesapla);
            this.panel2.Location = new System.Drawing.Point(3, 469);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(754, 77);
            this.panel2.TabIndex = 3;
            // 
            // btnKapat
            // 
            this.btnKapat.Location = new System.Drawing.Point(641, 3);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(110, 71);
            this.btnKapat.TabIndex = 0;
            this.btnKapat.Text = "KAPAT";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // btnGecmisRaporlar
            // 
            this.btnGecmisRaporlar.Location = new System.Drawing.Point(471, 3);
            this.btnGecmisRaporlar.Name = "btnGecmisRaporlar";
            this.btnGecmisRaporlar.Size = new System.Drawing.Size(110, 71);
            this.btnGecmisRaporlar.TabIndex = 0;
            this.btnGecmisRaporlar.Text = "GEÇMİŞ RAPORLAR";
            this.btnGecmisRaporlar.UseVisualStyleBackColor = true;
            this.btnGecmisRaporlar.Click += new System.EventHandler(this.btnGecmisRaporlar_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(231, 3);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(110, 71);
            this.btnKaydet.TabIndex = 0;
            this.btnKaydet.Text = "KAPANIŞI KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnHesapla
            // 
            this.btnHesapla.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHesapla.Location = new System.Drawing.Point(3, 3);
            this.btnHesapla.Name = "btnHesapla";
            this.btnHesapla.Size = new System.Drawing.Size(110, 71);
            this.btnHesapla.TabIndex = 0;
            this.btnHesapla.Text = "MUTABAKATI HESAPLA";
            this.btnHesapla.UseVisualStyleBackColor = true;
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);
            // 
            // FrmKasaKapanis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 568);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlGirisler);
            this.Controls.Add(this.pnlUst);
            this.Name = "FrmKasaKapanis";
            this.Text = "FrmKasaKapanis";
            this.Load += new System.EventHandler(this.FrmKasaKapanis_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlGirisler.ResumeLayout(false);
            this.pnlGirisler.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblDunFloatBilgi;
        private System.Windows.Forms.DateTimePicker dtpKapanisGunu;
        private System.Windows.Forms.Panel pnlGirisler;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblGunlukGider;
        private System.Windows.Forms.TextBox txtDevirFloat;
        private System.Windows.Forms.Label lblDevirFloat;
        private System.Windows.Forms.Label lblPosZRaporu;
        private System.Windows.Forms.Label lblFizikiNakit;
        private System.Windows.Forms.TextBox txtGunlukGider;
        private System.Windows.Forms.TextBox txtFizikiNakit;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.TextBox txtBankaTutar;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Label lblBankaTutar;
        private System.Windows.Forms.TextBox txtPosZRaporu;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblSistemNakitCiro;
        private System.Windows.Forms.Label lblFloatUyari;
        private System.Windows.Forms.Label lblKrediFark;
        private System.Windows.Forms.Label lblNakitFark;
        private System.Windows.Forms.Label lblGirenNakit;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnHesapla;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Button btnGecmisRaporlar;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Label lblSistemKrediCiro;
    }
}