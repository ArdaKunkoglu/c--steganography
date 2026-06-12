namespace Steganografi_2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnResimSecGizle = new System.Windows.Forms.Button();
            this.picGizli = new System.Windows.Forms.Button();
            this.txtGizlenecekMesaj = new System.Windows.Forms.TextBox();
            this.btnGizleVeKaydet = new System.Windows.Forms.Button();
            this.txtOkunanMesaj = new System.Windows.Forms.TextBox();
            this.btnResimSecOku = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Location = new System.Drawing.Point(24, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(253, 207);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnResimSecGizle
            // 
            this.btnResimSecGizle.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnResimSecGizle.Location = new System.Drawing.Point(84, 299);
            this.btnResimSecGizle.Name = "btnResimSecGizle";
            this.btnResimSecGizle.Size = new System.Drawing.Size(116, 48);
            this.btnResimSecGizle.TabIndex = 1;
            this.btnResimSecGizle.Text = "Resim Seçiniz";
            this.btnResimSecGizle.UseVisualStyleBackColor = true;
            this.btnResimSecGizle.Click += new System.EventHandler(this.btnResimSecGizle_Click);
            // 
            // picGizli
            // 
            this.picGizli.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.picGizli.Location = new System.Drawing.Point(549, 280);
            this.picGizli.Name = "picGizli";
            this.picGizli.Size = new System.Drawing.Size(126, 53);
            this.picGizli.TabIndex = 2;
            this.picGizli.Text = "Resim Seçiniz";
            this.picGizli.UseVisualStyleBackColor = true;
            this.picGizli.Click += new System.EventHandler(this.btnResimSecOku_Click);
            // 
            // txtGizlenecekMesaj
            // 
            this.txtGizlenecekMesaj.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtGizlenecekMesaj.Location = new System.Drawing.Point(24, 352);
            this.txtGizlenecekMesaj.Name = "txtGizlenecekMesaj";
            this.txtGizlenecekMesaj.Size = new System.Drawing.Size(237, 27);
            this.txtGizlenecekMesaj.TabIndex = 3;
            // 
            // btnGizleVeKaydet
            // 
            this.btnGizleVeKaydet.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGizleVeKaydet.Location = new System.Drawing.Point(73, 385);
            this.btnGizleVeKaydet.Name = "btnGizleVeKaydet";
            this.btnGizleVeKaydet.Size = new System.Drawing.Size(139, 53);
            this.btnGizleVeKaydet.TabIndex = 4;
            this.btnGizleVeKaydet.Text = "Mesaj Gizle";
            this.btnGizleVeKaydet.UseVisualStyleBackColor = true;
            this.btnGizleVeKaydet.Click += new System.EventHandler(this.btnGizleVeKaydet_Click);
            // 
            // txtOkunanMesaj
            // 
            this.txtOkunanMesaj.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOkunanMesaj.Location = new System.Drawing.Point(497, 352);
            this.txtOkunanMesaj.Name = "txtOkunanMesaj";
            this.txtOkunanMesaj.Size = new System.Drawing.Size(237, 27);
            this.txtOkunanMesaj.TabIndex = 5;
            // 
            // btnResimSecOku
            // 
            this.btnResimSecOku.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnResimSecOku.Location = new System.Drawing.Point(549, 385);
            this.btnResimSecOku.Name = "btnResimSecOku";
            this.btnResimSecOku.Size = new System.Drawing.Size(139, 53);
            this.btnResimSecOku.TabIndex = 6;
            this.btnResimSecOku.Text = "Mesajı Çöz";
            this.btnResimSecOku.UseVisualStyleBackColor = true;
            this.btnResimSecOku.Click += new System.EventHandler(this.btnMesajiCoz_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Location = new System.Drawing.Point(497, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(253, 207);
            this.pictureBox2.TabIndex = 7;
            this.pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnResimSecOku);
            this.Controls.Add(this.txtOkunanMesaj);
            this.Controls.Add(this.btnGizleVeKaydet);
            this.Controls.Add(this.txtGizlenecekMesaj);
            this.Controls.Add(this.picGizli);
            this.Controls.Add(this.btnResimSecGizle);
            this.Controls.Add(this.pictureBox1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Steganografi Uygulaması";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnResimSecGizle;
        private System.Windows.Forms.Button picGizli;
        private System.Windows.Forms.TextBox txtGizlenecekMesaj;
        private System.Windows.Forms.Button btnGizleVeKaydet;
        private System.Windows.Forms.TextBox txtOkunanMesaj;
        private System.Windows.Forms.Button btnResimSecOku;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

