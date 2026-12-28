namespace RestoranSiparisVeSadakatSistemi
{
    partial class SiparisYonetimForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.dgwUrunler = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgwSepet = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbMusteriler = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDownAdet = new System.Windows.Forms.NumericUpDown();
            this.btnSepeteEkle = new System.Windows.Forms.Button();
            this.btnSiparisiTamamla = new System.Windows.Forms.Button();
            this.btnSepetiTemizle = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.mskKartNo = new System.Windows.Forms.MaskedTextBox();
            this.btnOneriAl = new System.Windows.Forms.Button();
            this.lstOneriler = new System.Windows.Forms.ListBox();
            this.lblKampanya = new System.Windows.Forms.Label();
            this.lblOneriBilgi = new System.Windows.Forms.Label();
            this.btnOneriyiSepeteEkle = new System.Windows.Forms.Button();
            this.lblGecmisSiparisler = new System.Windows.Forms.Label();
            this.dgwGecmisSiparisler = new System.Windows.Forms.DataGridView();
            this.lblMasa = new System.Windows.Forms.Label();
            this.lblPuanBakiye = new System.Windows.Forms.Label();
            this.chkPuanKullan = new System.Windows.Forms.CheckBox();
            this.lblIndirim = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgwUrunler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwSepet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownAdet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwGecmisSiparisler)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightSlateGray;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(409, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(323, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "SİPARİŞ YÖNETİM EKRANI";
            // 
            // dgwUrunler
            // 
            this.dgwUrunler.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgwUrunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwUrunler.Location = new System.Drawing.Point(12, 91);
            this.dgwUrunler.Name = "dgwUrunler";
            this.dgwUrunler.RowHeadersWidth = 51;
            this.dgwUrunler.RowTemplate.Height = 24;
            this.dgwUrunler.Size = new System.Drawing.Size(587, 260);
            this.dgwUrunler.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(12, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Ürünler";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(745, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 24);
            this.label3.TabIndex = 3;
            this.label3.Text = "Sepet";
            // 
            // dgwSepet
            // 
            this.dgwSepet.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgwSepet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwSepet.Location = new System.Drawing.Point(749, 91);
            this.dgwSepet.Name = "dgwSepet";
            this.dgwSepet.RowHeadersWidth = 51;
            this.dgwSepet.RowTemplate.Height = 24;
            this.dgwSepet.Size = new System.Drawing.Size(589, 409);
            this.dgwSepet.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(13, 517);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 24);
            this.label4.TabIndex = 5;
            this.label4.Text = "Müşteri:";
            // 
            // cmbMusteriler
            // 
            this.cmbMusteriler.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.cmbMusteriler.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbMusteriler.FormattingEnabled = true;
            this.cmbMusteriler.Location = new System.Drawing.Point(144, 517);
            this.cmbMusteriler.Name = "cmbMusteriler";
            this.cmbMusteriler.Size = new System.Drawing.Size(120, 32);
            this.cmbMusteriler.TabIndex = 6;
            this.cmbMusteriler.SelectedIndexChanged += new System.EventHandler(this.cmbMusteriler_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(13, 576);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 19);
            this.label5.TabIndex = 7;
            this.label5.Text = "Miktar/Adet:";
            // 
            // numericUpDownAdet
            // 
            this.numericUpDownAdet.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.numericUpDownAdet.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numericUpDownAdet.Location = new System.Drawing.Point(144, 565);
            this.numericUpDownAdet.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownAdet.Name = "numericUpDownAdet";
            this.numericUpDownAdet.Size = new System.Drawing.Size(120, 30);
            this.numericUpDownAdet.TabIndex = 8;
            this.numericUpDownAdet.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnSepeteEkle
            // 
            this.btnSepeteEkle.BackColor = System.Drawing.Color.Moccasin;
            this.btnSepeteEkle.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSepeteEkle.Location = new System.Drawing.Point(124, 701);
            this.btnSepeteEkle.Name = "btnSepeteEkle";
            this.btnSepeteEkle.Size = new System.Drawing.Size(227, 62);
            this.btnSepeteEkle.TabIndex = 9;
            this.btnSepeteEkle.Text = "SEPETE EKLE";
            this.btnSepeteEkle.UseVisualStyleBackColor = false;
            this.btnSepeteEkle.Click += new System.EventHandler(this.btnSepeteEkle_Click_1);
            // 
            // btnSiparisiTamamla
            // 
            this.btnSiparisiTamamla.BackColor = System.Drawing.Color.Moccasin;
            this.btnSiparisiTamamla.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisiTamamla.Location = new System.Drawing.Point(458, 702);
            this.btnSiparisiTamamla.Name = "btnSiparisiTamamla";
            this.btnSiparisiTamamla.Size = new System.Drawing.Size(227, 62);
            this.btnSiparisiTamamla.TabIndex = 10;
            this.btnSiparisiTamamla.Text = "SİPARİŞİ TAMAMLA";
            this.btnSiparisiTamamla.UseVisualStyleBackColor = false;
            this.btnSiparisiTamamla.Click += new System.EventHandler(this.btnSiparisiTamamla_Click_1);
            // 
            // btnSepetiTemizle
            // 
            this.btnSepetiTemizle.BackColor = System.Drawing.Color.Moccasin;
            this.btnSepetiTemizle.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSepetiTemizle.Location = new System.Drawing.Point(796, 702);
            this.btnSepetiTemizle.Name = "btnSepetiTemizle";
            this.btnSepetiTemizle.Size = new System.Drawing.Size(227, 62);
            this.btnSepetiTemizle.TabIndex = 11;
            this.btnSepetiTemizle.Text = "SEPETİ TEMİZLE";
            this.btnSepetiTemizle.UseVisualStyleBackColor = false;
            this.btnSepetiTemizle.Click += new System.EventHandler(this.btnSepetiTemizle_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(9, 624);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 19);
            this.label6.TabIndex = 12;
            this.label6.Text = "Kart No:";
            // 
            // mskKartNo
            // 
            this.mskKartNo.Location = new System.Drawing.Point(144, 624);
            this.mskKartNo.Mask = "0000 0000 0000 0000";
            this.mskKartNo.Name = "mskKartNo";
            this.mskKartNo.Size = new System.Drawing.Size(120, 22);
            this.mskKartNo.TabIndex = 13;
            this.mskKartNo.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            // 
            // btnOneriAl
            // 
            this.btnOneriAl.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOneriAl.Location = new System.Drawing.Point(888, 635);
            this.btnOneriAl.Name = "btnOneriAl";
            this.btnOneriAl.Size = new System.Drawing.Size(171, 61);
            this.btnOneriAl.TabIndex = 14;
            this.btnOneriAl.Text = "Öneri Al";
            this.btnOneriAl.UseVisualStyleBackColor = true;
            this.btnOneriAl.Click += new System.EventHandler(this.btnOneriAl_Click);
            // 
            // lstOneriler
            // 
            this.lstOneriler.FormattingEnabled = true;
            this.lstOneriler.HorizontalScrollbar = true;
            this.lstOneriler.ItemHeight = 16;
            this.lstOneriler.Location = new System.Drawing.Point(888, 527);
            this.lstOneriler.Name = "lstOneriler";
            this.lstOneriler.Size = new System.Drawing.Size(450, 68);
            this.lstOneriler.TabIndex = 15;
            // 
            // lblKampanya
            // 
            this.lblKampanya.Location = new System.Drawing.Point(372, 588);
            this.lblKampanya.Name = "lblKampanya";
            this.lblKampanya.Size = new System.Drawing.Size(450, 40);
            this.lblKampanya.TabIndex = 16;
            // 
            // lblOneriBilgi
            // 
            this.lblOneriBilgi.ForeColor = System.Drawing.Color.Gray;
            this.lblOneriBilgi.Location = new System.Drawing.Point(372, 527);
            this.lblOneriBilgi.Name = "lblOneriBilgi";
            this.lblOneriBilgi.Size = new System.Drawing.Size(450, 35);
            this.lblOneriBilgi.TabIndex = 17;
            // 
            // btnOneriyiSepeteEkle
            // 
            this.btnOneriyiSepeteEkle.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOneriyiSepeteEkle.Location = new System.Drawing.Point(1147, 634);
            this.btnOneriyiSepeteEkle.Name = "btnOneriyiSepeteEkle";
            this.btnOneriyiSepeteEkle.Size = new System.Drawing.Size(191, 60);
            this.btnOneriyiSepeteEkle.TabIndex = 18;
            this.btnOneriyiSepeteEkle.Text = "Öneriyi Sepete Ekle";
            this.btnOneriyiSepeteEkle.UseVisualStyleBackColor = true;
            this.btnOneriyiSepeteEkle.Click += new System.EventHandler(this.btnOneriyiSepeteEkle_Click);
            // 
            // lblGecmisSiparisler
            // 
            this.lblGecmisSiparisler.AutoSize = true;
            this.lblGecmisSiparisler.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblGecmisSiparisler.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGecmisSiparisler.Location = new System.Drawing.Point(12, 358);
            this.lblGecmisSiparisler.Name = "lblGecmisSiparisler";
            this.lblGecmisSiparisler.Size = new System.Drawing.Size(250, 24);
            this.lblGecmisSiparisler.TabIndex = 19;
            this.lblGecmisSiparisler.Text = "Müşterinin Geçmiş Siparişleri";
            // 
            // dgwGecmisSiparisler
            // 
            this.dgwGecmisSiparisler.AllowUserToAddRows = false;
            this.dgwGecmisSiparisler.AllowUserToDeleteRows = false;
            this.dgwGecmisSiparisler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwGecmisSiparisler.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgwGecmisSiparisler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwGecmisSiparisler.Location = new System.Drawing.Point(12, 388);
            this.dgwGecmisSiparisler.Name = "dgwGecmisSiparisler";
            this.dgwGecmisSiparisler.ReadOnly = true;
            this.dgwGecmisSiparisler.RowHeadersVisible = false;
            this.dgwGecmisSiparisler.RowHeadersWidth = 51;
            this.dgwGecmisSiparisler.RowTemplate.Height = 24;
            this.dgwGecmisSiparisler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgwGecmisSiparisler.Size = new System.Drawing.Size(587, 112);
            this.dgwGecmisSiparisler.TabIndex = 20;
            // 
            // lblMasa
            // 
            this.lblMasa.AutoSize = true;
            this.lblMasa.BackColor = System.Drawing.Color.Moccasin;
            this.lblMasa.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMasa.Location = new System.Drawing.Point(1000, 14);
            this.lblMasa.Name = "lblMasa";
            this.lblMasa.Size = new System.Drawing.Size(0, 24);
            this.lblMasa.TabIndex = 21;
            // 
            // lblPuanBakiye
            // 
            this.lblPuanBakiye.BackColor = System.Drawing.Color.Moccasin;
            this.lblPuanBakiye.Font = new System.Drawing.Font("Microsoft YaHei", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPuanBakiye.Location = new System.Drawing.Point(372, 636);
            this.lblPuanBakiye.Name = "lblPuanBakiye";
            this.lblPuanBakiye.Size = new System.Drawing.Size(505, 24);
            this.lblPuanBakiye.TabIndex = 22;
            this.lblPuanBakiye.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkPuanKullan
            // 
            this.chkPuanKullan.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.chkPuanKullan.Font = new System.Drawing.Font("Microsoft YaHei", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkPuanKullan.Location = new System.Drawing.Point(372, 664);
            this.chkPuanKullan.Name = "chkPuanKullan";
            this.chkPuanKullan.Size = new System.Drawing.Size(160, 26);
            this.chkPuanKullan.TabIndex = 23;
            this.chkPuanKullan.Text = "Puan kullan";
            this.chkPuanKullan.UseVisualStyleBackColor = false;
            this.chkPuanKullan.CheckedChanged += new System.EventHandler(this.chkPuanKullan_CheckedChanged);
            // 
            // lblIndirim
            // 
            this.lblIndirim.BackColor = System.Drawing.Color.Moccasin;
            this.lblIndirim.Font = new System.Drawing.Font("Microsoft YaHei", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIndirim.Location = new System.Drawing.Point(535, 664);
            this.lblIndirim.Name = "lblIndirim";
            this.lblIndirim.Size = new System.Drawing.Size(342, 26);
            this.lblIndirim.TabIndex = 24;
            this.lblIndirim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SiparisYonetimForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::RestoranSiparisVeSadakatSistemi.Properties.Resources._55c759af_8bf5_4b18_9346_9f21411a24b4;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1412, 795);
            this.Controls.Add(this.lblIndirim);
            this.Controls.Add(this.chkPuanKullan);
            this.Controls.Add(this.lblPuanBakiye);
            this.Controls.Add(this.lblMasa);
            this.Controls.Add(this.dgwGecmisSiparisler);
            this.Controls.Add(this.lblGecmisSiparisler);
            this.Controls.Add(this.btnOneriyiSepeteEkle);
            this.Controls.Add(this.lblOneriBilgi);
            this.Controls.Add(this.lblKampanya);
            this.Controls.Add(this.lstOneriler);
            this.Controls.Add(this.btnOneriAl);
            this.Controls.Add(this.mskKartNo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnSepetiTemizle);
            this.Controls.Add(this.btnSiparisiTamamla);
            this.Controls.Add(this.btnSepeteEkle);
            this.Controls.Add(this.numericUpDownAdet);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbMusteriler);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dgwSepet);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgwUrunler);
            this.Controls.Add(this.label1);
            this.Name = "SiparisYonetimForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sipariş";
            this.Load += new System.EventHandler(this.SiparisYonetimForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgwUrunler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwSepet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownAdet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwGecmisSiparisler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgwUrunler;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgwSepet;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbMusteriler;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericUpDownAdet;
        private System.Windows.Forms.Button btnSepeteEkle;
        private System.Windows.Forms.Button btnSiparisiTamamla;
        private System.Windows.Forms.Button btnSepetiTemizle;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.MaskedTextBox mskKartNo;
        private System.Windows.Forms.Button btnOneriAl;
        private System.Windows.Forms.ListBox lstOneriler;
        private System.Windows.Forms.Label lblKampanya;
        private System.Windows.Forms.Label lblOneriBilgi;
        private System.Windows.Forms.Button btnOneriyiSepeteEkle;
        private System.Windows.Forms.Label lblGecmisSiparisler;
        private System.Windows.Forms.DataGridView dgwGecmisSiparisler;
        private System.Windows.Forms.Label lblMasa;
        private System.Windows.Forms.Label lblPuanBakiye;
        private System.Windows.Forms.CheckBox chkPuanKullan;
        private System.Windows.Forms.Label lblIndirim;
    }
}