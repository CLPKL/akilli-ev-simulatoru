using AkilliEvSimulatoru.Hafta2;
using AkilliEvSimulatoru.Hafta3;

namespace AkilliEvSimulatoru.Hafta4;

public class EvdenCikisSenaryosu : IOtomasyonSenaryosu
{
    public string Ad => "Evden Çıkış";
    public string Aciklama => "Tüm lambaları ve klimaları kapatır, güvenlik sistemini açar.";

    public void Calistir(CihazYoneticisi yonetici, DosyaKayitServisi kayitServisi)
    {
        foreach (Cihaz cihaz in yonetici.CihazlariListele())
        {
            if (cihaz is Lamba or Klima)
            {
                if (yonetici.CihazKapat(cihaz.Kimlik, out string mesaj))
                {
                    kayitServisi.KayitEkle("cihaz kapatma", mesaj);
                }
            }
            else if (cihaz is GuvenlikSistemi)
            {
                if (yonetici.CihazAc(cihaz.Kimlik, out string mesaj))
                {
                    kayitServisi.KayitEkle("cihaz açma", mesaj);
                }
            }
        }
    }
}