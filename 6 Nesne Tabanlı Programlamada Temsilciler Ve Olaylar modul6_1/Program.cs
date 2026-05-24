using System;

namespace SinifOrnegi
{
    
    class Bisiklet
    {
        public int vites;
        public int hiz;

        public void VitesDegistir(int yeniVites)
        {
            vites = yeniVites;
        }

        public void Hizlan(int artis)
        {
            hiz += artis;
        }

        public void FrenYap(int azalis)
        {
            hiz -= azalis;
        }

        public void BilgileriYaz()
        {
            Console.WriteLine("Vites: " + vites + ", Hız: " + hiz);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
           
            Bisiklet bisiklet1 = new Bisiklet();
            Bisiklet bisiklet2 = new Bisiklet();

            
            bisiklet1.VitesDegistir(2);
            bisiklet1.Hizlan(10);

            bisiklet2.VitesDegistir(4);
            bisiklet2.Hizlan(25);
            bisiklet2.FrenYap(5);

            // Bilgileri ekrana yazdırıyoruz
            Console.Write("Bisiklet 1 Bilgileri: ");
            bisiklet1.BilgileriYaz();

            Console.Write("Bisiklet 2 Bilgileri: ");
            bisiklet2.BilgileriYaz();

            Console.ReadKey();
        }
    }
}