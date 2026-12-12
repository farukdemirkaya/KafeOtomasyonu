namespace KafeOtomasyonu
{
    partial class FrmStokYonetimi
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
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnYenile = new System.Windows.Forms.Button();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.lblSeciliUrun = new System.Windows.Forms.Label();
            this.txtMiktar = new System.Windows.Forms.TextBox();
            this.btnStokEkle = new System.Windows.Forms.Button();
            this.btnStokAzalt = new System.Windows.Forms.Button();
            this.btnZayiDus = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.dgvZayi = new System.Windows.Forms.DataGridView();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.btnZayiAra = new System.Windows.Forms.Button();
            this.btnZayiTemizle = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZayi)).BeginInit();
            this.SuspendLayout();
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(9, 3);
            this.txtAra.Multiline = true;
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(100, 32);
            this.txtAra.TabIndex = 0;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // btnYenile
            // 
            this.btnYenile.Location = new System.Drawing.Point(126, 3);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(101, 32);
            this.btnYenile.TabIndex = 1;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // dgvUrunler
            // 
            this.dgvUrunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUrunler.Location = new System.Drawing.Point(9, 38);
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.RowHeadersWidth = 62;
            this.dgvUrunler.RowTemplate.Height = 28;
            this.dgvUrunler.Size = new System.Drawing.Size(876, 348);
            this.dgvUrunler.TabIndex = 2;
            this.dgvUrunler.SelectionChanged += new System.EventHandler(this.dgvUrunler_SelectionChanged);
            // 
            // lblSeciliUrun
            // 
            this.lblSeciliUrun.AutoSize = true;
            this.lblSeciliUrun.Location = new System.Drawing.Point(13, 396);
            this.lblSeciliUrun.Name = "lblSeciliUrun";
            this.lblSeciliUrun.Size = new System.Drawing.Size(18, 20);
            this.lblSeciliUrun.TabIndex = 3;
            this.lblSeciliUrun.Text = "0";
            // 
            // txtMiktar
            // 
            this.txtMiktar.Location = new System.Drawing.Point(79, 428);
            this.txtMiktar.Multiline = true;
            this.txtMiktar.Name = "txtMiktar";
            this.txtMiktar.Size = new System.Drawing.Size(191, 24);
            this.txtMiktar.TabIndex = 4;
            // 
            // btnStokEkle
            // 
            this.btnStokEkle.Location = new System.Drawing.Point(9, 461);
            this.btnStokEkle.Name = "btnStokEkle";
            this.btnStokEkle.Size = new System.Drawing.Size(75, 55);
            this.btnStokEkle.TabIndex = 5;
            this.btnStokEkle.Text = "Stok Ekle";
            this.btnStokEkle.UseVisualStyleBackColor = true;
            this.btnStokEkle.Click += new System.EventHandler(this.btnStokEkle_Click_1);
            // 
            // btnStokAzalt
            // 
            this.btnStokAzalt.Location = new System.Drawing.Point(105, 461);
            this.btnStokAzalt.Name = "btnStokAzalt";
            this.btnStokAzalt.Size = new System.Drawing.Size(75, 55);
            this.btnStokAzalt.TabIndex = 5;
            this.btnStokAzalt.Text = "Stok Azalt";
            this.btnStokAzalt.UseVisualStyleBackColor = true;
            this.btnStokAzalt.Click += new System.EventHandler(this.btnStokAzalt_Click);
            // 
            // btnZayiDus
            // 
            this.btnZayiDus.Location = new System.Drawing.Point(195, 461);
            this.btnZayiDus.Name = "btnZayiDus";
            this.btnZayiDus.Size = new System.Drawing.Size(75, 55);
            this.btnZayiDus.TabIndex = 5;
            this.btnZayiDus.Text = "Zayi Düş";
            this.btnZayiDus.UseVisualStyleBackColor = true;
            this.btnZayiDus.Click += new System.EventHandler(this.btnZayiDus_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.Location = new System.Drawing.Point(784, 0);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(101, 32);
            this.btnKapat.TabIndex = 1;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // dgvZayi
            // 
            this.dgvZayi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvZayi.Location = new System.Drawing.Point(276, 428);
            this.dgvZayi.Name = "dgvZayi";
            this.dgvZayi.RowHeadersVisible = false;
            this.dgvZayi.RowHeadersWidth = 62;
            this.dgvZayi.RowTemplate.Height = 28;
            this.dgvZayi.Size = new System.Drawing.Size(609, 230);
            this.dgvZayi.TabIndex = 6;
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(9, 537);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(116, 26);
            this.dtpBaslangic.TabIndex = 7;
            // 
            // dtpBitis
            // 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(154, 537);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(116, 26);
            this.dtpBitis.TabIndex = 8;
            // 
            // btnZayiAra
            // 
            this.btnZayiAra.Location = new System.Drawing.Point(9, 581);
            this.btnZayiAra.Name = "btnZayiAra";
            this.btnZayiAra.Size = new System.Drawing.Size(116, 66);
            this.btnZayiAra.TabIndex = 9;
            this.btnZayiAra.Text = "Zayi Ara";
            this.btnZayiAra.UseVisualStyleBackColor = true;
            this.btnZayiAra.Click += new System.EventHandler(this.btnZayiAra_Click);
            // 
            // btnZayiTemizle
            // 
            this.btnZayiTemizle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnZayiTemizle.Location = new System.Drawing.Point(152, 581);
            this.btnZayiTemizle.Name = "btnZayiTemizle";
            this.btnZayiTemizle.Size = new System.Drawing.Size(118, 66);
            this.btnZayiTemizle.TabIndex = 9;
            this.btnZayiTemizle.Text = "Temizle";
            this.btnZayiTemizle.UseVisualStyleBackColor = true;
            this.btnZayiTemizle.Click += new System.EventHandler(this.btnZayiTemizle_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 431);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 20);
            this.label1.TabIndex = 10;
            this.label1.Text = "Miktar :";
            // 
            // FrmStokYonetimi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(897, 659);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnZayiTemizle);
            this.Controls.Add(this.btnZayiAra);
            this.Controls.Add(this.dtpBitis);
            this.Controls.Add(this.dtpBaslangic);
            this.Controls.Add(this.dgvZayi);
            this.Controls.Add(this.btnZayiDus);
            this.Controls.Add(this.btnStokAzalt);
            this.Controls.Add(this.btnStokEkle);
            this.Controls.Add(this.txtMiktar);
            this.Controls.Add(this.lblSeciliUrun);
            this.Controls.Add(this.dgvUrunler);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.txtAra);
            this.Name = "FrmStokYonetimi";
            this.Text = "FrmStokYonetimi";
            this.Load += new System.EventHandler(this.FrmStokYonetimi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZayi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.DataGridView dgvUrunler;
        private System.Windows.Forms.Label lblSeciliUrun;
        private System.Windows.Forms.TextBox txtMiktar;
        private System.Windows.Forms.Button btnStokEkle;
        private System.Windows.Forms.Button btnStokAzalt;
        private System.Windows.Forms.Button btnZayiDus;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.DataGridView dgvZayi;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnZayiAra;
        private System.Windows.Forms.Button btnZayiTemizle;
        private System.Windows.Forms.Label label1;
    }
}