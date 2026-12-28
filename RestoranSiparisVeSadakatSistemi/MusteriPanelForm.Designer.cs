namespace RestoranSiparisVeSadakatSistemi
{
    partial class MusteriPanelForm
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
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.lblPuan = new System.Windows.Forms.Label();
            this.btnQrSiparis = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.lblSiparislerim = new System.Windows.Forms.Label();
            this.dgwSiparislerim = new System.Windows.Forms.DataGridView();
            this.lblPuanHareketleri = new System.Windows.Forms.Label();
            this.dgwPuanHareketleri = new System.Windows.Forms.DataGridView();
            this.lblOneriBaslik = new System.Windows.Forms.Label();
            this.btnOneriAl = new System.Windows.Forms.Button();
            this.lstOneriler = new System.Windows.Forms.ListBox();
            this.lblKampanya = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgwSiparislerim)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwPuanHareketleri)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.BackColor = System.Drawing.Color.RoyalBlue;
            this.lblBaslik.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(470, 9);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(240, 27);
            this.lblBaslik.Text = "MÜŞTERİ PANELİ";
            this.lblBaslik.TabIndex = 0;
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblHosgeldin.Font = new System.Drawing.Font("Microsoft YaHei", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHosgeldin.Location = new System.Drawing.Point(12, 55);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(500, 27);
            this.lblHosgeldin.Text = "";
            this.lblHosgeldin.TabIndex = 1;
            // 
            // lblPuan
            // 
            this.lblPuan.BackColor = System.Drawing.Color.Moccasin;
            this.lblPuan.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPuan.Location = new System.Drawing.Point(12, 88);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(1160, 30);
            this.lblPuan.Text = "";
            this.lblPuan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPuan.TabIndex = 2;
            // 
            // btnQrSiparis
            // 
            this.btnQrSiparis.BackColor = System.Drawing.Color.Moccasin;
            this.btnQrSiparis.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnQrSiparis.Location = new System.Drawing.Point(12, 130);
            this.btnQrSiparis.Name = "btnQrSiparis";
            this.btnQrSiparis.Size = new System.Drawing.Size(300, 55);
            this.btnQrSiparis.Text = "QR İLE SİPARİŞ VER";
            this.btnQrSiparis.UseVisualStyleBackColor = false;
            this.btnQrSiparis.Click += new System.EventHandler(this.btnQrSiparis_Click);
            this.btnQrSiparis.TabIndex = 3;
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.Moccasin;
            this.btnCikis.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.Location = new System.Drawing.Point(1022, 130);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(150, 55);
            this.btnCikis.Text = "ÇIKIŞ YAP";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            this.btnCikis.TabIndex = 4;
            // 
            // lblSiparislerim
            // 
            this.lblSiparislerim.AutoSize = true;
            this.lblSiparislerim.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblSiparislerim.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSiparislerim.Location = new System.Drawing.Point(12, 200);
            this.lblSiparislerim.Name = "lblSiparislerim";
            this.lblSiparislerim.Size = new System.Drawing.Size(120, 24);
            this.lblSiparislerim.Text = "Siparişlerim";
            this.lblSiparislerim.TabIndex = 5;
            // 
            // dgwSiparislerim
            // 
            this.dgwSiparislerim.AllowUserToAddRows = false;
            this.dgwSiparislerim.AllowUserToDeleteRows = false;
            this.dgwSiparislerim.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwSiparislerim.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgwSiparislerim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwSiparislerim.Location = new System.Drawing.Point(12, 228);
            this.dgwSiparislerim.Name = "dgwSiparislerim";
            this.dgwSiparislerim.ReadOnly = true;
            this.dgwSiparislerim.RowHeadersVisible = false;
            this.dgwSiparislerim.RowHeadersWidth = 51;
            this.dgwSiparislerim.RowTemplate.Height = 24;
            this.dgwSiparislerim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgwSiparislerim.Size = new System.Drawing.Size(700, 250);
            this.dgwSiparislerim.TabIndex = 6;
            // 
            // lblPuanHareketleri
            // 
            this.lblPuanHareketleri.AutoSize = true;
            this.lblPuanHareketleri.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblPuanHareketleri.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPuanHareketleri.Location = new System.Drawing.Point(730, 200);
            this.lblPuanHareketleri.Name = "lblPuanHareketleri";
            this.lblPuanHareketleri.Size = new System.Drawing.Size(170, 24);
            this.lblPuanHareketleri.Text = "Puan Hareketlerim";
            this.lblPuanHareketleri.TabIndex = 7;
            // 
            // dgwPuanHareketleri
            // 
            this.dgwPuanHareketleri.AllowUserToAddRows = false;
            this.dgwPuanHareketleri.AllowUserToDeleteRows = false;
            this.dgwPuanHareketleri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwPuanHareketleri.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgwPuanHareketleri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwPuanHareketleri.Location = new System.Drawing.Point(730, 228);
            this.dgwPuanHareketleri.Name = "dgwPuanHareketleri";
            this.dgwPuanHareketleri.ReadOnly = true;
            this.dgwPuanHareketleri.RowHeadersVisible = false;
            this.dgwPuanHareketleri.RowHeadersWidth = 51;
            this.dgwPuanHareketleri.RowTemplate.Height = 24;
            this.dgwPuanHareketleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgwPuanHareketleri.Size = new System.Drawing.Size(442, 250);
            this.dgwPuanHareketleri.TabIndex = 8;
            // 
            // lblOneriBaslik
            // 
            this.lblOneriBaslik.AutoSize = true;
            this.lblOneriBaslik.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblOneriBaslik.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOneriBaslik.Location = new System.Drawing.Point(12, 492);
            this.lblOneriBaslik.Name = "lblOneriBaslik";
            this.lblOneriBaslik.Size = new System.Drawing.Size(250, 24);
            this.lblOneriBaslik.Text = "Size Özel Öneriler";
            this.lblOneriBaslik.TabIndex = 9;
            // 
            // btnOneriAl
            // 
            this.btnOneriAl.BackColor = System.Drawing.Color.Moccasin;
            this.btnOneriAl.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOneriAl.Location = new System.Drawing.Point(12, 522);
            this.btnOneriAl.Name = "btnOneriAl";
            this.btnOneriAl.Size = new System.Drawing.Size(230, 50);
            this.btnOneriAl.Text = "BANA ÖNERİ GETİR";
            this.btnOneriAl.UseVisualStyleBackColor = false;
            this.btnOneriAl.Click += new System.EventHandler(this.btnOneriAl_Click);
            this.btnOneriAl.TabIndex = 10;
            // 
            // lstOneriler
            // 
            this.lstOneriler.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstOneriler.FormattingEnabled = true;
            this.lstOneriler.HorizontalScrollbar = true;
            this.lstOneriler.ItemHeight = 19;
            this.lstOneriler.Location = new System.Drawing.Point(255, 522);
            this.lstOneriler.Name = "lstOneriler";
            this.lstOneriler.Size = new System.Drawing.Size(917, 99);
            this.lstOneriler.TabIndex = 11;
            // 
            // lblKampanya
            // 
            this.lblKampanya.BackColor = System.Drawing.Color.Moccasin;
            this.lblKampanya.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKampanya.Location = new System.Drawing.Point(255, 628);
            this.lblKampanya.Name = "lblKampanya";
            this.lblKampanya.Size = new System.Drawing.Size(917, 52);
            this.lblKampanya.Text = "";
            this.lblKampanya.TabIndex = 12;
            // 
            // MusteriPanelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::RestoranSiparisVeSadakatSistemi.Properties.Resources._0bdca308_b8aa_4a3c_88b9_0c04193e5b0d;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1185, 695);
            this.Controls.Add(this.lblKampanya);
            this.Controls.Add(this.lstOneriler);
            this.Controls.Add(this.btnOneriAl);
            this.Controls.Add(this.lblOneriBaslik);
            this.Controls.Add(this.dgwPuanHareketleri);
            this.Controls.Add(this.lblPuanHareketleri);
            this.Controls.Add(this.dgwSiparislerim);
            this.Controls.Add(this.lblSiparislerim);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnQrSiparis);
            this.Controls.Add(this.lblPuan);
            this.Controls.Add(this.lblHosgeldin);
            this.Controls.Add(this.lblBaslik);
            this.Name = "MusteriPanelForm";
            this.Text = "Müşteri Paneli";
            this.Load += new System.EventHandler(this.MusteriPanelForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgwSiparislerim)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwPuanHareketleri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Button btnQrSiparis;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Label lblSiparislerim;
        private System.Windows.Forms.DataGridView dgwSiparislerim;
        private System.Windows.Forms.Label lblPuanHareketleri;
        private System.Windows.Forms.DataGridView dgwPuanHareketleri;
        private System.Windows.Forms.Label lblOneriBaslik;
        private System.Windows.Forms.Button btnOneriAl;
        private System.Windows.Forms.ListBox lstOneriler;
        private System.Windows.Forms.Label lblKampanya;
    }
}
