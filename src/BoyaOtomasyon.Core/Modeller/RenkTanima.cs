namespace BoyaOtomasyon.Core.Modeller;

/// <summary>Fotoğraftaki benzer piksellerin oluşturduğu bir renk grubu.</summary>
public class BaskinRenk
{
    /// <summary>Grubun ortalama rengi, örn. #1660A8.</summary>
    public string HexRenk { get; set; } = "";

    /// <summary>Ekranda gösterilecek renk ailesi, örn. Mavi.</summary>
    public string Aile { get; set; } = "";

    /// <summary>Gruptaki piksellerin payı (0-1).</summary>
    public double Oran { get; set; }
}

/// <summary>Fotoğraftaki renge benzeyen katalog kodu.</summary>
public class RenkOnerisi
{
    public Renk Renk { get; set; } = new Renk();

    public string Kod
    {
        get { return Renk.Kod; }
    }

    public string Ad
    {
        get { return Renk.Ad; }
    }

    public string HexRenk
    {
        get { return Renk.HexRenk; }
    }

    /// <summary>Renk farkı (Delta E); küçük olan daha yakındır.</summary>
    public double Fark { get; set; }

    /// <summary>Doğruysa kodun ekran rengi yoktur; yalnızca adındaki renk ailesine göre önerilmiştir.</summary>
    public bool AdaGore { get; set; }

    public string Dayanak
    {
        get { return AdaGore ? "Renk adı" : "Ekran rengi"; }
    }
}
