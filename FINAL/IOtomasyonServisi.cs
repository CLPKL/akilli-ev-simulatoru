namespace FINAL;

public interface IOtomasyonSenaryosu
{
    string Ad { get; }
    string Aciklama { get; }
    void Calistir(CihazYoneticisi yonetici, DosyaKayitServisi kayitServisi);
}