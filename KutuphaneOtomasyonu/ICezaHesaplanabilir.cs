using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneOtomasyonu
{
    public interface ICezaHesaplanabilir
    {
        // Interface içinde kod yazılmaz, sadece metodun şablonu (imzası) verilir.
        // Bunu miras alan sınıf, içini doldurmak ZORUNDADIR.
        decimal CezaHesapla(int gecikilenGun);
    }
}
