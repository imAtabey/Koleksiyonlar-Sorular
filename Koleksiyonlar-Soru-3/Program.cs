using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Lütfen bir cümle giriniz: ");
        string cumle = Console.ReadLine().ToLower(); // Harf karşılaştırmaları için küçültüyoruz

        // Türkçedeki sesli harfler
        List<char> sesliHarfler = new List<char> { 'a', 'e', 'ı', 'i', 'o', 'ö', 'u', 'ü' };

        // Cümlede bulunan sesli harfleri tutacak liste
        List<char> bulunanSesliler = new List<char>();

        // Her harfi kontrol et
        foreach (char harf in cumle)
        {
            if (sesliHarfler.Contains(harf))
            {
                bulunanSesliler.Add(harf);
            }
        }

        // Sıralama
        bulunanSesliler.Sort();

        // Sonuçları yazdır
        Console.WriteLine("\n--- Cümledeki Sesli Harfler (Sıralı) ---");
        foreach (char sesli in bulunanSesliler)
        {
            Console.Write(sesli + " ");
        }

        Console.WriteLine(); // Yeni satır
    }
}
