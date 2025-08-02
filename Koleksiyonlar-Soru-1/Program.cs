using System;
using System.Collections;
using System.Linq;

class Program
{
    static void Main()
    {
        ArrayList asalSayilar = new ArrayList();
        ArrayList asalOlmayanSayilar = new ArrayList();

        int sayac = 0;

        while (sayac < 20)
        {
            Console.Write($"Lütfen {sayac + 1}. pozitif sayıyı giriniz: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int sayi))
            {
                if (sayi <= 0)
                {
                    Console.WriteLine("Sadece pozitif tam sayılar girebilirsiniz!");
                    continue;
                }

                if (AsalMi(sayi))
                    asalSayilar.Add(sayi);
                else
                    asalOlmayanSayilar.Add(sayi);

                sayac++;
            }
            else
            {
                Console.WriteLine("Geçersiz giriş! Lütfen sadece sayısal bir değer giriniz.");
            }
        }

        // Büyükten küçüğe sıralama
        asalSayilar.Sort();
        asalSayilar.Reverse();

        asalOlmayanSayilar.Sort();
        asalOlmayanSayilar.Reverse();

        // Sonuçların yazdırılması
        Console.WriteLine("\n--- ASAL SAYILAR ---");
        YazdirVeOrtalamaHesapla(asalSayilar);

        Console.WriteLine("\n--- ASAL OLMAYAN SAYILAR ---");
        YazdirVeOrtalamaHesapla(asalOlmayanSayilar);
    }

    static bool AsalMi(int sayi)
    {
        if (sayi < 2) return false;
        for (int i = 2; i <= Math.Sqrt(sayi); i++)
        {
            if (sayi % i == 0) return false;
        }
        return true;
    }

    static void YazdirVeOrtalamaHesapla(ArrayList liste)
    {
        int toplam = 0;

        foreach (int sayi in liste)
        {
            Console.Write(sayi + " ");
            toplam += sayi;
        }

        Console.WriteLine($"\nEleman Sayısı: {liste.Count}");
        Console.WriteLine($"Ortalama: {(liste.Count > 0 ? (double)toplam / liste.Count : 0):F2}");
    }
}
