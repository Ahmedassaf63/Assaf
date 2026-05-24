using System;

namespace kutulamaOrnegi
{
    class Program
    {
        static void Main(string[] args)
        {
           
            int sayi = 123;
            object kutu = null;

           
            kutu = sayi;
            Console.WriteLine("Kutulama yapıldı. Object içindeki değer: " + kutu);

          
            int yeniSayi = (int)kutu;
            Console.WriteLine("Unboxing yapıldı. Yeni sayı: " + yeniSayi);

            
            object nesne = "Merhaba Dünya"; 

           
            if (nesne is string)
            {
                Console.WriteLine("Nesne bir string türündedir.");
            }

           
            string metin = nesne as string;
            if (metin != null)
            {
                Console.WriteLine("Dönüşüm başarılı: " + metin);
            }

            Console.ReadKey();
        }
    }
}