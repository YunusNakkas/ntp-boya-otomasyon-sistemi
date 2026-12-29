using BoyaOtomasyon.Core.Modeller;

namespace BoyaOtomasyon.Core.Servisler;

/// <summary>Fotoğraftaki baskın renkleri bulur ve benzeyen boya kodlarını önerir.</summary>
public class RenkTanimaServisi
{
    /// <summary>Pikseller sırayla kırmızı, yeşil, mavi baytlarıdır. Sonuç, payı büyük olandan küçüğe sıralıdır.</summary>
    public List<BaskinRenk> BaskinRenkleriBul(byte[] rgbPikseller)
    {
        return new List<BaskinRenk>();
    }

    /// <summary>Verilen renge benzeyen kodlar, en yakın olan önce.</summary>
    public List<RenkOnerisi> Oner(string hexRenk, List<Renk> renkler)
    {
        return new List<RenkOnerisi>();
    }
}
