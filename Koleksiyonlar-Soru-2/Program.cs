using System;

class Program
{
    static void Main()
    {
        int[] sayilar = new int[20];
        int girilenSayi;
        int sayac = 0;

        // 20 adet sayı girme
        while (sayac < 20)
        {
            Console.Write($"Lütfen {sayac + 1}. sayıyı giriniz: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out girilenSayi))
            {
                sayilar[sayac] = girilenSayi;
                sayac++;
            }
            else
            {
                Console.WriteLine("Geçersiz giriş! Lütfen sadece sayı giriniz.");
            }
        }

        // Sıralama
        Array.Sort(sayilar); // Küçükten büyüğe sıralar

        // En küçük 3 sayı
        int[] enKucuk3 = new int[3];
        Array.Copy(sayilar, 0, enKucuk3, 0, 3);

        // En büyük 3 sayı
        int[] enBuyuk3 = new int[3];
        Array.Copy(sayilar, sayilar.Length - 3, enBuyuk3, 0, 3);

        // Ortalamalar
        double ortKucuk = OrtalamaHesapla(enKucuk3);
        double ortBuyuk = OrtalamaHesapla(enBuyuk3);
        double ortalamaToplami = ortKucuk + ortBuyuk;

        // Sonuçları yazdır
        Console.WriteLine("\n--- Sonuçlar ---");
        Console.WriteLine("En küçük 3 sayının ortalaması: " + ortKucuk.ToString("F2"));
        Console.WriteLine("En büyük 3 sayının ortalaması: " + ortBuyuk.ToString("F2"));
        Console.WriteLine("Ortalama toplamı: " + ortalamaToplami.ToString("F2"));
    }

    // Ortalama hesaplayan fonksiyon
    static double OrtalamaHesapla(int[] dizi)
    {
        int toplam = 0;
        foreach (int sayi in dizi)
        {
            toplam += sayi;
        }
        return (double)toplam / dizi.Length;
    }
}
