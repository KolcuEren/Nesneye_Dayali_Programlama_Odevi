using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ndp_Odev_1_2025
{
    internal class Icecek : Yiyecek
    {
        public double kalori;
        public Icecek(string adi, string cinsi, double fiyati, double kdv, double kalori) : base(adi, cinsi, fiyati , kdv) 
        {
            this.kalori = kalori; 
        }
        public override string Yazdir() => base.Yazdir() + string.Format(" {0,3} İçecek", kalori);
    }
}
