using AkilliEvSimulatoru.Hafta3;

namespace AkilliEvSimulatoru.Hafta4;

public class SenaryoYoneticisi
{
    private readonly List<IOtomasyonSenaryosu> _senaryolar;
    private readonly DosyaKayitServisi _kayitServisi;

    public SenaryoYoneticisi(IEnumerable<IOtomasyonSenaryosu> senaryolar, DosyaKayitServisi kayitServisi)
    {
        _senaryolar = senaryolar?.ToList() ?? throw new ArgumentNullException(nameof(senaryolar));
        _kayitServisi = kayitServisi ?? throw new ArgumentNullException(nameof(kayitServisi));
    }

    public IReadOnlyList<IOtomasyonSenaryosu> SenaryolariGetir()
    {
        return _senaryolar.AsReadOnly();
    }

    public bool SenaryoCalistir(int indeks, CihazYoneticisi yonetici, out string durumMesaji)
    {
        if (indeks < 0 || indeks >= _senaryolar.Count)
        {
            durumMesaji = "Hata: Geçersiz senaryo seçimi.";
            return false;
        }

        IOtomasyonSenaryosu secilenSenaryo = _senaryolar[indeks];
        _kayitServisi.KayitEkle("senaryo çalıştırma", $"'{secilenSenaryo.Ad}' senaryosu başlatıldı.");
        secilenSenaryo.Calistir(yonetici, _kayitServisi);
        _kayitServisi.KayitEkle("senaryo çalıştırma", $"'{secilenSenaryo.Ad}' senaryosu tamamlandı.");
        durumMesaji = $"'{secilenSenaryo.Ad}' senaryosu başarıyla uygulandı.";
        return true;
    }
}