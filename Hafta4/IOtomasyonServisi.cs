using AkilliEvSimulatoru.Hafta2;
using AkilliEvSimulatoru.Hafta3;

namespace AkilliEvSimulatoru.Hafta4;

public interface IOtomasyonSenaryosu
{
    string Ad { get; }
    string Aciklama { get; }
    void Calistir(CihazYoneticisi yonetici, DosyaKayitServisi kayitServisi);
}