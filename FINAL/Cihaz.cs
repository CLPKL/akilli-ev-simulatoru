namespace FINAL;

public abstract class Cihaz
{
    public string Kimlik { get; }
    public string Ad { get; }
    public CihazTuru Tur { get; }
    public bool AcikMi { get; protected set; }

    protected Cihaz(string kimlik, string ad, CihazTuru tur)
    {
        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
        AcikMi = false;
    }

    public virtual void Ac()
    {
        AcikMi = true;
    }

    public virtual void Kapat()
    {
        AcikMi = false;
    }

    public abstract string DurumDetayi();

    public virtual void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.WriteLine($"[{Kimlik}] {Ad} ({Tur}) - Durum: {durum} | {DurumDetayi()}");
    }
}