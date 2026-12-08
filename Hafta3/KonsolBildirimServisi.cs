namespace AkilliEvSimulatoru.Hafta3;

public class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"[Bildirim] {mesaj}");
    }
}