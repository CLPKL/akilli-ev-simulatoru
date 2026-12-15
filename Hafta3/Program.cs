using AkilliEvSimulatoru.Hafta2;

namespace AkilliEvSimulatoru.Hafta3;

class Program
{
    /*
    static void Main(string[] args)
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

        yonetici.CihazEkle(new Lamba("1", "Salon Lambasi"), out _);
        yonetici.CihazEkle(new Klima("2", "Salon Klimasi"), out _);
        yonetici.CihazEkle(new GuvenlikSistemi("3", "Guvenlik Sistemi"), out _);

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
                    CihazlariListeleMenusu(yonetici);
                    break;

                case "2":
                    CihazEkleMenusu(yonetici);
                    break;

                case "3":
                    CihazDurumMenusu(yonetici, ac: true);
                    break;

                case "4":
                    CihazDurumMenusu(yonetici, ac: false);
                    break;

                case "5":
                    CihazAyarlaMenusu(yonetici);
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

    static void CihazlariListeleMenusu(CihazYoneticisi yonetici)
    {
        IReadOnlyList<Cihaz> cihazlar = yonetici.CihazlariListele();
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

    static void CihazEkleMenusu(CihazYoneticisi yonetici)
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

        yonetici.CihazEkle(yeniCihaz, out string mesaj);
        Console.WriteLine(mesaj);
    }

    static void CihazDurumMenusu(CihazYoneticisi yonetici, bool ac)
    {
        if (yonetici.CihazlariListele().Count == 0)
        {
            Console.WriteLine("İşlem yapılabilecek kayıtlı cihaz bulunamadı.");
            return;
        }

        CihazlariListeleMenusu(yonetici);
        Console.Write("İşlem yapılacak Cihaz Kimliği (Geri dönmek için G): ");
        string kimlik = (Console.ReadLine() ?? "").Trim();

        if (kimlik.Equals("G", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("İptal");
            return;
        }

        _ = ac
            ? yonetici.CihazAc(kimlik, out string mesaj)
            : yonetici.CihazKapat(kimlik, out mesaj);

        Console.WriteLine(mesaj);
    }

    static void CihazAyarlaMenusu(CihazYoneticisi yonetici)
    {
        if (yonetici.CihazlariListele().Count == 0)
        {
            Console.WriteLine("Ayarlanabilecek kayıtlı cihaz bulunamadı.");
            return;
        }

        CihazlariListeleMenusu(yonetici);
        Console.Write("Ayarlanacak Cihaz Kimliği (Geri dönmek için G): ");
        string kimlik = (Console.ReadLine() ?? "").Trim();

        if (kimlik.Equals("G", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("İptal");
            return;
        }

        Cihaz? cihaz = yonetici.CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine($"Hata: '{kimlik}' kimliğine sahip bir cihaz bulunamadı.");
            return;
        }

        if (cihaz is GuvenlikSistemi || cihaz is not IAyarlanabilir)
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

        yonetici.CihazAyarla(kimlik, yeniDeger, out string mesaj);
        Console.WriteLine(mesaj);
    }
    */
}