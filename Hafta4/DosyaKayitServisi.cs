namespace AkilliEvSimulatoru.Hafta4;

public class DosyaKayitServisi
{
    private readonly string _dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
    {
        _dosyaYolu = string.IsNullOrWhiteSpace(dosyaYolu) ? "islem_gecmisi.txt" : dosyaYolu;
    }

    public void KayitEkle(string islemTuru, string detay)
    {
        string satir = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{islemTuru}] {detay}{Environment.NewLine}";
        File.AppendAllText(_dosyaYolu, satir);
    }

    public string GecmisOku(out bool dosyaVarMi)
    {
        if (!File.Exists(_dosyaYolu))
        {
            dosyaVarMi = false;
            return "Henüz kayıt bulunmamaktadır.";
        }

        string icerik = File.ReadAllText(_dosyaYolu);
        if (string.IsNullOrWhiteSpace(icerik))
        {
            dosyaVarMi = false;
            return "Henüz kayıt bulunmamaktadır.";
        }

        dosyaVarMi = true;
        return icerik;
    }
}