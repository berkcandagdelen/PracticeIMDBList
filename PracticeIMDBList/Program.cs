using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

class Film
{
    public string Ad { get; set; } = "";
    public double Imdb { get; set; }
}

class Program
{
    static void Main()
    {
        // Nokta veya virgül fark etmesin diye:
        var tr = new CultureInfo("tr-TR");
        CultureInfo.CurrentCulture = tr;
        CultureInfo.CurrentUICulture = tr;

        List<Film> filmler = new List<Film>();

        Console.WriteLine("=== IMDb Film Listesi ===\n");

        // Ekleme döngüsü
        while (true)
        {
            string ad = MetinOku("Film adı: ");
            double imdb = PuanOku("IMDb puanı (0–10): ", min: 0, max: 10);

            filmler.Add(new Film { Ad = ad, Imdb = imdb });

            if (!EvetMi("Yeni bir film eklemek ister misiniz? (E/H): "))
                break;

            Console.WriteLine();
        }

        Console.WriteLine("\n=== ÇIKTILAR ===");

        // 1) Bütün filmler
        Console.WriteLine("\n1) Bütün Filmler");
        YazdirTablo(filmler);

        // 2) IMDb puanı 4 ile 9 arasında olan filmler (her iki sınır dahil)
        Console.WriteLine("\n2) IMDb puanı 4–9 arası olanlar");
        var aralik49 = filmler.Where(f => f.Imdb >= 4.0 && f.Imdb <= 9.0).ToList();
        YazdirTablo(aralik49);

        // 3) Adı 'A' ile başlayan filmler
        Console.WriteLine("\n3) 'A' ile başlayanlar");
        var aIleBaslayan = filmler
            .Where(f => f.Ad.StartsWith("A", true, tr))
            .ToList();
        YazdirTablo(aIleBaslayan);

        Console.WriteLine("\nBitti. Çıkmak için bir tuşa basın...");
        Console.ReadKey();
    }

    // --- Yardımcılar ---

    static string MetinOku(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string? girdi = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(girdi))
                return girdi.Trim();

            Console.WriteLine("Hata: Boş geçilemez.");
        }
    }

    static double PuanOku(string mesaj, double min, double max)
    {
        while (true)
        {
            Console.Write(mesaj);
            string? girdi = Console.ReadLine();
            if (double.TryParse(girdi, NumberStyles.Float, CultureInfo.CurrentCulture, out double deger)
                && deger >= min && deger <= max)
                return deger;

            Console.WriteLine($"Hata: {min}–{max} arasında sayı girin. (Virgül veya nokta kullanabilirsiniz.)");
        }
    }

    static bool EvetMi(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string? c = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(c)) continue;

            c = c.Trim().ToLower();
            if (c is "e" or "evet") return true;
            if (c is "h" or "hayir" or "hayır") return false;

            Console.WriteLine("Lütfen 'E' veya 'H' girin.");
        }
    }

    static void YazdirTablo(List<Film> liste)
    {
        if (liste.Count == 0)
        {
            Console.WriteLine("(Kayıt yok)");
            return;
        }

        Console.WriteLine($"{Pad("Film Adı", 35)} | IMDb");
        Console.WriteLine(new string('-', 35) + "-+------");

        foreach (var f in liste)
        {
            Console.WriteLine($"{Pad(f.Ad, 35)} | {f.Imdb:0.0}");
        }
    }

    static string Pad(string text, int width)
        => (text ?? "").Length >= width ? text.Substring(0, width) : text.PadRight(width);
}
