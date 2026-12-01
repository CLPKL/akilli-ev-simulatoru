namespace AkilliEvSimulatoru;

public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad)
        : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
    {
    }

    public override string DurumDetayi()
    {
        return AcikMi ? "Açık" : "Kapalı";
    }
}