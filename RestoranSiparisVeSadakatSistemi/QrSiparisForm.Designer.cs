namespace RestoranSiparisVeSadakatSistemi
{
    partial class QrSiparisForm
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
            this.lblAciklama = new System.Windows.Forms.Label();
            this.btnQrSec = new System.Windows.Forms.Button();
            this.picQr = new System.Windows.Forms.PictureBox();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.btnSipariseBasla = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.BackColor = System.Drawing.Color.RoyalBlue;
            this.lblBaslik.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(190, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(180, 27);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "QR İLE SİPARİŞ";
            //
            // lblAciklama
            //
            this.lblAciklama.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblAciklama.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAciklama.Location = new System.Drawing.Point(40, 55);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(480, 45);
            this.lblAciklama.TabIndex = 1;
            this.lblAciklama.Text = "Masadaki QR kodun resmini seçin (telefon kamerasıyla okutmanın bilgisayardaki karşılığı).";
            this.lblAciklama.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnQrSec
            //
            this.btnQrSec.BackColor = System.Drawing.Color.Moccasin;
            this.btnQrSec.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnQrSec.Location = new System.Drawing.Point(165, 110);
            this.btnQrSec.Name = "btnQrSec";
            this.btnQrSec.Size = new System.Drawing.Size(230, 45);
            this.btnQrSec.TabIndex = 2;
            this.btnQrSec.Text = "QR RESMİ SEÇ";
            this.btnQrSec.UseVisualStyleBackColor = false;
            this.btnQrSec.Click += new System.EventHandler(this.btnQrSec_Click);
            //
            // picQr
            //
            this.picQr.BackColor = System.Drawing.Color.White;
            this.picQr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picQr.Location = new System.Drawing.Point(130, 170);
            this.picQr.Name = "picQr";
            this.picQr.Size = new System.Drawing.Size(300, 300);
            this.picQr.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQr.TabIndex = 3;
            this.picQr.TabStop = false;
            //
            // lblSonuc
            //
            this.lblSonuc.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblSonuc.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSonuc.Location = new System.Drawing.Point(40, 480);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Size = new System.Drawing.Size(480, 50);
            this.lblSonuc.TabIndex = 4;
            this.lblSonuc.Text = "Masadaki QR kodu okutun.";
            this.lblSonuc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnSipariseBasla
            //
            this.btnSipariseBasla.BackColor = System.Drawing.Color.Moccasin;
            this.btnSipariseBasla.Enabled = false;
            this.btnSipariseBasla.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSipariseBasla.Location = new System.Drawing.Point(165, 545);
            this.btnSipariseBasla.Name = "btnSipariseBasla";
            this.btnSipariseBasla.Size = new System.Drawing.Size(230, 50);
            this.btnSipariseBasla.TabIndex = 5;
            this.btnSipariseBasla.Text = "SİPARİŞE BAŞLA";
            this.btnSipariseBasla.UseVisualStyleBackColor = false;
            this.btnSipariseBasla.Click += new System.EventHandler(this.btnSipariseBasla_Click);
            //
            // QrSiparisForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::RestoranSiparisVeSadakatSistemi.Properties.Resources._0bdca308_b8aa_4a3c_88b9_0c04193e5b0d;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(560, 620);
            this.Controls.Add(this.btnSipariseBasla);
            this.Controls.Add(this.lblSonuc);
            this.Controls.Add(this.picQr);
            this.Controls.Add(this.btnQrSec);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.lblBaslik);
            this.Name = "QrSiparisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QR ile Sipariş";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.QrSiparisForm_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Button btnQrSec;
        private System.Windows.Forms.PictureBox picQr;
        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.Button btnSipariseBasla;
    }
}
