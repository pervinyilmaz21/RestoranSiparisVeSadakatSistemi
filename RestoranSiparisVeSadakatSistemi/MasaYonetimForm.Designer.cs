namespace RestoranSiparisVeSadakatSistemi
{
    partial class MasaYonetimForm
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblMasalar = new System.Windows.Forms.Label();
            this.dgwMasalar = new System.Windows.Forms.DataGridView();
            this.picQr = new System.Windows.Forms.PictureBox();
            this.lblQrBilgi = new System.Windows.Forms.Label();
            this.lblMasaNo = new System.Windows.Forms.Label();
            this.nudMasaNo = new System.Windows.Forms.NumericUpDown();
            this.lblKapasite = new System.Windows.Forms.Label();
            this.nudKapasite = new System.Windows.Forms.NumericUpDown();
            this.btnMasaEkle = new System.Windows.Forms.Button();
            this.btnAktiflik = new System.Windows.Forms.Button();
            this.btnQrYenile = new System.Windows.Forms.Button();
            this.btnQrKaydet = new System.Windows.Forms.Button();
            this.lblMasaSiparisleri = new System.Windows.Forms.Label();
            this.dgwMasaSiparisleri = new System.Windows.Forms.DataGridView();
            this.btnDurumIlerlet = new System.Windows.Forms.Button();
            this.btnMasayiBosalt = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgwMasalar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMasaNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapasite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwMasaSiparisleri)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.BackColor = System.Drawing.Color.RoyalBlue;
            this.lblBaslik.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(480, 9);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(240, 27);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "MASA YÖNETİM EKRANI";
            //
            // lblMasalar
            //
            this.lblMasalar.AutoSize = true;
            this.lblMasalar.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblMasalar.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMasalar.Location = new System.Drawing.Point(12, 55);
            this.lblMasalar.Name = "lblMasalar";
            this.lblMasalar.Size = new System.Drawing.Size(80, 24);
            this.lblMasalar.TabIndex = 1;
            this.lblMasalar.Text = "Masalar";
            //
            // dgwMasalar
            //
            this.dgwMasalar.AllowUserToAddRows = false;
            this.dgwMasalar.AllowUserToDeleteRows = false;
            this.dgwMasalar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwMasalar.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgwMasalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwMasalar.Location = new System.Drawing.Point(12, 85);
            this.dgwMasalar.MultiSelect = false;
            this.dgwMasalar.Name = "dgwMasalar";
            this.dgwMasalar.ReadOnly = true;
            this.dgwMasalar.RowHeadersWidth = 51;
            this.dgwMasalar.RowTemplate.Height = 24;
            this.dgwMasalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgwMasalar.Size = new System.Drawing.Size(620, 280);
            this.dgwMasalar.TabIndex = 2;
            this.dgwMasalar.SelectionChanged += new System.EventHandler(this.dgwMasalar_SelectionChanged);
            //
            // picQr
            //
            this.picQr.BackColor = System.Drawing.Color.White;
            this.picQr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picQr.Location = new System.Drawing.Point(660, 85);
            this.picQr.Name = "picQr";
            this.picQr.Size = new System.Drawing.Size(300, 300);
            this.picQr.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQr.TabIndex = 3;
            this.picQr.TabStop = false;
            //
            // lblQrBilgi
            //
            this.lblQrBilgi.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblQrBilgi.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblQrBilgi.Location = new System.Drawing.Point(660, 392);
            this.lblQrBilgi.Name = "lblQrBilgi";
            this.lblQrBilgi.Size = new System.Drawing.Size(300, 28);
            this.lblQrBilgi.TabIndex = 4;
            this.lblQrBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblMasaNo
            //
            this.lblMasaNo.AutoSize = true;
            this.lblMasaNo.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblMasaNo.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMasaNo.Location = new System.Drawing.Point(990, 87);
            this.lblMasaNo.Name = "lblMasaNo";
            this.lblMasaNo.Size = new System.Drawing.Size(92, 24);
            this.lblMasaNo.TabIndex = 5;
            this.lblMasaNo.Text = "Masa No:";
            //
            // nudMasaNo
            //
            this.nudMasaNo.BackColor = System.Drawing.Color.Moccasin;
            this.nudMasaNo.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nudMasaNo.Location = new System.Drawing.Point(1100, 85);
            this.nudMasaNo.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.nudMasaNo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMasaNo.Name = "nudMasaNo";
            this.nudMasaNo.Size = new System.Drawing.Size(120, 30);
            this.nudMasaNo.TabIndex = 6;
            this.nudMasaNo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // lblKapasite
            //
            this.lblKapasite.AutoSize = true;
            this.lblKapasite.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblKapasite.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKapasite.Location = new System.Drawing.Point(990, 132);
            this.lblKapasite.Name = "lblKapasite";
            this.lblKapasite.Size = new System.Drawing.Size(90, 24);
            this.lblKapasite.TabIndex = 7;
            this.lblKapasite.Text = "Kapasite:";
            //
            // nudKapasite
            //
            this.nudKapasite.BackColor = System.Drawing.Color.Moccasin;
            this.nudKapasite.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nudKapasite.Location = new System.Drawing.Point(1100, 130);
            this.nudKapasite.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudKapasite.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudKapasite.Name = "nudKapasite";
            this.nudKapasite.Size = new System.Drawing.Size(120, 30);
            this.nudKapasite.TabIndex = 8;
            this.nudKapasite.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            //
            // btnMasaEkle
            //
            this.btnMasaEkle.BackColor = System.Drawing.Color.Moccasin;
            this.btnMasaEkle.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMasaEkle.Location = new System.Drawing.Point(990, 180);
            this.btnMasaEkle.Name = "btnMasaEkle";
            this.btnMasaEkle.Size = new System.Drawing.Size(230, 45);
            this.btnMasaEkle.TabIndex = 9;
            this.btnMasaEkle.Text = "MASA EKLE";
            this.btnMasaEkle.UseVisualStyleBackColor = false;
            this.btnMasaEkle.Click += new System.EventHandler(this.btnMasaEkle_Click);
            //
            // btnAktiflik
            //
            this.btnAktiflik.BackColor = System.Drawing.Color.Moccasin;
            this.btnAktiflik.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAktiflik.Location = new System.Drawing.Point(990, 235);
            this.btnAktiflik.Name = "btnAktiflik";
            this.btnAktiflik.Size = new System.Drawing.Size(230, 45);
            this.btnAktiflik.TabIndex = 10;
            this.btnAktiflik.Text = "SİPARİŞE AÇ / KAPAT";
            this.btnAktiflik.UseVisualStyleBackColor = false;
            this.btnAktiflik.Click += new System.EventHandler(this.btnAktiflik_Click);
            //
            // btnQrYenile
            //
            this.btnQrYenile.BackColor = System.Drawing.Color.Moccasin;
            this.btnQrYenile.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnQrYenile.Location = new System.Drawing.Point(990, 290);
            this.btnQrYenile.Name = "btnQrYenile";
            this.btnQrYenile.Size = new System.Drawing.Size(230, 45);
            this.btnQrYenile.TabIndex = 11;
            this.btnQrYenile.Text = "QR YENİLE";
            this.btnQrYenile.UseVisualStyleBackColor = false;
            this.btnQrYenile.Click += new System.EventHandler(this.btnQrYenile_Click);
            //
            // btnQrKaydet
            //
            this.btnQrKaydet.BackColor = System.Drawing.Color.Moccasin;
            this.btnQrKaydet.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnQrKaydet.Location = new System.Drawing.Point(990, 345);
            this.btnQrKaydet.Name = "btnQrKaydet";
            this.btnQrKaydet.Size = new System.Drawing.Size(230, 45);
            this.btnQrKaydet.TabIndex = 12;
            this.btnQrKaydet.Text = "QR KAYDET (PNG)";
            this.btnQrKaydet.UseVisualStyleBackColor = false;
            this.btnQrKaydet.Click += new System.EventHandler(this.btnQrKaydet_Click);
            //
            // lblMasaSiparisleri
            //
            this.lblMasaSiparisleri.AutoSize = true;
            this.lblMasaSiparisleri.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblMasaSiparisleri.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMasaSiparisleri.Location = new System.Drawing.Point(12, 400);
            this.lblMasaSiparisleri.Name = "lblMasaSiparisleri";
            this.lblMasaSiparisleri.Size = new System.Drawing.Size(240, 24);
            this.lblMasaSiparisleri.TabIndex = 13;
            this.lblMasaSiparisleri.Text = "Seçili Masanın Siparişleri";
            //
            // dgwMasaSiparisleri
            //
            this.dgwMasaSiparisleri.AllowUserToAddRows = false;
            this.dgwMasaSiparisleri.AllowUserToDeleteRows = false;
            this.dgwMasaSiparisleri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwMasaSiparisleri.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgwMasaSiparisleri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwMasaSiparisleri.Location = new System.Drawing.Point(12, 430);
            this.dgwMasaSiparisleri.MultiSelect = false;
            this.dgwMasaSiparisleri.Name = "dgwMasaSiparisleri";
            this.dgwMasaSiparisleri.ReadOnly = true;
            this.dgwMasaSiparisleri.RowHeadersWidth = 51;
            this.dgwMasaSiparisleri.RowTemplate.Height = 24;
            this.dgwMasaSiparisleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgwMasaSiparisleri.Size = new System.Drawing.Size(620, 250);
            this.dgwMasaSiparisleri.TabIndex = 14;
            //
            // btnDurumIlerlet
            //
            this.btnDurumIlerlet.BackColor = System.Drawing.Color.Moccasin;
            this.btnDurumIlerlet.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDurumIlerlet.Location = new System.Drawing.Point(660, 450);
            this.btnDurumIlerlet.Name = "btnDurumIlerlet";
            this.btnDurumIlerlet.Size = new System.Drawing.Size(300, 50);
            this.btnDurumIlerlet.TabIndex = 15;
            this.btnDurumIlerlet.Text = "SİPARİŞ DURUMUNU İLERLET";
            this.btnDurumIlerlet.UseVisualStyleBackColor = false;
            this.btnDurumIlerlet.Click += new System.EventHandler(this.btnDurumIlerlet_Click);
            //
            // btnMasayiBosalt
            //
            this.btnMasayiBosalt.BackColor = System.Drawing.Color.Moccasin;
            this.btnMasayiBosalt.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMasayiBosalt.Location = new System.Drawing.Point(660, 515);
            this.btnMasayiBosalt.Name = "btnMasayiBosalt";
            this.btnMasayiBosalt.Size = new System.Drawing.Size(300, 50);
            this.btnMasayiBosalt.TabIndex = 16;
            this.btnMasayiBosalt.Text = "MASAYI BOŞALT";
            this.btnMasayiBosalt.UseVisualStyleBackColor = false;
            this.btnMasayiBosalt.Click += new System.EventHandler(this.btnMasayiBosalt_Click);
            //
            // MasaYonetimForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::RestoranSiparisVeSadakatSistemi.Properties.Resources._0bdca308_b8aa_4a3c_88b9_0c04193e5b0d;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1250, 700);
            this.Controls.Add(this.btnMasayiBosalt);
            this.Controls.Add(this.btnDurumIlerlet);
            this.Controls.Add(this.dgwMasaSiparisleri);
            this.Controls.Add(this.lblMasaSiparisleri);
            this.Controls.Add(this.btnQrKaydet);
            this.Controls.Add(this.btnQrYenile);
            this.Controls.Add(this.btnAktiflik);
            this.Controls.Add(this.btnMasaEkle);
            this.Controls.Add(this.nudKapasite);
            this.Controls.Add(this.lblKapasite);
            this.Controls.Add(this.nudMasaNo);
            this.Controls.Add(this.lblMasaNo);
            this.Controls.Add(this.lblQrBilgi);
            this.Controls.Add(this.picQr);
            this.Controls.Add(this.dgwMasalar);
            this.Controls.Add(this.lblMasalar);
            this.Controls.Add(this.lblBaslik);
            this.Name = "MasaYonetimForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Masa Yönetimi";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MasaYonetimForm_FormClosed);
            this.Load += new System.EventHandler(this.MasaYonetimForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgwMasalar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMasaNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapasite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwMasaSiparisleri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblMasalar;
        private System.Windows.Forms.DataGridView dgwMasalar;
        private System.Windows.Forms.PictureBox picQr;
        private System.Windows.Forms.Label lblQrBilgi;
        private System.Windows.Forms.Label lblMasaNo;
        private System.Windows.Forms.NumericUpDown nudMasaNo;
        private System.Windows.Forms.Label lblKapasite;
        private System.Windows.Forms.NumericUpDown nudKapasite;
        private System.Windows.Forms.Button btnMasaEkle;
        private System.Windows.Forms.Button btnAktiflik;
        private System.Windows.Forms.Button btnQrYenile;
        private System.Windows.Forms.Button btnQrKaydet;
        private System.Windows.Forms.Label lblMasaSiparisleri;
        private System.Windows.Forms.DataGridView dgwMasaSiparisleri;
        private System.Windows.Forms.Button btnDurumIlerlet;
        private System.Windows.Forms.Button btnMasayiBosalt;
    }
}
