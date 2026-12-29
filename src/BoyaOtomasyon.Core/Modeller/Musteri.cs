namespace BoyaOtomasyon.Core.Modeller;

/// <summary>Bir müşterinin plakayla kayıtlı aracı. Aynı müşterinin birden çok aracı olabilir.</summary>
public class MusteriAraci
{
    public int Id { get; set; }
    /// <summary>Yeni müşteri için 0; var olan müşteriye araç eklerken onun kimliği.</summary>
    public int MusteriId { get; set; }
    public string AdSoyad { get; set; } = "";
    public string Telefon { get; set; } = "";
    /// <summary>Büyük harfli ve boşluksuz saklanır: 34ABC12.</summary>
    public string Plaka { get; set; } = "";
    public string Marka { get; set; } = "";
    public string Model { get; set; } = "";
    /// <summary>Bilinmiyorsa 0.</summary>
    public int Yil { get; set; }
    public string RenkKodu { get; set; } = "";
    public string Aciklama { get; set; } = "";
}