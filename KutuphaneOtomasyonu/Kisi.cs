using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneOtomasyonu
{
    public abstract class Kisi
    {
        // Tüm kişilerde ortak olan özellikler
        public int ID { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }

        // Abstract Metot: Sadece gövdesiz şablonunu yazıyoruz.
        // Bunu miras alan her sınıf (Örn: Uye sınıfı) bu metodu kendine göre ezmek (override) zorundadır.
        public abstract string KisiBilgisiGetir();
    }
}