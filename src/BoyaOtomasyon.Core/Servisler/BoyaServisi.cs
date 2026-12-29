using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

public class BoyaServisi
{
    public const decimal EnAzLitre = 0.1m;
    public const decimal EnFazlaLitre = 100m;

    private readonly Veritabani _veritabani;

    public BoyaServisi(Veritabani veritabani)
    {
        _veritabani = veritabani;
    }

    public List<KodEslesmesi> KoduAra(string kod)
    {
        List<KodEslesmesi> sonuc = new List<KodEslesmesi>();
        string aranan = kod.Trim();
        if (aranan.Length == 0)
        {
            return sonuc;
        }

        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText = @"
            SELECT k.Kod, k.Ad, m.Ad, a.Ad, k.IlkYil, k.SonYil
            FROM ModelRenkleri k
            JOIN AracModelleri a ON a.Id = k.ModelId
            JOIN Markalar m ON m.Id = a.MarkaId
            WHERE k.Kod = $kod COLLATE NOCASE
            UNION ALL
            SELECT r.Kod, r.Ad, m.Ad, '', r.BaslangicYili, r.BitisYili
            FROM Renkler r JOIN Markalar m ON m.Id = r.MarkaId
            WHERE r.Kod = $kod COLLATE NOCASE
              AND NOT EXISTS (SELECT 1 FROM ModelRenkleri k
                  JOIN AracModelleri a ON a.Id = k.ModelId
                  WHERE a.MarkaId = r.MarkaId AND k.Kod = r.Kod)
            UNION ALL
            SELECT t.Kod, MIN(t.Ad), t.Marka, '', $ilk, $son
            FROM Tarifler t JOIN Markalar m ON m.Ad = t.Marka
            WHERE t.Kod = $kod
              AND NOT EXISTS (SELECT 1 FROM ModelRenkleri k
                  JOIN AracModelleri a ON a.Id = k.ModelId
                  WHERE a.MarkaId = m.Id AND k.Kod = t.Kod)
              AND NOT EXISTS (SELECT 1 FROM Renkler r
                  WHERE r.MarkaId = m.Id AND r.Kod = t.Kod COLLATE NOCASE)
            GROUP BY t.Marka, t.Kod
            ORDER BY 3, 4, 5 DESC";
        komut.Parameters.AddWithValue("$kod", aranan);
        komut.Parameters.AddWithValue("$ilk", 1990);
        komut.Parameters.AddWithValue("$son", DateTime.Today.Year);
        using SqliteDataReader satir = komut.ExecuteReader();
        while (satir.Read())
        {
            sonuc.Add(new KodEslesmesi
            {
                Kod = satir.GetString(0), Renk = satir.GetString(1),
                Marka = satir.GetString(2), Model = satir.GetString(3),
                IlkYil = satir.GetInt32(4), SonYil = satir.GetInt32(5)
            });
        }
        return sonuc;
    }

    public List<Renk> RenkleriGetir(int markaId, int yil)
    {
        return RenkleriOku(markaId, yil, null);
    }

    public List<Renk> ModelRenkleriGetir(AracModeli model, int yil)
    {
        return RenkleriOku(model.MarkaId, yil, model.Id);
    }

