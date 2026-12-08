namespace AkilliEvSimulatoru.Hafta2;
/*

class Program
{
    static void Main(string[] args)
    {
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Lamba("1", "Salon Lambası"),
            new Klima("2", "Salon Kliması"),
            new GuvenlikSistemi("3", "Ana Güvenlik Paneli")
        };

        bool devam = true;

        while (devam)
        {
            Console.WriteLine("\n=== AKILLI EV MENÜSÜ ===");
            Console.WriteLine("1 - Cihazları Listele");
            Console.WriteLine("2 - Yeni Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Aç");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçim: ");

            string? secim = Console.ReadLine()?.Trim();

            switch (secim)
            {
                case "1":
                    CihazlariListele(cihazlar);
                    break;

                case "2":
                    CihazEkle(cihazlar);
                    break;

                case "3":
                    CihazDurumDegistir(cihazlar, ac: true);
                    break;

                case "4":
                    CihazDurumDegistir(cihazlar, ac: false);
                    break;

                case "5":
                    CihazAyarlaMenu(cihazlar);
                    break;

                case "0":
                    devam = false;
                    break;

                default:
                    Console.WriteLine("Hata: Geçersiz menü seçimi.");
                    break;
            }
        }
    }

    static void CihazlariListele(List<Cihaz> cihazlar)
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Listelenecek cihaz bulunamadı.");
            return;
        }

        Console.WriteLine("\n--- Kayıtlı Cihazlar ---");
        foreach (Cihaz cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
        }
    }

    static void CihazEkle(List<Cihaz> cihazlar)
    {
        Console.WriteLine("\n--- Yeni Cihaz Ekle ---");
        Console.WriteLine("1 - Lamba");
        Console.WriteLine("2 - Klima");
        Console.WriteLine("3 - GuvenlikSistemi");
        Console.WriteLine("G - İptal");
        Console.Write("Tür seçimi: ");
        string? turSecim = Console.ReadLine()?.Trim();

        if (string.Equals(turSecim, "G", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("İptal");
            return;
        }

        if (turSecim is not ("1" or "2" or "3"))
        {
            Console.WriteLine("Hata: Geçersiz cihaz türü.");
            return;
        }

        Console.Write("Cihaz Kimliği (İptal için G): ");
        string kimlik = (Console.ReadLine() ?? "").Trim();

        if (kimlik.Equals("G", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("İptal");
            return;
        }

        if (string.IsNullOrWhiteSpace(kimlik))
        {
            Console.WriteLine("Hata: Kimlik boş bırakılamaz.");
            return;
        }

        bool ayniKimlikVarMi = cihazlar.Any(c => c.Kimlik.Equals(kimlik, StringComparison.OrdinalIgnoreCase));
        if (ayniKimlikVarMi)
        {
            Console.WriteLine($"Hata: '{kimlik}' kimliğine sahip bir cihaz zaten mevcut!");
            return;
        }

        Console.Write("Cihaz Adı (İptal için G): ");
        string ad = (Console.ReadLine() ?? "").Trim();

        if (ad.Equals("G", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("İptal");
            return;
        }

        Cihaz yeniCihaz = turSecim switch
        {
            "1" => new Lamba(kimlik, ad),
            "2" => new Klima(kimlik, ad),
            "3" => new GuvenlikSistemi(kimlik, ad),
            _ => throw new InvalidOperationException()
        };

        cihazlar.Add(yeniCihaz);
        Console.WriteLine("Cihaz başarıyla eklendi.");
    }

    static void CihazDurumDegistir(List<Cihaz> cihazlar, bool ac)
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("İşlem yapılabilecek kayıtlı cihaz bulunamadı.");
            return;
        }

        CihazlariListele(cihazlar);
        Console.Write("İşlem yapılacak Cihaz Kimliği (Geri dönmek için G): ");
        string kimlik = (Console.ReadLine() ?? "").Trim();

        if (kimlik.Equals("G", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("İptal");
            return;
        }

        Cihaz? cihaz = cihazlar.FirstOrDefault(c => c.Kimlik.Equals(kimlik, StringComparison.OrdinalIgnoreCase));

        if (cihaz == null)
        {
            Console.WriteLine($"Hata: '{kimlik}' kimliğine sahip bir cihaz bulunamadı.");
            return;
        }

        if (ac)
        {
            cihaz.Ac();
            Console.WriteLine($"'{cihaz.Ad}' açıldı.");
        }
        else
        {
            cihaz.Kapat();
            Console.WriteLine($"'{cihaz.Ad}' kapatıldı.");
        }
    }

    static void CihazAyarlaMenu(List<Cihaz> cihazlar)
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Ayarlanabilecek kayıtlı cihaz bulunamadı.");
            return;
        }

        CihazlariListele(cihazlar);
        Console.Write("Ayarlanacak Cihaz Kimliği (Geri dönmek için G): ");
        string kimlik = (Console.ReadLine() ?? "").Trim();

        if (kimlik.Equals("G", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("İptal");
            return;
        }

        Cihaz? cihaz = cihazlar.FirstOrDefault(c => c.Kimlik.Equals(kimlik, StringComparison.OrdinalIgnoreCase));

        if (cihaz == null)
        {
            Console.WriteLine($"Hata: '{kimlik}' kimliğine sahip bir cihaz bulunamadı.");
            return;
        }

        if (cihaz is GuvenlikSistemi || cihaz is not IAyarlanabilir ayarlanabilirCihaz)
        {
            Console.WriteLine($"'{cihaz.Ad}' (Güvenlik Sistemi) ayarlanabilir bir cihaz değildir.");
            return;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"Hata: '{cihaz.Ad}' şu an kapalı. Ayar yapabilmek için önce cihazı açın.");
            return;
        }

        string istem = cihaz is Lamba
            ? "Yeni parlaklık değerini girin (1-100, iptal için G): "
            : "Yeni hedef sıcaklığı girin (16-30, iptal için G): ";

        Console.Write(istem);
        string? giris = Console.ReadLine()?.Trim();

        if (string.Equals(giris, "G", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("İptal");
            return;
        }

        if (!int.TryParse(giris, out int yeniDeger))
        {
            Console.WriteLine("Hata: Geçersiz sayı girişi. Mevcut değer değiştirilmedi.");
            return;
        }

        if (ayarlanabilirCihaz.DegerAyarla(yeniDeger))
        {
            Console.WriteLine($"'{cihaz.Ad}' için yeni değer ayarlandı. ({cihaz.DurumDetayi()})");
        }
        else
        {
            Console.WriteLine("Hata: Değer geçerli aralıkta değil. Mevcut değer değiştirilmedi.");
        }
    }
}
*/