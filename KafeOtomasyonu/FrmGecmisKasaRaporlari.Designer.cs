namespace KafeOtomasyonu
{
    partial class FrmGecmisKasaRaporlari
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
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.dgvKapanislar = new System.Windows.Forms.DataGridView();
            this.btnFiltrele = new System.Windows.Forms.Button();
            this.btnPdfGoster = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKapanislar)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Location = new System.Drawing.Point(99, 4);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(200, 26);
            this.dtpBaslangic.TabIndex = 0;
            // 
            // dtpBitis
            // 
            this.dtpBitis.Location = new System.Drawing.Point(99, 34);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(200, 26);
            this.dtpBitis.TabIndex = 1;
            // 
            // dgvKapanislar
            // 
            this.dgvKapanislar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKapanislar.Location = new System.Drawing.Point(3, 76);
            this.dgvKapanislar.Name = "dgvKapanislar";
            this.dgvKapanislar.RowHeadersWidth = 62;
            this.dgvKapanislar.RowTemplate.Height = 28;
            this.dgvKapanislar.Size = new System.Drawing.Size(785, 362);
            this.dgvKapanislar.TabIndex = 2;
            // 
            // btnFiltrele
            // 
            this.btnFiltrele.Location = new System.Drawing.Point(315, 4);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(96, 56);
            this.btnFiltrele.TabIndex = 3;
            this.btnFiltrele.Text = "ARA";
            this.btnFiltrele.UseVisualStyleBackColor = true;
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);
            // 
            // btnPdfGoster
            // 
            this.btnPdfGoster.Location = new System.Drawing.Point(561, 4);
            this.btnPdfGoster.Name = "btnPdfGoster";
            this.btnPdfGoster.Size = new System.Drawing.Size(106, 56);
            this.btnPdfGoster.TabIndex = 4;
            this.btnPdfGoster.Text = "PDF Goster";
            this.btnPdfGoster.UseVisualStyleBackColor = true;
            this.btnPdfGoster.Click += new System.EventHandler(this.btnPdfGoster_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.Location = new System.Drawing.Point(682, 4);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(106, 56);
            this.btnKapat.TabIndex = 5;
            this.btnKapat.Text = "KAPAT";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Başlangıç :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Bitiş :";
            this.label2.Click += new System.EventHandler(this.label1_Click);
            // 
            // FrmGecmisKasaRaporlari
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnPdfGoster);
            this.Controls.Add(this.btnFiltrele);
            this.Controls.Add(this.dgvKapanislar);
            this.Controls.Add(this.dtpBitis);
            this.Controls.Add(this.dtpBaslangic);
            this.Name = "FrmGecmisKasaRaporlari";
            this.Text = "FrmGecmisKasaRaporlari";
            this.Load += new System.EventHandler(this.FrmGecmisKasaRaporlari_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKapanislar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.DataGridView dgvKapanislar;
        private System.Windows.Forms.Button btnFiltrele;
        private System.Windows.Forms.Button btnPdfGoster;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}