    private List<Renk> RenkleriOku(int markaId, int yil, int? modelId)
    {
        List<Renk> renkler = new List<Renk>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        if (modelId.HasValue)
        {
            komut.CommandText =
                @"SELECT COALESCE(r.Id, 0), k.Kod, COALESCE(r.Ad, k.Ad),
                         COALESCE(r.HexRenk, ''), k.Kaynak
                  FROM ModelRenkleri k
                  JOIN AracModelleri a ON a.Id = k.ModelId
                  LEFT JOIN Renkler r ON r.MarkaId = a.MarkaId AND r.Kod = k.Kod
                       AND $yil BETWEEN r.BaslangicYili AND r.BitisYili
                  WHERE a.MarkaId = $marka AND k.ModelId = $model
                    AND $yil BETWEEN a.BaslangicYili AND a.BitisYili
                    AND $yil BETWEEN k.IlkYil AND k.SonYil
                  ORDER BY k.Kod";
            komut.Parameters.AddWithValue("$model", modelId.Value);
        }
        else
        {
            komut.CommandText =
                @"WITH Adaylar AS (
                    SELECT k.Kod, k.Ad, k.Kaynak, k.ModelId
                    FROM AracModelleri a JOIN ModelRenkleri k ON a.Id = k.ModelId
                    WHERE a.MarkaId = $marka AND $yil BETWEEN k.IlkYil AND k.SonYil
                    UNION ALL
                    SELECT Kod, Ad, '', 0 FROM Renkler WHERE MarkaId = $marka
                        AND $yil BETWEEN BaslangicYili AND BitisYili
                  ), Sirali AS (
                    SELECT *, ROW_NUMBER() OVER (PARTITION BY Kod ORDER BY ModelId) AS Sira
                    FROM Adaylar
                  )
                  SELECT COALESCE(r.Id, 0), s.Kod, s.Ad, COALESCE(r.HexRenk, ''), s.Kaynak
                  FROM Sirali s LEFT JOIN Renkler r ON r.MarkaId = $marka AND r.Kod = s.Kod
                       AND $yil BETWEEN r.BaslangicYili AND r.BitisYili
                  WHERE s.Sira = 1 ORDER BY s.Kod";
        }
        komut.Parameters.AddWithValue("$marka", markaId);
        komut.Parameters.AddWithValue("$yil", yil);

        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            Renk renk = new Renk();
            renk.Id = okuyucu.GetInt32(0);
            renk.Kod = okuyucu.GetString(1);
            renk.Ad = okuyucu.GetString(2);
            renk.HexRenk = okuyucu.GetString(3);
            renk.Kaynak = okuyucu.GetString(4);
            renk.FormulAdaGore = renk.Id == 0 && AdaGoreFormul.Var(renk.Ad);
            renkler.Add(renk);
        }
        KendiKodlariniEkle(baglanti, markaId, renkler);
        return renkler;
    }

    /// <summary>Katalogda bu araç için olmayan ama bayinin tarif girdiği kodları listenin başına ekler.</summary>
    private static void KendiKodlariniEkle(SqliteConnection baglanti, int markaId, List<Renk> renkler)
    {
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText = @"SELECT t.Kod, MIN(t.Ad) FROM Tarifler t JOIN Markalar m ON m.Ad = t.Marka
                              WHERE m.Id = $marka GROUP BY t.Kod ORDER BY t.Kod DESC";
        komut.Parameters.AddWithValue("$marka", markaId);
        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            string kod = okuyucu.GetString(0);
            if (RenkBul(renkler, kod) == null)
            {
                Renk renk = new Renk();
                renk.Kod = kod;
                renk.Ad = okuyucu.GetString(1);
                renk.Kaynak = "Kendi tarifiniz";
                renkler.Insert(0, renk);
            }
        }
    }

    /// <summary>Elle yazılan kodu arar; büyük/küçük harf ve baştaki/sondaki boşluk önemsizdir.</summary>
    public Renk? RenkBul(int markaId, int yil, string kod)
    {
        return RenkBul(RenkleriGetir(markaId, yil), kod);
    }

    public static Renk? RenkBul(List<Renk> renkler, string kod)
    {
        string aranan = (kod ?? "").Trim();
        foreach (Renk renk in renkler)
        {
            if (string.Equals(renk.Kod, aranan, StringComparison.OrdinalIgnoreCase))
            {
                return renk;
            }
        }
        return null;
    }

    public List<BoyaMarkasi> BoyaMarkalariniGetir()
    {
        List<BoyaMarkasi> boyaMarkalari = new List<BoyaMarkasi>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText = "SELECT Id, Ad FROM BoyaMarkalari ORDER BY Id";

        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            BoyaMarkasi boyaMarkasi = new BoyaMarkasi();
            boyaMarkasi.Id = okuyucu.GetInt32(0);
            boyaMarkasi.Ad = okuyucu.GetString(1);
            boyaMarkalari.Add(boyaMarkasi);
        }
        return boyaMarkalari;
    }

    /// <summary>Koda ait formülü, yoksa renk adına göre üretilen genel örneği hesaplar.</summary>
    public List<KarisimSatiri> Hesapla(Renk renk, int boyaMarkaId, decimal litre)
    {
        if (!renk.FormulAdaGore)
        {
            return Hesapla(renk.Id, boyaMarkaId, litre);
        }

        LitreyiDenetle(litre);
        List<KarisimSatiri> satirlar = new List<KarisimSatiri>();
        Dictionary<string, int>? formul = AdaGoreFormul.Uret(renk.Ad);
        if (formul == null)
        {
            return satirlar;
        }

        Dictionary<string, string> urunler = UrunAdlariniOku(boyaMarkaId);
        foreach (KeyValuePair<string, int> bilesen in formul)
        {
            foreach (string numara in OrnekVeri.UrunNumaralari(bilesen.Key))
            {
                if (urunler.TryGetValue(numara, out string? ad))
                {
                    KarisimSatiri satir = new KarisimSatiri();
                    satir.UrunNumarasi = numara;
                    satir.UrunAdi = ad;
                    satir.Gram = GramHesapla(bilesen.Value, litre);
                    satirlar.Add(satir);
                }
            }
        }
        satirlar.Sort(GramaGoreAzalan);
        return satirlar;
    }

    internal static int GramaGoreAzalan(KarisimSatiri sol, KarisimSatiri sag)
    {
        int sonuc = sag.Gram.CompareTo(sol.Gram);
        if (sonuc == 0)
        {
            sonuc = string.CompareOrdinal(sol.UrunNumarasi, sag.UrunNumarasi);
        }
        return sonuc;
    }

    private Dictionary<string, string> UrunAdlariniOku(int boyaMarkaId)
    {
        Dictionary<string, string> urunler = new Dictionary<string, string>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText = "SELECT Numara, Ad FROM BoyaUrunleri WHERE BoyaMarkaId = $boya";
        komut.Parameters.AddWithValue("$boya", boyaMarkaId);
        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            urunler.Add(okuyucu.GetString(0), okuyucu.GetString(1));
        }
        return urunler;
    }

    internal static decimal GramHesapla(decimal litreBasinaGram, decimal litre)
    {
        return Math.Round(litreBasinaGram * litre, 1, MidpointRounding.AwayFromZero);
    }

    internal static void LitreyiDenetle(decimal litre)
    {
        if (litre < EnAzLitre || litre > EnFazlaLitre)
        {
            throw new ArgumentOutOfRangeException(
                nameof(litre), "Litre " + EnAzLitre + " ile " + EnFazlaLitre + " arasında olmalıdır.");
        }
    }

    /// <summary>İstenen litre için seçilen boya markasının hangi ürününden kaç gram konacağını hesaplar.</summary>
    public List<KarisimSatiri> Hesapla(int renkId, int boyaMarkaId, decimal litre)
    {
        LitreyiDenetle(litre);
        List<KarisimSatiri> satirlar = new List<KarisimSatiri>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText =
            @"SELECT u.Numara, u.Ad, f.LitreBasinaGram FROM FormulSatirlari f
              JOIN BoyaUrunleri u ON u.Id = f.UrunId
              WHERE f.RenkId = $renk AND u.BoyaMarkaId = $boya
              ORDER BY f.LitreBasinaGram DESC, u.Numara";
        komut.Parameters.AddWithValue("$renk", renkId);
        komut.Parameters.AddWithValue("$boya", boyaMarkaId);

        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            KarisimSatiri satir = new KarisimSatiri();
            satir.UrunNumarasi = okuyucu.GetString(0);
            satir.UrunAdi = okuyucu.GetString(1);
            satir.Gram = GramHesapla(okuyucu.GetInt32(2), litre);
            satirlar.Add(satir);
        }
        return satirlar;
    }
}
