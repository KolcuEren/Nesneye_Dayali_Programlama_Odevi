namespace Ndp_Odev_1_2025
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            yiyecekSec = new Label();
            yiyecek_sec_combo_box = new ComboBox();
            adi = new Label();
            adi_text_box = new TextBox();
            cinsi = new Label();
            cinsi_text_box = new TextBox();
            kalori = new Label();
            kdv_orani = new Label();
            fiyati = new Label();
            fiyati_text_box = new TextBox();
            kdv_text_box = new TextBox();
            kalori_text_box = new TextBox();
            siparis_menusu = new Label();
            tutar_text_box = new TextBox();
            ekleme_button = new Button();
            listBox1 = new ListBox();
            sil_button = new Button();
            SuspendLayout();
            // 
            // yiyecekSec
            // 
            yiyecekSec.AutoSize = true;
            yiyecekSec.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            yiyecekSec.Location = new Point(45, 30);
            yiyecekSec.Name = "yiyecekSec";
            yiyecekSec.Size = new Size(96, 23);
            yiyecekSec.TabIndex = 0;
            yiyecekSec.Text = "Yiyecek Seç";
            // 
            // yiyecek_sec_combo_box
            // 
            yiyecek_sec_combo_box.FormattingEnabled = true;
            yiyecek_sec_combo_box.Location = new Point(170, 30);
            yiyecek_sec_combo_box.Name = "yiyecek_sec_combo_box";
            yiyecek_sec_combo_box.Size = new Size(151, 28);
            yiyecek_sec_combo_box.TabIndex = 1;
            // 
            // adi
            // 
            adi.AutoSize = true;
            adi.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            adi.Location = new Point(45, 100);
            adi.Name = "adi";
            adi.Size = new Size(35, 23);
            adi.TabIndex = 2;
            adi.Text = "Adı";
            // 
            // adi_text_box
            // 
            adi_text_box.Location = new Point(170, 100);
            adi_text_box.Name = "adi_text_box";
            adi_text_box.Size = new Size(151, 27);
            adi_text_box.TabIndex = 3;
            adi_text_box.KeyPress += HarfKontrol;
            // 
            // cinsi
            // 
            cinsi.AutoSize = true;
            cinsi.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cinsi.Location = new Point(45, 150);
            cinsi.Name = "cinsi";
            cinsi.Size = new Size(46, 23);
            cinsi.TabIndex = 4;
            cinsi.Text = "Cinsi";
            // 
            // cinsi_text_box
            // 
            cinsi_text_box.Location = new Point(170, 150);
            cinsi_text_box.Name = "cinsi_text_box";
            cinsi_text_box.Size = new Size(151, 27);
            cinsi_text_box.TabIndex = 5;
            cinsi_text_box.KeyPress += HarfKontrol;
            // 
            // kalori
            // 
            kalori.AutoSize = true;
            kalori.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            kalori.Location = new Point(45, 300);
            kalori.Name = "kalori";
            kalori.Size = new Size(53, 23);
            kalori.TabIndex = 6;
            kalori.Text = "Kalori";
            // 
            // kdv_orani
            // 
            kdv_orani.AutoSize = true;
            kdv_orani.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            kdv_orani.Location = new Point(45, 250);
            kdv_orani.Name = "kdv_orani";
            kdv_orani.Size = new Size(90, 23);
            kdv_orani.TabIndex = 7;
            kdv_orani.Text = "KDV Oranı";
            // 
            // fiyati
            // 
            fiyati.AutoSize = true;
            fiyati.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            fiyati.Location = new Point(45, 200);
            fiyati.Name = "fiyati";
            fiyati.Size = new Size(49, 23);
            fiyati.TabIndex = 8;
            fiyati.Text = "Fiyatı";
            // 
            // fiyati_text_box
            // 
            fiyati_text_box.Location = new Point(170, 200);
            fiyati_text_box.Name = "fiyati_text_box";
            fiyati_text_box.Size = new Size(151, 27);
            fiyati_text_box.TabIndex = 9;
            fiyati_text_box.KeyPress += SayiKontrol;
            // 
            // kdv_text_box
            // 
            kdv_text_box.Location = new Point(170, 250);
            kdv_text_box.Name = "kdv_text_box";
            kdv_text_box.Size = new Size(151, 27);
            kdv_text_box.TabIndex = 10;
            kdv_text_box.KeyPress += SayiKontrol;
            // 
            // kalori_text_box
            // 
            kalori_text_box.Location = new Point(170, 300);
            kalori_text_box.Name = "kalori_text_box";
            kalori_text_box.Size = new Size(151, 27);
            kalori_text_box.TabIndex = 11;
            kalori_text_box.TextChanged += kalori_text_box_TextChanged;
            kalori_text_box.KeyPress += SayiKontrol;
            // 
            // siparis_menusu
            // 
            siparis_menusu.AutoSize = true;
            siparis_menusu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            siparis_menusu.Location = new Point(438, 35);
            siparis_menusu.Name = "siparis_menusu";
            siparis_menusu.Size = new Size(131, 23);
            siparis_menusu.TabIndex = 12;
            siparis_menusu.Text = "Sipariş Menüsü";
            // 
            // tutar_text_box
            // 
            tutar_text_box.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            tutar_text_box.Location = new Point(438, 300);
            tutar_text_box.Name = "tutar_text_box";
            tutar_text_box.ReadOnly = true;
            tutar_text_box.Size = new Size(322, 30);
            tutar_text_box.TabIndex = 14;
            tutar_text_box.Text = "Tutar: 0 TL";
            // 
            // ekleme_button
            // 
            ekleme_button.Location = new Point(192, 362);
            ekleme_button.Name = "ekleme_button";
            ekleme_button.Size = new Size(129, 59);
            ekleme_button.TabIndex = 15;
            ekleme_button.Text = "Ekleme Yap";
            ekleme_button.UseVisualStyleBackColor = true;
            ekleme_button.Click += ekleme_button_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Items.AddRange(new object[] { " " });
            listBox1.Location = new Point(438, 61);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(322, 224);
            listBox1.TabIndex = 17;
            // 
            // sil_button
            // 
            sil_button.Location = new Point(438, 362);
            sil_button.Name = "sil_button";
            sil_button.Size = new Size(129, 59);
            sil_button.TabIndex = 18;
            sil_button.Text = "Sil";
            sil_button.UseVisualStyleBackColor = true;
            sil_button.Click += sil_button_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(sil_button);
            Controls.Add(listBox1);
            Controls.Add(ekleme_button);
            Controls.Add(tutar_text_box);
            Controls.Add(siparis_menusu);
            Controls.Add(kalori_text_box);
            Controls.Add(kdv_text_box);
            Controls.Add(fiyati_text_box);
            Controls.Add(fiyati);
            Controls.Add(kdv_orani);
            Controls.Add(kalori);
            Controls.Add(cinsi_text_box);
            Controls.Add(cinsi);
            Controls.Add(adi_text_box);
            Controls.Add(adi);
            Controls.Add(yiyecek_sec_combo_box);
            Controls.Add(yiyecekSec);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label yiyecekSec;
        private ComboBox yiyecek_sec_combo_box;
        private Label adi;
        private TextBox adi_text_box;
        private Label cinsi;
        private TextBox cinsi_text_box;
        private Label kalori;
        private Label kdv_orani;
        private Label fiyati;
        private TextBox fiyati_text_box;
        private TextBox kdv_text_box;
        private TextBox kalori_text_box;
        private Label siparis_menusu;
        private TextBox tutar_text_box;
        private Button ekleme_button;
        private ListBox listBox1;
        private Button sil_button;
    }
}
