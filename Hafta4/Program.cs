using AkilliEvSimulatoru.Hafta2;
using AkilliEvSimulatoru.Hafta3;

namespace AkilliEvSimulatoru.Hafta4;

class Program/*
{
    static void Main(string[] args)
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);
        DosyaKayitServisi kayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");

        List<IOtomasyonSenaryosu> senaryolar = new()
        {
            new EvdenCikisSenaryosu(),
            new EveGelisSenaryosu()
        };
        SenaryoYoneticisi senaryoYoneticisi = new SenaryoYoneticisi(senaryolar, kayitServisi);

        yonetici.CihazEkle(new Lamba("1", "Salon Lambasi"), out _);
        yonetici.CihazEkle(new Klima("2", "Salon Klimasi"), out _);
        yonetici.CihazEkle(new GuvenlikSistemi("3", "Guvenlik Sistemi"), out _);

        bool devam = true;

        while (devam)
        {
            Console.WriteLine("\n=== AKILLI EV MENÜSÜ ===");
            Console.WriteLine("1 - Cihazlari Listele");
            Console.WriteLine("2 - Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Ac");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("6 - Senaryo Calistir");
            Console.WriteLine("7 - Islem Gecmisini Goster");
            Console.WriteLine("0 - Cikis");
            Console.Write("Seçim: ");

            string? secim = Console.ReadLine()?.Trim();

            switch (secim)
            {
                case "1":
                    CihazlariListeleMenusu(yonetici);
                    break;

                case "2":
                    CihazEkleMenusu(yonetici, kayitServisi);
                    break;

                case "3":
                    CihazDurumMenusu(yonetici, kayitServisi, ac: true);
                    break;

                case "4":
                    CihazDurumMenusu(yonetici, kayitServisi, ac: false);
                    break;

                case "5":
                    CihazAyarlaMenusu(yonetici, kayitServisi);
                    break;

                case "6":
                    SenaryoCalistirMenusu(senaryoYoneticisi, yonetici);
                    break;

                case "7":
                    IslemGecmisiniGosterMenusu(kayitServisi);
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

    static void CihazEkleMenusu(CihazYoneticisi yonetici, DosyaKayitServisi kayitServisi)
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

        if (yonetici.CihazEkle(yeniCihaz, out string mesaj))
        {
            kayitServisi.KayitEkle("cihaz ekleme", $"{yeniCihaz.Ad} (ID: {yeniCihaz.Kimlik}) eklendi.");
        }

        Console.WriteLine(mesaj);
    }

    static void CihazDurumMenusu(CihazYoneticisi yonetici, DosyaKayitServisi kayitServisi, bool ac)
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

        bool basarili = ac
            ? yonetici.CihazAc(kimlik, out string mesaj)
            : yonetici.CihazKapat(kimlik, out mesaj);

        if (basarili)
        {
            kayitServisi.KayitEkle(ac ? "cihaz açma" : "cihaz kapatma", mesaj);
        }

        Console.WriteLine(mesaj);
    }

    static void CihazAyarlaMenusu(CihazYoneticisi yonetici, DosyaKayitServisi kayitServisi)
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

        if (yonetici.CihazAyarla(kimlik, yeniDeger, out string mesaj))
        {
            kayitServisi.KayitEkle("cihaz ayarlama", mesaj);
        }

        Console.WriteLine(mesaj);
    }

    static void SenaryoCalistirMenusu(SenaryoYoneticisi senaryoYoneticisi, CihazYoneticisi yonetici)
    {
        IReadOnlyList<IOtomasyonSenaryosu> senaryolar = senaryoYoneticisi.SenaryolariGetir();
        if (senaryolar.Count == 0)
        {
            Console.WriteLine("Çalıştırılabilecek senaryo bulunamadı.");
            return;
        }

        Console.WriteLine("\n--- Mevcut Senaryolar ---");
        for (int i = 0; i < senaryolar.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}: {senaryolar[i].Aciklama}");
        }

        Console.Write("Çalıştırmak istediğiniz senaryo numarası (İptal için G): ");
        string? giris = Console.ReadLine()?.Trim();

        if (string.Equals(giris, "G", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("İptal");
            return;
        }

        if (!int.TryParse(giris, out int secimNo))
        {
            Console.WriteLine("Hata: Geçersiz senaryo seçimi.");
            return;
        }

        senaryoYoneticisi.SenaryoCalistir(secimNo - 1, yonetici, out string durumMesaji);
        Console.WriteLine(durumMesaji);
    }

    static void IslemGecmisiniGosterMenusu(DosyaKayitServisi kayitServisi)
    {
        Console.WriteLine("\n--- İşlem Geçmişi ---");
        string icerik = kayitServisi.GecmisOku(out _);
        Console.WriteLine(icerik);
    }
}*/