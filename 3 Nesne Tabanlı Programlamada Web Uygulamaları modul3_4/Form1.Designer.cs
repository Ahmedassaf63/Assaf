namespace Hesap2
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtAnaPara = new System.Windows.Forms.TextBox();
            this.txtTur = new System.Windows.Forms.TextBox();
            this.btnHesapla = new System.Windows.Forms.Button();
            this.lblAylikOdeme = new System.Windows.Forms.Label();
            this.lblToplamOdeme = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbKrediTuru = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // txtAnaPara
            // 
            this.txtAnaPara.Location = new System.Drawing.Point(60, 117);
            this.txtAnaPara.Name = "txtAnaPara";
            this.txtAnaPara.Size = new System.Drawing.Size(100, 22);
            this.txtAnaPara.TabIndex = 0;
            // 
            // txtTur
            // 
            this.txtTur.Location = new System.Drawing.Point(245, 117);
            this.txtTur.Name = "txtTur";
            this.txtTur.Size = new System.Drawing.Size(100, 22);
            this.txtTur.TabIndex = 1;
            // 
            // btnHesapla
            // 
            this.btnHesapla.Location = new System.Drawing.Point(245, 249);
            this.btnHesapla.Name = "btnHesapla";
            this.btnHesapla.Size = new System.Drawing.Size(75, 23);
            this.btnHesapla.TabIndex = 3;
            this.btnHesapla.Text = "Hesapla";
            this.btnHesapla.UseVisualStyleBackColor = true;
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);
            // 
            // lblAylikOdeme
            // 
            this.lblAylikOdeme.AutoSize = true;
            this.lblAylikOdeme.Location = new System.Drawing.Point(79, 219);
            this.lblAylikOdeme.Name = "lblAylikOdeme";
            this.lblAylikOdeme.Size = new System.Drawing.Size(0, 16);
            this.lblAylikOdeme.TabIndex = 4;
            // 
            // lblToplamOdeme
            // 
            this.lblToplamOdeme.AutoSize = true;
            this.lblToplamOdeme.Location = new System.Drawing.Point(79, 285);
            this.lblToplamOdeme.Name = "lblToplamOdeme";
            this.lblToplamOdeme.Size = new System.Drawing.Size(0, 16);
            this.lblToplamOdeme.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(57, 94);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Çekilecek Miktar:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(272, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Vade:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(477, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Kredi Türü:";
            // 
            // cmbKrediTuru
            // 
            this.cmbKrediTuru.FormattingEnabled = true;
            this.cmbKrediTuru.Items.AddRange(new object[] {
            "Ziraat Kredisi",
            "Taşıt Kredisi",
            "Ak Bank Kredisi",
            "Konut Kredisi"});
            this.cmbKrediTuru.Location = new System.Drawing.Point(459, 113);
            this.cmbKrediTuru.Name = "cmbKrediTuru";
            this.cmbKrediTuru.Size = new System.Drawing.Size(121, 24);
            this.cmbKrediTuru.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cmbKrediTuru);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblToplamOdeme);
            this.Controls.Add(this.lblAylikOdeme);
            this.Controls.Add(this.btnHesapla);
            this.Controls.Add(this.txtTur);
            this.Controls.Add(this.txtAnaPara);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtAnaPara;
        private System.Windows.Forms.TextBox txtTur;
        private System.Windows.Forms.Button btnHesapla;
        private System.Windows.Forms.Label lblAylikOdeme;
        private System.Windows.Forms.Label lblToplamOdeme;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbKrediTuru;
    }
}

