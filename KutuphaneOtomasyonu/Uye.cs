using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneOtomasyonu
{
    // Uye sınıfı, Kisi'den miras alır ve ICezaHesaplanabilir arayüzünü uygular.
    public class Uye : Kisi, ICezaHesaplanabilir
    {
        // Üyeye özel ekstra bir özellik
        public DateTime KayitTarihi { get; set; }

        // 1. Kisi sınıfından gelen zorunlu metodu (abstract) dolduruyoruz
        public override string KisiBilgisiGetir()
        {
            return $"Üye No: {ID} | Ad: {AdSoyad} | Tel: {Telefon}";
        }

        // 2. ICezaHesaplanabilir arayüzünden gelen zorunlu metodu dolduruyoruz
        public decimal CezaHesapla(int gecikilenGun)
        {
            decimal gunlukCezaTutari = 5.00m; // Günlük 5 TL ceza

            if (gecikilenGun > 0)
            {
                return gecikilenGun * gunlukCezaTutari;
            }
            return 0; // Gecikme yoksa ceza da yok
        }
    }
}