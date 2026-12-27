using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

public class BoyaServisi
{
    public const decimal EnFazlaLitre = 100m;

    private readonly Veritabani _veritabani;

    public BoyaServisi(Veritabani veritabani)
    {
        _veritabani = veritabani;
    }

    public List<Renk> RenkleriGetir(int markaId, int yil)
    {
        List<Renk> renkler = new List<Renk>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText =
            @"SELECT Id, Kod, Ad, HexRenk FROM Renkler
              WHERE MarkaId = $marka AND $yil BETWEEN BaslangicYili AND BitisYili
              ORDER BY Kod";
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
            renkler.Add(renk);
        }
        return renkler;
    }

    /// <summary>Elle yazılan kodu arar; büyük/küçük harf ve baştaki/sondaki boşluk önemsizdir.</summary>
    public Renk? RenkBul(int markaId, int yil, string kod)
    {
        string aranan = (kod ?? "").Trim();
        foreach (Renk renk in RenkleriGetir(markaId, yil))
        {
            if (string.Equals(renk.Kod, aranan, StringComparison.OrdinalIgnoreCase))
            {
                return renk;
            }
        }
        return null;
    }

    /// <summary>İstenen litre için her bileşenden kaç gram konacağını hesaplar.</summary>
    public List<KarisimSatiri> Hesapla(int renkId, decimal litre)
    {
        if (litre <= 0 || litre > EnFazlaLitre)
        {
            throw new ArgumentOutOfRangeException(
                nameof(litre), "Litre 0'dan büyük, en fazla " + EnFazlaLitre + " olmalıdır.");
        }

        List<KarisimSatiri> satirlar = new List<KarisimSatiri>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText =
            @"SELECT b.Kod, b.Ad, f.LitreBasinaGram FROM FormulSatirlari f
              JOIN Bilesenler b ON b.Kod = f.BilesenKodu
              WHERE f.RenkId = $renk
              ORDER BY f.LitreBasinaGram DESC";
        komut.Parameters.AddWithValue("$renk", renkId);

        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            KarisimSatiri satir = new KarisimSatiri();
            satir.BilesenKodu = okuyucu.GetString(0);
            satir.BilesenAdi = okuyucu.GetString(1);
            satir.Gram = Math.Round(okuyucu.GetInt32(2) * litre, 1, MidpointRounding.AwayFromZero);
            satirlar.Add(satir);
        }
        return satirlar;
    }
}
