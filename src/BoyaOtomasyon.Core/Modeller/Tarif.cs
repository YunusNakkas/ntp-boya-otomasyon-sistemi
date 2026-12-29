namespace BoyaOtomasyon.Core.Modeller;

/// <summary>Bayinin kendi girdiği tarif. Satırlardaki gramlar 1 litre içindir.</summary>
public class Tarif
{
    public string Marka { get; set; } = "";
    public string Kod { get; set; } = "";
    public string Ad { get; set; } = "";
    public string BoyaMarkasi { get; set; } = "";
    public List<KarisimSatiri> Satirlar { get; set; } = new List<KarisimSatiri>();
}