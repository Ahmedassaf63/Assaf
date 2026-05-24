using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

// NOT: "Service" sınıf adını kodda, svc'de ve yapılandırma dosyasında birlikte değiştirmek için "Yeniden Düzenle" menüsündeki "Yeniden Adlandır" komutunu kullanabilirsiniz.
public class Service : IService
{
    public double KrediAylikTutar(int anaPara, int tur, int vade)
    {
        // Kredi türüne göre örnek faiz oranları (0.012 = %1.2 gibi)
        double faizOrani = 0;
        if (tur == 0) faizOrani = 0.012; // Ziraat
        else if (tur == 1) faizOrani = 0.015; // Taşıt
        else if (tur == 2) faizOrani = 0.018; // Akbank
        else if (tur == 3) faizOrani = 0.011; // Konut

        // Anüite (Aylık Taksit) Formülü:
        // Taksit = AnaPara * (faiz * (1+faiz)^vade) / ((1+faiz)^vade - 1)

        double pay = faizOrani * Math.Pow(1 + faizOrani, vade);
        double payda = Math.Pow(1 + faizOrani, vade) - 1;

        double aylikTaksit = anaPara * (pay / payda);

        return aylikTaksit;
    }
}