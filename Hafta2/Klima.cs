namespace AkilliEvSimulatoru.Hafta2;

public class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }

    public Klima(string kimlik, string ad)
        : base(kimlik, ad, CihazTuru.Klima)
    {
        HedefSicaklik = 24;
    }

    public bool DegerAyarla(int deger)
    {
        if (deger < 16 || deger > 30)
        {
            return false;
        }

        HedefSicaklik = deger;
        return true;
    }

    public override string DurumDetayi()
    {
        return $"Hedef Sıcaklık: {HedefSicaklik} °C";
    }
}