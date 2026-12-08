using AkilliEvSimulatoru.Hafta2;

namespace AkilliEvSimulatoru.Hafta3;

public class CihazYoneticisi
{
    private readonly List<Cihaz> _cihazlar = new();
    private readonly IBildirimServisi _bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
    }

    public IReadOnlyList<Cihaz> CihazlariListele()
    {
        return _cihazlar.AsReadOnly();
    }

    public Cihaz? CihazBul(string kimlik)
    {
        if (string.IsNullOrWhiteSpace(kimlik))
        {
            return null;
        }

        string arananKimlik = kimlik.Trim();
        return _cihazlar.FirstOrDefault(c => c.Kimlik.Equals(arananKimlik, StringComparison.OrdinalIgnoreCase));
    }

    public bool CihazEkle(Cihaz yeniCihaz, out string durumMesaji)
    {
        if (yeniCihaz == null)
        {
            durumMesaji = "Hata: Geçersiz cihaz nesnesi.";
            return false;
        }

        string temizKimlik = yeniCihaz.Kimlik.Trim();
        if (string.IsNullOrWhiteSpace(temizKimlik))
        {
            durumMesaji = "Hata: Kimlik boş bırakılamaz.";
            return false;
        }

        if (CihazBul(temizKimlik) != null)
        {
            durumMesaji = $"Hata: '{temizKimlik}' kimliğine sahip bir cihaz zaten mevcut!";
            return false;
        }

        _cihazlar.Add(yeniCihaz);
        durumMesaji = "Cihaz başarıyla eklendi.";
        _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} eklendi.");
        return true;
    }

    public bool CihazAc(string kimlik, out string durumMesaji)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            durumMesaji = $"Hata: '{kimlik}' kimliğine sahip bir cihaz bulunamadı.";
            return false;
        }

        cihaz.Ac();
        durumMesaji = $"'{cihaz.Ad}' açıldı.";
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} acildi.");
        return true;
    }

    public bool CihazKapat(string kimlik, out string durumMesaji)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            durumMesaji = $"Hata: '{kimlik}' kimliğine sahip bir cihaz bulunamadı.";
            return false;
        }

        cihaz.Kapat();
        durumMesaji = $"'{cihaz.Ad}' kapatıldı.";
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatildi.");
        return true;
    }

    public bool CihazAyarla(string kimlik, int yeniDeger, out string durumMesaji)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            durumMesaji = $"Hata: '{kimlik}' kimliğine sahip bir cihaz bulunamadı.";
            return false;
        }

        if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
        {
            durumMesaji = $"'{cihaz.Ad}' (Güvenlik Sistemi) ayarlanabilir bir cihaz değildir.";
            return false;
        }

        if (!cihaz.AcikMi)
        {
            durumMesaji = $"Hata: '{cihaz.Ad}' şu an kapalı. Ayar yapabilmek için önce cihazı açın.";
            return false;
        }

        if (!ayarlanabilirCihaz.DegerAyarla(yeniDeger))
        {
            durumMesaji = "Hata: Değer geçerli aralıkta değil. Mevcut değer değiştirilmedi.";
            return false;
        }

        durumMesaji = $"'{cihaz.Ad}' için yeni değer ayarlandı. ({cihaz.DurumDetayi()})";

        string bildirimMetni = cihaz is Klima
            ? $"{cihaz.Ad} {yeniDeger} dereceye ayarlandi."
            : $"{cihaz.Ad} %{yeniDeger} parlakliga ayarlandi.";

        _bildirimServisi.BildirimGonder(bildirimMetni);
        return true;
    }
}