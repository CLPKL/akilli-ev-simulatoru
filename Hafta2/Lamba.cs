namespace AkilliEvSimulatoru.Hafta2;

public class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    public Lamba(string kimlik, string ad)
        : base(kimlik, ad, CihazTuru.Lamba)
    {
        Parlaklik = 50;
    }

    public bool DegerAyarla(int deger)
    {
        if (deger < 1 || deger > 100)
        {
            return false;
        }

        Parlaklik = deger;
        return true;
    }

    public override string DurumDetayi()
    {
        return $"Parlaklık: %{Parlaklik}";
    }
}