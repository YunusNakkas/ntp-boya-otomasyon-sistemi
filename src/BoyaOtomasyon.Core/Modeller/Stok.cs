namespace BoyaOtomasyon.Core.Modeller;

/// <summary>Bir boya ürününün stoku ve fiyatı.</summary>
public class StokKalemi
{
    public string BoyaMarkasi { get; set; } = "";
    public string UrunNumarasi { get; set; } = "";
    public string UrunAdi { get; set; } = "";
    public decimal Gram { get; set; }
    /// <summary>KDV hariç alış fiyatı, TL.</summary>
    public decimal KiloFiyati { get; set; }
    /// <summary>Stok bu miktara inince uyarılır; 0 ise uyarı yoktur.</summary>
    public decimal UyariGram { get; set; }

    /// <summary>Katalogda olmayan, kullanıcının eklediği boya.</summary>
    public bool KendiUrunu { get; set; }

    public string Baslik
    {
        get { return UrunNumarasi + " - " + UrunAdi; }
    }

    public bool Azaldi
    {
        get { return UyariGram > 0 && Gram <= UyariGram; }
    }
}

public class MaliyetSonucu
{
    /// <summary>KDV hariç maliyet, TL. Fiyatı eksik ürünler dahil değildir.</summary>
    public decimal Tutar { get; set; }
    public List<string> FiyatiEksik { get; set; } = new List<string>();
    public List<string> StokuYetersiz { get; set; } = new List<string>();
}