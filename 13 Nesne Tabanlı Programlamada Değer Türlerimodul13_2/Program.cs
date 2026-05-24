using System;

namespace TarihUygulamasi
{
   
    public struct Tarih
    {
        public int Gun;
        public int Ay;
        public int Yil;

     
        public Tarih(int gun, int ay, int yil)
        {
            Gun = gun;
            Ay = ay;
            Yil = yil;
        }

       
        public void Yazdir()
        {
            Console.WriteLine($"Tarih: {Gun}/{Ay}/{Yil}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            Tarih bugun = new Tarih(24, 5, 2026);

           
            bugun.Yazdir();

            Console.ReadLine();
        }
    }
}
