using System.Windows.Forms;
using System;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ndp_Odev_1_2025
{
    public partial class Form1 : Form
    {
        Genel_Menu m = new Genel_Menu();
        double toplamTutar = 0;
        double toplamKalori = 0;
        double istenilenTutar = 700;
        double istenilenKalori = 5000;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (yiyecek_sec_combo_box != null)
            {
                yiyecek_sec_combo_box.Items.AddRange(new string[] { "Salata", "Tatli", "Icecek", "Meyve" });
            }
            else
            {
                MessageBox.Show("ComboBox bulunamadý! Lütfen formda nesneyi doðru isimlendirdiðinizden emin olun.");
            }
        }



        private void ekleme_button_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(adi_text_box.Text) ||
               string.IsNullOrWhiteSpace(cinsi_text_box.Text) ||
               string.IsNullOrWhiteSpace(fiyati_text_box.Text) ||
               string.IsNullOrWhiteSpace(kdv_text_box.Text) ||
               string.IsNullOrWhiteSpace(kalori_text_box.Text) ||
               yiyecek_sec_combo_box.SelectedIndex == -1) 
            {
                MessageBox.Show("Lütfen tüm alanlarý doldurun!");
                return;
            }

            string adi = adi_text_box.Text;
            string cins = cinsi_text_box.Text;
            double fiyat = Convert.ToDouble(fiyati_text_box.Text);
            double kdv = Convert.ToDouble(kdv_text_box.Text);
            double kalori = Convert.ToDouble(kalori_text_box.Text);

            Yiyecek s = null;

            switch (yiyecek_sec_combo_box.Text)
            {
                case "Meyve": s = new Meyve(adi, cins, fiyat, kdv, kalori); break;
                case "Salata": s = new Salata(adi, cins, fiyat, kdv, kalori); break;
                case "Tatli": s = new Tatli(adi, cins, fiyat, kdv, kalori); break;
                case "Icecek": s = new Icecek(adi, cins, fiyat, kdv, kalori); break;
            }

            if (s != null)
            {
                m.Ekle(s);
                toplamTutar += fiyat + (fiyat * kdv / 100);
                toplamKalori += kalori;
                ListeyiGuncelle();


                if (toplamTutar >= 0 && toplamTutar <= istenilenTutar && toplamKalori >= 0 && toplamKalori <= istenilenKalori)
                {
                                        tutar_text_box.Text = $"Tutar: {toplamTutar} TL";
                    MessageBox.Show("Menü kabul edildi!\n" +
                                    $"Toplam Tutar: {toplamTutar} TL\n" +
                                    $"Toplam Kalori: {toplamKalori}");
                }
                else
                {
                    MessageBox.Show("Menü kabul edilmedi!\n" +
                                   $"Toplam Tutar Belirtilen Deðerden Düþük Olmalý {istenilenTutar} TL\n" +
                                    $"Toplam Kalori Belirtilen Deðerden Düþük Olmalý {istenilenKalori}");
                    m.Sil(m.MenuYazdir().Count - 1);
                    toplamTutar -= fiyat + (fiyat * kdv / 100);
                    toplamKalori -= kalori;
                    ListeyiGuncelle();
                }
            }
        }

        private void ListeyiGuncelle()
        {
            
            adi_text_box.Clear();
            cinsi_text_box.Clear();
            fiyati_text_box.Clear();
            kalori_text_box.Clear();
            kdv_text_box.Clear();
            listBox1.Items.Clear();
            foreach (var item in m.MenuYazdir())
            {
                listBox1.Items.Add(item.Yazdir());

            }
        }

        private void sil_button_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                int seciliIndeks = listBox1.SelectedIndex;
                Yiyecek silinecek = m.MenuYazdir()[seciliIndeks];

                toplamTutar -= silinecek.fiyat + (silinecek.fiyat * silinecek.kdvOrani / 100);
                toplamKalori -= (silinecek is Icecek ? ((Icecek)silinecek).kalori : 0);
                toplamKalori -= (silinecek is Salata ? ((Salata)silinecek).kalori : 0);
                toplamKalori -= (silinecek is Meyve ? ((Meyve)silinecek).kalori : 0);
                toplamKalori -= (silinecek is Tatli ? ((Tatli)silinecek).kalori : 0);



                m.Sil(seciliIndeks);
                ListeyiGuncelle();
                tutar_text_box.Text = $"Tutar: {toplamTutar} TL";

                if (toplamTutar >= 0 && toplamTutar <= istenilenTutar && toplamKalori >= 0 && toplamKalori <= istenilenKalori)
                {
                    MessageBox.Show("Menü kabul edildi!\n" +
                                    $"Toplam Tutar: {toplamTutar} TL\n" +
                                    $"Toplam Kalori: {toplamKalori}");
                }
                else
                {
                    MessageBox.Show("Menü kabul edilmedi!\n" +
                                   $"Toplam Tutar Belirtilen Deðerden Düþük Olmalý {istenilenTutar} TL\n" +
                                    $"Toplam Kalori Belirtilen Deðerden Düþük Olmalý {istenilenKalori}");
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediðiniz öðeyi seçin!");
            }
        }
        private void HarfKontrol(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; 
                MessageBox.Show("Bu alana sadece harf girebilirsiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        
        private void SayiKontrol(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
                MessageBox.Show("Bu alana sadece sayý girebilirsiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
