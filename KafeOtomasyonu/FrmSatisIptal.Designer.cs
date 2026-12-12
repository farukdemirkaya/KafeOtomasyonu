namespace KafeOtomasyonu
{
    partial class FrmSatisIptal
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
            this.dtpIptalTarih = new System.Windows.Forms.DateTimePicker();
            this.btnSatisGetir = new System.Windows.Forms.Button();
            this.dgvSatislar = new System.Windows.Forms.DataGridView();
            this.dgvSatisDetay = new System.Windows.Forms.DataGridView();
            this.txtIptalNedeni = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSeciliUrunIptal = new System.Windows.Forms.Button();
            this.btnTumSatisIptal = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisDetay)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpIptalTarih
            // 
            this.dtpIptalTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpIptalTarih.Location = new System.Drawing.Point(6, 6);
            this.dtpIptalTarih.Name = "dtpIptalTarih";
            this.dtpIptalTarih.Size = new System.Drawing.Size(127, 26);
            this.dtpIptalTarih.TabIndex = 0;
            // 
            // btnSatisGetir
            // 
            this.btnSatisGetir.Location = new System.Drawing.Point(520, 6);
            this.btnSatisGetir.Name = "btnSatisGetir";
            this.btnSatisGetir.Size = new System.Drawing.Size(91, 36);
            this.btnSatisGetir.TabIndex = 1;
            this.btnSatisGetir.Text = "Listele";
            this.btnSatisGetir.UseVisualStyleBackColor = true;
            this.btnSatisGetir.Click += new System.EventHandler(this.btnSatisGetir_Click);
            // 
            // dgvSatislar
            // 
            this.dgvSatislar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSatislar.Location = new System.Drawing.Point(6, 48);
            this.dgvSatislar.Name = "dgvSatislar";
            this.dgvSatislar.RowHeadersWidth = 62;
            this.dgvSatislar.RowTemplate.Height = 28;
            this.dgvSatislar.Size = new System.Drawing.Size(605, 246);
            this.dgvSatislar.TabIndex = 2;
            this.dgvSatislar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSatislar_CellClick);
            // 
            // dgvSatisDetay
            // 
            this.dgvSatisDetay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSatisDetay.Location = new System.Drawing.Point(6, 301);
            this.dgvSatisDetay.Name = "dgvSatisDetay";
            this.dgvSatisDetay.RowHeadersWidth = 62;
            this.dgvSatisDetay.RowTemplate.Height = 28;
            this.dgvSatisDetay.Size = new System.Drawing.Size(605, 349);
            this.dgvSatisDetay.TabIndex = 3;
            // 
            // txtIptalNedeni
            // 
            this.txtIptalNedeni.Location = new System.Drawing.Point(134, 665);
            this.txtIptalNedeni.Multiline = true;
            this.txtIptalNedeni.Name = "txtIptalNedeni";
            this.txtIptalNedeni.Size = new System.Drawing.Size(183, 87);
            this.txtIptalNedeni.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(2, 665);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "İptal nedeni girişi :";
            // 
            // btnSeciliUrunIptal
            // 
            this.btnSeciliUrunIptal.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSeciliUrunIptal.Location = new System.Drawing.Point(338, 665);
            this.btnSeciliUrunIptal.Name = "btnSeciliUrunIptal";
            this.btnSeciliUrunIptal.Size = new System.Drawing.Size(73, 87);
            this.btnSeciliUrunIptal.TabIndex = 6;
            this.btnSeciliUrunIptal.Text = "Seçili Ürünü İptal Et";
            this.btnSeciliUrunIptal.UseVisualStyleBackColor = true;
            this.btnSeciliUrunIptal.Click += new System.EventHandler(this.btnSeciliUrunIptal_Click);
            // 
            // btnTumSatisIptal
            // 
            this.btnTumSatisIptal.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTumSatisIptal.Location = new System.Drawing.Point(438, 665);
            this.btnTumSatisIptal.Name = "btnTumSatisIptal";
            this.btnTumSatisIptal.Size = new System.Drawing.Size(73, 87);
            this.btnTumSatisIptal.TabIndex = 6;
            this.btnTumSatisIptal.Text = "Tüm Satışı İptal Et";
            this.btnTumSatisIptal.UseVisualStyleBackColor = true;
            this.btnTumSatisIptal.Click += new System.EventHandler(this.btnTumSatisIptal_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.btnKapat.Location = new System.Drawing.Point(538, 665);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(73, 87);
            this.btnKapat.TabIndex = 6;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // FrmSatisIptal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 759);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnTumSatisIptal);
            this.Controls.Add(this.btnSeciliUrunIptal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtIptalNedeni);
            this.Controls.Add(this.dgvSatisDetay);
            this.Controls.Add(this.dgvSatislar);
            this.Controls.Add(this.btnSatisGetir);
            this.Controls.Add(this.dtpIptalTarih);
            this.Name = "FrmSatisIptal";
            this.Text = "FrmSatisIptal";
            this.Load += new System.EventHandler(this.FrmSatisIptal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisDetay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpIptalTarih;
        private System.Windows.Forms.Button btnSatisGetir;
        private System.Windows.Forms.DataGridView dgvSatislar;
        private System.Windows.Forms.DataGridView dgvSatisDetay;
        private System.Windows.Forms.TextBox txtIptalNedeni;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSeciliUrunIptal;
        private System.Windows.Forms.Button btnTumSatisIptal;
        private System.Windows.Forms.Button btnKapat;
    }
}