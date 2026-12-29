using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;

namespace BoyaOtomasyon.Core.Servisler;

public class OzetServisi
{
    private readonly Veritabani _veritabani;
    private readonly SatisServisi _satislar;
    private readonly StokServisi _stok;
    private readonly BoyaServisi _boya;

    public OzetServisi(Veritabani veritabani)
    {
        _veritabani = veritabani;
        _satislar = new SatisServisi(veritabani);
        _stok = new StokServisi(veritabani);
        _boya = new BoyaServisi(veritabani);
    }

    public Ozet Getir(DateTime gun)
    {
        var ozet = new Ozet();
        var ilk = new DateTime(gun.Year, gun.Month, 1);
        var son = ilk.AddMonths(1).AddDays(-1);
        for (int i = 0; i < son.Day; i++)
        {
            ozet.Gunler.Add(new GunlukSatis { Gun = ilk.AddDays(i) });
        }

        var paylar = new Dictionary<string, RenkPayi>();
        var hesaplar = new Dictionary<string, int>();
        foreach (Satis satis in _satislar.Listele(ilk.AddMonths(-1), son))
        {
            if (satis.Iptal)
            {
                continue;
            }
            if (satis.Tarih < ilk)
            {
                ozet.OncekiAySatis += satis.Fiyat;
                continue;
            }
            ozet.Adet++;
            ozet.Satis += satis.Fiyat;
            ozet.Kar += satis.Kar;
            ozet.Gunler[satis.Tarih.Day - 1].Tutar += satis.Fiyat;
            if (!paylar.TryGetValue(satis.Renk, out RenkPayi? pay))
            {
                pay = new RenkPayi { Renk = satis.Renk };
                paylar.Add(satis.Renk, pay);
                hesaplar.Add(satis.Renk, satis.HesapId);
            }
            pay.Litre += satis.Litre;
        }

        ozet.Renkler = RenkleriSirala(paylar.Values, hesaplar);
        ozet.SonSatislar = SonSatislariGetir();
        foreach (BoyaMarkasi marka in _boya.BoyaMarkalariniGetir())
        {
            foreach (StokKalemi kalem in _stok.Listele(marka.Ad))
            {
                if (kalem.Azaldi)
                {
                    ozet.AzalanBoyalar.Add(kalem);
                }
            }
        }
        return ozet;
    }

    private List<RenkPayi> RenkleriSirala(IEnumerable<RenkPayi> paylar, Dictionary<string, int> hesaplar)
    {
        var sirali = new List<RenkPayi>(paylar);
        sirali.Sort(PayKarsilastir);
        if (sirali.Count > 5)
        {
            var diger = new RenkPayi { Renk = "Diğer" };
            for (int i = 5; i < sirali.Count; i++)
            {
                diger.Litre += sirali[i].Litre;
            }
            sirali.RemoveRange(5, sirali.Count - 5);
            sirali.Add(diger);
        }

        using var db = _veritabani.BaglantiAc();
        using var komut = db.CreateCommand();
        komut.CommandText = @"SELECT r.HexRenk FROM Hesaplar h
            JOIN Markalar m ON m.Ad = h.Marka
            JOIN Renkler r ON r.MarkaId = m.Id AND r.Kod = h.RenkKodu
            WHERE h.Id = $id";
        var id = komut.Parameters.Add("$id", Microsoft.Data.Sqlite.SqliteType.Integer);
        for (int i = 0; i < Math.Min(5, sirali.Count); i++)
        {
            RenkPayi pay = sirali[i];
            id.Value = hesaplar[pay.Renk];
            pay.HexRenk = komut.ExecuteScalar() as string ?? "";
        }
        return sirali;
    }

    private static int PayKarsilastir(RenkPayi ilk, RenkPayi ikinci)
    {
        int fark = ikinci.Litre.CompareTo(ilk.Litre);
        return fark != 0 ? fark : string.CompareOrdinal(ilk.Renk, ikinci.Renk);
    }

    private List<Satis> SonSatislariGetir()
    {
        // Bütün geçmişi yüklemek yerine son sekiz kaydın kapsadığı günleri oku.
        using var db = _veritabani.BaglantiAc();
        using var komut = db.CreateCommand();
        komut.CommandText = @"SELECT MIN(Tarih), MAX(Tarih) FROM
            (SELECT Tarih FROM Satislar ORDER BY Tarih DESC, Id DESC LIMIT 8)";
        using var satir = komut.ExecuteReader();
        if (!satir.Read() || satir.IsDBNull(0))
        {
            return new List<Satis>();
        }
        return _satislar.Listele(satir.GetDateTime(0), satir.GetDateTime(1)).Take(8).ToList();
    }
}
