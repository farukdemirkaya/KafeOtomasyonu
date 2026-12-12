namespace KafeOtomasyonu
{
    partial class FrmPersonelYonetimi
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
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbGorev = new System.Windows.Forms.ComboBox();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lbl3 = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.btnPersonelEkle = new System.Windows.Forms.Button();
            this.dgvPersoneller = new System.Windows.Forms.DataGridView();
            this.btnDurumDegistir = new System.Windows.Forms.Button();
            this.dtpRaporTarih = new System.Windows.Forms.DateTimePicker();
            this.lblSeciliPersonel = new System.Windows.Forms.Label();
            this.lblToplamSatis = new System.Windows.Forms.Label();
            this.lblTatliSatis = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).BeginInit();
            this.SuspendLayout();
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(120, 13);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(121, 26);
            this.txtAdSoyad.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Ad Soyad :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Rolü :";
            // 
            // cmbGorev
            // 
            this.cmbGorev.FormattingEnabled = true;
            this.cmbGorev.Location = new System.Drawing.Point(120, 61);
            this.cmbGorev.Name = "cmbGorev";
            this.cmbGorev.Size = new System.Drawing.Size(121, 28);
            this.cmbGorev.TabIndex = 3;
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.Location = new System.Drawing.Point(120, 113);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(121, 26);
            this.txtKullaniciAdi.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Kullanıcı Adı :";
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Location = new System.Drawing.Point(13, 162);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(50, 20);
            this.lbl2.TabIndex = 2;
            this.lbl2.Text = "Şifre :";
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(120, 162);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(121, 26);
            this.txtSifre.TabIndex = 4;
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Location = new System.Drawing.Point(13, 210);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(70, 20);
            this.lbl3.TabIndex = 2;
            this.lbl3.Text = "Telefon :";
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(120, 210);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(121, 26);
            this.txtTelefon.TabIndex = 4;
            // 
            // btnPersonelEkle
            // 
            this.btnPersonelEkle.Location = new System.Drawing.Point(17, 253);
            this.btnPersonelEkle.Name = "btnPersonelEkle";
            this.btnPersonelEkle.Size = new System.Drawing.Size(224, 30);
            this.btnPersonelEkle.TabIndex = 5;
            this.btnPersonelEkle.Text = "Personel Ekle ";
            this.btnPersonelEkle.UseVisualStyleBackColor = true;
            this.btnPersonelEkle.Click += new System.EventHandler(this.btnPersonelEkle_Click);
            // 
            // dgvPersoneller
            // 
            this.dgvPersoneller.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersoneller.Location = new System.Drawing.Point(257, 13);
            this.dgvPersoneller.Name = "dgvPersoneller";
            this.dgvPersoneller.RowHeadersWidth = 62;
            this.dgvPersoneller.RowTemplate.Height = 28;
            this.dgvPersoneller.Size = new System.Drawing.Size(596, 443);
            this.dgvPersoneller.TabIndex = 6;
            this.dgvPersoneller.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPersoneller_CellClick);
            // 
            // btnDurumDegistir
            // 
            this.btnDurumDegistir.Location = new System.Drawing.Point(17, 289);
            this.btnDurumDegistir.Name = "btnDurumDegistir";
            this.btnDurumDegistir.Size = new System.Drawing.Size(224, 30);
            this.btnDurumDegistir.TabIndex = 5;
            this.btnDurumDegistir.Text = "Pasife Al / Aktif Yap\r\n\r\n";
            this.btnDurumDegistir.UseVisualStyleBackColor = true;
            this.btnDurumDegistir.Click += new System.EventHandler(this.btnDurumDegistir_Click);
            // 
            // dtpRaporTarih
            // 
            this.dtpRaporTarih.Location = new System.Drawing.Point(17, 325);
            this.dtpRaporTarih.Name = "dtpRaporTarih";
            this.dtpRaporTarih.Size = new System.Drawing.Size(224, 26);
            this.dtpRaporTarih.TabIndex = 7;
            this.dtpRaporTarih.ValueChanged += new System.EventHandler(this.dtpRaporTarih_ValueChanged);
            // 
            // lblSeciliPersonel
            // 
            this.lblSeciliPersonel.AutoSize = true;
            this.lblSeciliPersonel.Location = new System.Drawing.Point(13, 364);
            this.lblSeciliPersonel.Name = "lblSeciliPersonel";
            this.lblSeciliPersonel.Size = new System.Drawing.Size(18, 20);
            this.lblSeciliPersonel.TabIndex = 8;
            this.lblSeciliPersonel.Text = "0";
            // 
            // lblToplamSatis
            // 
            this.lblToplamSatis.AutoSize = true;
            this.lblToplamSatis.Location = new System.Drawing.Point(13, 397);
            this.lblToplamSatis.Name = "lblToplamSatis";
            this.lblToplamSatis.Size = new System.Drawing.Size(18, 20);
            this.lblToplamSatis.TabIndex = 9;
            this.lblToplamSatis.Text = "0";
            // 
            // lblTatliSatis
            // 
            this.lblTatliSatis.AutoSize = true;
            this.lblTatliSatis.Location = new System.Drawing.Point(13, 427);
            this.lblTatliSatis.Name = "lblTatliSatis";
            this.lblTatliSatis.Size = new System.Drawing.Size(18, 20);
            this.lblTatliSatis.TabIndex = 10;
            this.lblTatliSatis.Text = "0";
            // 
            // FrmPersonelYonetimi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 468);
            this.Controls.Add(this.lblTatliSatis);
            this.Controls.Add(this.lblToplamSatis);
            this.Controls.Add(this.lblSeciliPersonel);
            this.Controls.Add(this.dtpRaporTarih);
            this.Controls.Add(this.dgvPersoneller);
            this.Controls.Add(this.btnDurumDegistir);
            this.Controls.Add(this.btnPersonelEkle);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.txtKullaniciAdi);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.cmbGorev);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtAdSoyad);
            this.Name = "FrmPersonelYonetimi";
            this.Text = "FrmPersonelYonetimi";
            this.Load += new System.EventHandler(this.FrmPersonelYonetimi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbGorev;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Button btnPersonelEkle;
        private System.Windows.Forms.DataGridView dgvPersoneller;
        private System.Windows.Forms.Button btnDurumDegistir;
        private System.Windows.Forms.DateTimePicker dtpRaporTarih;
        private System.Windows.Forms.Label lblSeciliPersonel;
        private System.Windows.Forms.Label lblToplamSatis;
        private System.Windows.Forms.Label lblTatliSatis;
    }
}