using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ndp_Odev_1_2025
{
    class Yiyecek
    {
        public string adi;
        public string cins;
        public double fiyat;
        public double kdvOrani;
        public Yiyecek() //kurucu metot
        {
            adi = "";
            cins = "";
            fiyat = 0;
            kdvOrani = 0;
        }
        public Yiyecek(string adi, string cinsi, double fiyati, double kdv) //kurucu metot
        {
            this.adi = adi;
            cins = cinsi;
            fiyat = fiyati;
            kdvOrani = kdv;
        }
        public virtual string Yazdir()
        {
            String data = String.Format("{0,-10} {1,-10} {2,10} {3, 3} ",
                adi, cins, fiyat, kdvOrani);
            return data;
        }
    }

}
