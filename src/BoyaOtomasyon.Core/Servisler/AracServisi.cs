using System.Globalization;
using System.Text;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

public class AracServisi
{
    private readonly Veritabani _veritabani;

    public AracServisi(Veritabani veritabani)
    {
        _veritabani = veritabani;
    }

    public List<Marka> MarkalariGetir()
    {
        List<Marka> markalar = new List<Marka>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText = "SELECT Id, Ad FROM Markalar ORDER BY Ad";

        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            Marka marka = new Marka();
            marka.Id = okuyucu.GetInt32(0);
            marka.Ad = okuyucu.GetString(1);
            markalar.Add(marka);
        }
        return markalar;
    }

    public List<AracModeli> ModelleriGetir(int markaId)
    {
        List<AracModeli> modeller = new List<AracModeli>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText =
            "SELECT Id, MarkaId, Ad, BaslangicYili, BitisYili FROM AracModelleri WHERE MarkaId = $marka ORDER BY Ad";
        komut.Parameters.AddWithValue("$marka", markaId);

        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            AracModeli model = new AracModeli();
            model.Id = okuyucu.GetInt32(0);
            model.MarkaId = okuyucu.GetInt32(1);
            model.Ad = okuyucu.GetString(2);
            model.BaslangicYili = okuyucu.GetInt32(3);
            model.BitisYili = okuyucu.GetInt32(4);
            modeller.Add(model);
        }
        return modeller;
    }

    /// <summary>Modelin üretildiği yılları yeniden eskiye doğru verir.</summary>
    public List<int> YillariGetir(AracModeli model)
    {
        List<int> yillar = new List<int>();
        for (int yil = model.BitisYili; yil >= model.BaslangicYili; yil--)
        {
            yillar.Add(yil);
        }
        return yillar;
    }

    /// <summary>Elle yazılan marka adını bulur; harf büyüklüğü, ı/i farkı ve aksanlar önemsizdir.</summary>
    public static Marka? MarkaBul(List<Marka> markalar, string ad)
    {
        string aranan = Sadelestir(ad);
        foreach (Marka marka in markalar)
        {
            if (Sadelestir(marka.Ad) == aranan)
            {
                return marka;
            }
        }
        return null;
    }

    /// <summary>Elle yazılan model adını MarkaBul ile aynı kurallarla bulur.</summary>
    public static AracModeli? ModelBul(List<AracModeli> modeller, string ad)
    {
        string aranan = Sadelestir(ad);
        foreach (AracModeli model in modeller)
        {
            if (Sadelestir(model.Ad) == aranan)
            {
                return model;
            }
        }
        return null;
    }

    private static string Sadelestir(string metin)
    {
        string ayrik = (metin ?? "").Trim().Replace('ı', 'i').Normalize(NormalizationForm.FormD);
        StringBuilder sonuc = new StringBuilder();
        foreach (char harf in ayrik)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(harf) != UnicodeCategory.NonSpacingMark)
            {
                sonuc.Append(char.ToLowerInvariant(harf));
            }
        }
        return sonuc.ToString();
    }
}
