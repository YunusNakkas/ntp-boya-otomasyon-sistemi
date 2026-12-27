namespace BoyaOtomasyon.Core.Modeller;

/// <summary>
/// Yapılmış bir hesabın o anki hali. Katalog sonradan değişse de aynı kalması için
/// kimlik yerine adları ve gramları saklar.
/// </summary>
public class HesapKaydi
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; }
    public string Marka { get; set; } = "";
    public string Model { get; set; } = "";
    public int Yil { get; set; }
    public string RenkKodu { get; set; } = "";
    public string RenkAdi { get; set; } = "";
    public string BoyaMarkasi { get; set; } = "";
    public decimal Litre { get; set; }
    public decimal ToplamGram { get; set; }

    public string Arac
    {
        get { return Marka + " " + Model + " " + Yil; }
    }

    public string Renk
    {
        get { return RenkKodu + " - " + RenkAdi; }
    }
}