namespace KafeOtomasyonu
{
    partial class FrmSatisGecmisi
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
            this.btnAra = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.dgvSatisOzet = new System.Windows.Forms.DataGridView();
            this.lblNakitToplam = new System.Windows.Forms.Label();
            this.lblKrediliToplam = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisOzet)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(98, 10);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(124, 26);
            this.dtpBaslangic.TabIndex = 0;
            // 
            // dtpBitis
            // 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(293, 11);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(124, 26);
            this.dtpBitis.TabIndex = 0;
            this.dtpBitis.ValueChanged += new System.EventHandler(this.dtpBitis_ValueChanged);
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(443, 10);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(85, 43);
            this.btnAra.TabIndex = 1;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(553, 10);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(85, 43);
            this.btnTemizle.TabIndex = 1;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // dgvSatisOzet
            // 
            this.dgvSatisOzet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSatisOzet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSatisOzet.Location = new System.Drawing.Point(12, 59);
            this.dgvSatisOzet.Name = "dgvSatisOzet";
            this.dgvSatisOzet.ReadOnly = true;
            this.dgvSatisOzet.RowHeadersVisible = false;
            this.dgvSatisOzet.RowHeadersWidth = 62;
            this.dgvSatisOzet.RowTemplate.Height = 28;
            this.dgvSatisOzet.Size = new System.Drawing.Size(626, 269);
            this.dgvSatisOzet.TabIndex = 2;
            // 
            // lblNakitToplam
            // 
            this.lblNakitToplam.AutoSize = true;
            this.lblNakitToplam.Location = new System.Drawing.Point(17, 346);
            this.lblNakitToplam.Name = "lblNakitToplam";
            this.lblNakitToplam.Size = new System.Drawing.Size(51, 20);
            this.lblNakitToplam.TabIndex = 3;
            this.lblNakitToplam.Text = "label1";
            // 
            // lblKrediliToplam
            // 
            this.lblKrediliToplam.AutoSize = true;
            this.lblKrediliToplam.Location = new System.Drawing.Point(289, 346);
            this.lblKrediliToplam.Name = "lblKrediliToplam";
            this.lblKrediliToplam.Size = new System.Drawing.Size(51, 20);
            this.lblKrediliToplam.TabIndex = 4;
            this.lblKrediliToplam.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Başlangıç :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(235, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "Bitiş :";
            // 
            // FrmSatisGecmisi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(645, 382);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblKrediliToplam);
            this.Controls.Add(this.lblNakitToplam);
            this.Controls.Add(this.dgvSatisOzet);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.dtpBitis);
            this.Controls.Add(this.dtpBaslangic);
            this.Name = "FrmSatisGecmisi";
            this.Text = "FrmSatisGecmisi";
            this.Load += new System.EventHandler(this.FrmSatisGecmisi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisOzet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgvSatisOzet;
        private System.Windows.Forms.Label lblNakitToplam;
        private System.Windows.Forms.Label lblKrediliToplam;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}