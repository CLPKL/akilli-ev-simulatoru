using AkilliEvSimulatoru.Hafta2;
using AkilliEvSimulatoru.Hafta3;

namespace AkilliEvSimulatoru.Hafta4;

public class EveGelisSenaryosu : IOtomasyonSenaryosu
{
    public string Ad => "Eve Geliş";
    public string Aciklama => "Güvenlik sistemini kapatır, lambaları açar ve klimaları 22 dereceye ayarlar.";

    public void Calistir(CihazYoneticisi yonetici, DosyaKayitServisi kayitServisi)
    {
        foreach (Cihaz cihaz in yonetici.CihazlariListele())
        {
            if (cihaz is GuvenlikSistemi)
            {
                if (yonetici.CihazKapat(cihaz.Kimlik, out string mesaj))
                {
                    kayitServisi.KayitEkle("cihaz kapatma", mesaj);
                }
            }
            else if (cihaz is Lamba)
            {
                if (yonetici.CihazAc(cihaz.Kimlik, out string mesaj))
                {
                    kayitServisi.KayitEkle("cihaz açma", mesaj);
                }
            }
            else if (cihaz is Klima)
            {
                if (yonetici.CihazAc(cihaz.Kimlik, out string acMesaj))
                {
                    kayitServisi.KayitEkle("cihaz açma", acMesaj);
                }

                if (yonetici.CihazAyarla(cihaz.Kimlik, 22, out string ayarlaMesaj))
                {
                    kayitServisi.KayitEkle("cihaz ayarlama", ayarlaMesaj);
                }
            }
        }
    }
}