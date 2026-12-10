namespace RestoranSiparisVeSadakatSistemi
{
    partial class RaporForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea7 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend7 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series7 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea8 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend8 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series8 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblTarih = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.btnRaporla = new System.Windows.Forms.Button();
            this.btnCsvAktar = new System.Windows.Forms.Button();
            this.lblOzet = new System.Windows.Forms.Label();
            this.lblOzetMetni = new System.Windows.Forms.Label();
            this.lblUyari = new System.Windows.Forms.Label();
            this.lblUrunSatis = new System.Windows.Forms.Label();
            this.dgwUrunSatis = new System.Windows.Forms.DataGridView();
            this.lblMusteriSadakat = new System.Windows.Forms.Label();
            this.dgwMusteriSadakat = new System.Windows.Forms.DataGridView();
            this.chartGunlukCiro = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartUrunler = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dgwUrunSatis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwMusteriSadakat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartGunlukCiro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartUrunler)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Ravie", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaslik.Location = new System.Drawing.Point(506, 9);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(219, 27);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "SATIŞ RAPORU";
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTarih.Location = new System.Drawing.Point(12, 55);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(120, 24);
            this.lblTarih.TabIndex = 1;
            this.lblTarih.Text = "Tarih Aralığı:";
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(145, 52);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(205, 22);
            this.dtpBaslangic.TabIndex = 2;
            // 
            // dtpBitis
            // 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(354, 52);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(200, 22);
            this.dtpBitis.TabIndex = 3;
            // 
            // btnRaporla
            // 
            this.btnRaporla.Location = new System.Drawing.Point(590, 48);
            this.btnRaporla.Name = "btnRaporla";
            this.btnRaporla.Size = new System.Drawing.Size(137, 26);
            this.btnRaporla.TabIndex = 4;
            this.btnRaporla.Text = "RAPORLA";
            this.btnRaporla.UseVisualStyleBackColor = true;
            this.btnRaporla.Click += new System.EventHandler(this.btnRaporla_Click);
            // 
            // btnCsvAktar
            // 
            this.btnCsvAktar.Location = new System.Drawing.Point(758, 48);
            this.btnCsvAktar.Name = "btnCsvAktar";
            this.btnCsvAktar.Size = new System.Drawing.Size(264, 26);
            this.btnCsvAktar.TabIndex = 5;
            this.btnCsvAktar.Text = "CSV (EXCEL) OLARAK DIŞA AKTAR";
            this.btnCsvAktar.UseVisualStyleBackColor = true;
            this.btnCsvAktar.Click += new System.EventHandler(this.btnCsvAktar_Click);
            // 
            // lblOzet
            // 
            this.lblOzet.BackColor = System.Drawing.Color.Moccasin;
            this.lblOzet.Location = new System.Drawing.Point(12, 100);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Size = new System.Drawing.Size(560, 205);
            this.lblOzet.TabIndex = 6;
            // 
            // lblOzetMetni
            // 
            this.lblOzetMetni.Location = new System.Drawing.Point(12, 310);
            this.lblOzetMetni.Name = "lblOzetMetni";
            this.lblOzetMetni.Size = new System.Drawing.Size(560, 62);
            this.lblOzetMetni.TabIndex = 7;
            // 
            // lblUyari
            // 
            this.lblUyari.ForeColor = System.Drawing.Color.DarkRed;
            this.lblUyari.Location = new System.Drawing.Point(12, 375);
            this.lblUyari.Name = "lblUyari";
            this.lblUyari.Size = new System.Drawing.Size(560, 40);
            this.lblUyari.TabIndex = 8;
            // 
            // lblUrunSatis
            // 
            this.lblUrunSatis.AutoSize = true;
            this.lblUrunSatis.Location = new System.Drawing.Point(12, 418);
            this.lblUrunSatis.Name = "lblUrunSatis";
            this.lblUrunSatis.Size = new System.Drawing.Size(86, 16);
            this.lblUrunSatis.TabIndex = 9;
            this.lblUrunSatis.Text = "Ürün Satışları";
            // 
            // dgwUrunSatis
            // 
            this.dgwUrunSatis.AllowUserToAddRows = false;
            this.dgwUrunSatis.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwUrunSatis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwUrunSatis.Location = new System.Drawing.Point(12, 445);
            this.dgwUrunSatis.Name = "dgwUrunSatis";
            this.dgwUrunSatis.ReadOnly = true;
            this.dgwUrunSatis.RowHeadersWidth = 51;
            this.dgwUrunSatis.RowTemplate.Height = 24;
            this.dgwUrunSatis.Size = new System.Drawing.Size(560, 150);
            this.dgwUrunSatis.TabIndex = 10;
            // 
            // lblMusteriSadakat
            // 
            this.lblMusteriSadakat.AutoSize = true;
            this.lblMusteriSadakat.Location = new System.Drawing.Point(12, 600);
            this.lblMusteriSadakat.Name = "lblMusteriSadakat";
            this.lblMusteriSadakat.Size = new System.Drawing.Size(107, 16);
            this.lblMusteriSadakat.TabIndex = 11;
            this.lblMusteriSadakat.Text = "Müşteri Sadakati";
            // 
            // dgwMusteriSadakat
            // 
            this.dgwMusteriSadakat.AllowUserToAddRows = false;
            this.dgwMusteriSadakat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgwMusteriSadakat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwMusteriSadakat.Location = new System.Drawing.Point(12, 627);
            this.dgwMusteriSadakat.Name = "dgwMusteriSadakat";
            this.dgwMusteriSadakat.ReadOnly = true;
            this.dgwMusteriSadakat.RowHeadersWidth = 51;
            this.dgwMusteriSadakat.RowTemplate.Height = 24;
            this.dgwMusteriSadakat.Size = new System.Drawing.Size(560, 150);
            this.dgwMusteriSadakat.TabIndex = 12;
            // 
            // chartGunlukCiro
            // 
            chartArea7.Name = "ChartArea1";
            this.chartGunlukCiro.ChartAreas.Add(chartArea7);
            legend7.Name = "Legend1";
            this.chartGunlukCiro.Legends.Add(legend7);
            this.chartGunlukCiro.Location = new System.Drawing.Point(590, 100);
            this.chartGunlukCiro.Name = "chartGunlukCiro";
            series7.ChartArea = "ChartArea1";
            series7.Legend = "Legend1";
            series7.Name = "Series1";
            this.chartGunlukCiro.Series.Add(series7);
            this.chartGunlukCiro.Size = new System.Drawing.Size(690, 335);
            this.chartGunlukCiro.TabIndex = 13;
            this.chartGunlukCiro.Text = "chart1";
            // 
            // chartUrunler
            // 
            chartArea8.Name = "ChartArea1";
            this.chartUrunler.ChartAreas.Add(chartArea8);
            legend8.Name = "Legend1";
            this.chartUrunler.Legends.Add(legend8);
            this.chartUrunler.Location = new System.Drawing.Point(590, 445);
            this.chartUrunler.Name = "chartUrunler";
            series8.ChartArea = "ChartArea1";
            series8.Legend = "Legend1";
            series8.Name = "Series1";
            this.chartUrunler.Series.Add(series8);
            this.chartUrunler.Size = new System.Drawing.Size(690, 332);
            this.chartUrunler.TabIndex = 14;
            this.chartUrunler.Text = "chart1";
            // 
            // RaporForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1302, 793);
            this.Controls.Add(this.chartUrunler);
            this.Controls.Add(this.chartGunlukCiro);
            this.Controls.Add(this.dgwMusteriSadakat);
            this.Controls.Add(this.lblMusteriSadakat);
            this.Controls.Add(this.dgwUrunSatis);
            this.Controls.Add(this.lblUrunSatis);
            this.Controls.Add(this.lblUyari);
            this.Controls.Add(this.lblOzetMetni);
            this.Controls.Add(this.lblOzet);
            this.Controls.Add(this.btnCsvAktar);
            this.Controls.Add(this.btnRaporla);
            this.Controls.Add(this.dtpBitis);
            this.Controls.Add(this.dtpBaslangic);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.lblBaslik);
            this.Name = "RaporForm";
            this.Text = "Satış Raporu";
            this.Load += new System.EventHandler(this.RaporForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgwUrunSatis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgwMusteriSadakat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartGunlukCiro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartUrunler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnRaporla;
        private System.Windows.Forms.Button btnCsvAktar;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.Label lblOzetMetni;
        private System.Windows.Forms.Label lblUyari;
        private System.Windows.Forms.Label lblUrunSatis;
        private System.Windows.Forms.DataGridView dgwUrunSatis;
        private System.Windows.Forms.Label lblMusteriSadakat;
        private System.Windows.Forms.DataGridView dgwMusteriSadakat;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGunlukCiro;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartUrunler;
    }
}