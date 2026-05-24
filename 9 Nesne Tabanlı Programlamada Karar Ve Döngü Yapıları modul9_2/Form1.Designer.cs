namespace YerlesimPilani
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
            this.txtKatNo = new System.Windows.Forms.TextBox();
            this.btnGoster = new System.Windows.Forms.Button();
            this.lstSonuc = new System.Windows.Forms.ListBox();
            this.lblKatNumarasi = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtKatNo
            // 
            this.txtKatNo.Location = new System.Drawing.Point(138, 124);
            this.txtKatNo.Name = "txtKatNo";
            this.txtKatNo.Size = new System.Drawing.Size(100, 22);
            this.txtKatNo.TabIndex = 0;
            // 
            // btnGoster
            // 
            this.btnGoster.Location = new System.Drawing.Point(268, 124);
            this.btnGoster.Name = "btnGoster";
            this.btnGoster.Size = new System.Drawing.Size(75, 23);
            this.btnGoster.TabIndex = 1;
            this.btnGoster.Text = "Göster";
            this.btnGoster.UseVisualStyleBackColor = true;
            this.btnGoster.Click += new System.EventHandler(this.btnGoster_Click);
            // 
            // lstSonuc
            // 
            this.lstSonuc.FormattingEnabled = true;
            this.lstSonuc.ItemHeight = 16;
            this.lstSonuc.Location = new System.Drawing.Point(138, 210);
            this.lstSonuc.Name = "lstSonuc";
            this.lstSonuc.Size = new System.Drawing.Size(205, 100);
            this.lstSonuc.TabIndex = 2;
            // 
            // lblKatNumarasi
            // 
            this.lblKatNumarasi.AutoSize = true;
            this.lblKatNumarasi.Location = new System.Drawing.Point(36, 127);
            this.lblKatNumarasi.Name = "lblKatNumarasi";
            this.lblKatNumarasi.Size = new System.Drawing.Size(90, 16);
            this.lblKatNumarasi.TabIndex = 3;
            this.lblKatNumarasi.Text = "Kat Numarası:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblKatNumarasi);
            this.Controls.Add(this.lstSonuc);
            this.Controls.Add(this.btnGoster);
            this.Controls.Add(this.txtKatNo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtKatNo;
        private System.Windows.Forms.Button btnGoster;
        private System.Windows.Forms.ListBox lstSonuc;
        private System.Windows.Forms.Label lblKatNumarasi;
    }
}

