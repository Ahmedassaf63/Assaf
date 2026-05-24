using System;
using System.Collections.Generic;

namespace urunlistesi
{
    
    public class Urun
    {
        public string Ad { get; set; } = ""; 
        public decimal Fiyat { get; set; }
    }

    public class UrunEklendiEventArgs : EventArgs
    {
        public decimal YeniToplam { get; set; }
    }

    public class Sepet
    {
        private List<Urun> urunler = new List<Urun>();
        public event EventHandler<UrunEklendiEventArgs>? UrunEklendi; 

        public void UrunEkle(string ad, decimal fiyat)
        {
            var yeniUrun = new Urun { Ad = ad, Fiyat = fiyat };
            urunler.Add(yeniUrun);

            decimal toplam = 0;
            foreach (var u in urunler) toplam += u.Fiyat;

            UrunEklendi?.Invoke(this, new UrunEklendiEventArgs { YeniToplam = toplam });
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Sepet sepetim = new Sepet();

            sepetim.UrunEklendi += (sender, e) => {
                Console.WriteLine($"\n>>> Ürün eklendi. Güncel Toplam Tutar: {e.YeniToplam} TL\n");
            };

            while (true)
            {
                Console.Write("Ürün adı girin (çıkış için 'q'): ");
                string? ad = Console.ReadLine();
                if (ad == null || ad.ToLower() == "q") break;

                Console.Write("Ürün fiyatı girin: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal fiyat))
                {
                    sepetim.UrunEkle(ad, fiyat);
                }
            }
        }
    }
}