using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ndp_Odev_1_2025
{
    internal class Genel_Menu
    {
        private List<Yiyecek> liste = new List<Yiyecek>();
        public void Ekle(Yiyecek yiyecek)
        {
            liste.Add(yiyecek);
        }
        public void Sil(int index) 
        {
            if (index >= 0 && index < liste.Count)
            {
                liste.RemoveAt(index);
            }
        }
        public List<Yiyecek> MenuYazdir() => liste;
        public Genel_Menu() { }
    }
}
