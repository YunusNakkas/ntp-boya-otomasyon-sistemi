using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

/// <summary>
/// Bayinin kendi tarifleri. Bu bilgisayardaki bütün kullanıcılar aynı tarifleri görür.
/// Katalog kimliklerine bağlı değildir; katalog yenilenince tarifler korunur.
/// </summary>
public class TarifServisi
{
    public const int EnUzunKod = 20;
    public const int EnUzunAd = 60;
    public const decimal EnFazlaGram = 5000m;

    private readonly Veritabani _veritabani;

    public TarifServisi(Veritabani veritabani)
    {
        _veritabani = veritabani;
    }

    /// <summary>Kayıtlı tarif yoksa null döner.</summary>
    public Tarif? Getir(string marka, string kod, string boyaMarkasi)
    {
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText =
            @"SELECT t.Kod, t.Ad, s.UrunNumarasi, COALESCE(u.Ad, ''), s.LitreBasinaGram
              FROM Tarifler t
              JOIN TarifSatirlari s ON s.TarifId = t.Id
              LEFT JOIN BoyaMarkalari b ON b.Ad = t.BoyaMarkasi
              LEFT JOIN BoyaUrunleri u ON u.BoyaMarkaId = b.Id AND u.Numara = s.UrunNumarasi
              WHERE t.Marka = $marka AND t.Kod = $kod AND t.BoyaMarkasi = $boya";
        komut.Parameters.AddWithValue("$marka", marka);
        komut.Parameters.AddWithValue("$kod", kod.Trim());
        komut.Parameters.AddWithValue("$boya", boyaMarkasi);

        Tarif? tarif = null;
        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            if (tarif == null)
            {
                tarif = new Tarif();
                tarif.Marka = marka;
                tarif.Kod = okuyucu.GetString(0);
                tarif.Ad = okuyucu.GetString(1);
                tarif.BoyaMarkasi = boyaMarkasi;
            }
            KarisimSatiri satir = new KarisimSatiri();
            satir.UrunNumarasi = okuyucu.GetString(2);
            satir.UrunAdi = okuyucu.GetString(3);
            satir.Gram = okuyucu.GetDecimal(4);
            tarif.Satirlar.Add(satir);
        }
        tarif?.Satirlar.Sort(BoyaServisi.GramaGoreAzalan);
        return tarif;
    }

    /// <summary>Boya markasının bütün ürünleri, gramları 0 olarak.</summary>
    public List<KarisimSatiri> UrunleriGetir(string boyaMarkasi)
    {
        List<KarisimSatiri> urunler = new List<KarisimSatiri>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText =
            @"SELECT u.Numara, u.Ad FROM BoyaUrunleri u
              JOIN BoyaMarkalari b ON b.Id = u.BoyaMarkaId
              WHERE b.Ad = $boya ORDER BY u.Numara";
        komut.Parameters.AddWithValue("$boya", boyaMarkasi);
        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            KarisimSatiri satir = new KarisimSatiri();
            satir.UrunNumarasi = okuyucu.GetString(0);
            satir.UrunAdi = okuyucu.GetString(1);
            urunler.Add(satir);
        }
        return urunler;
    }

    /// <summary>Tarifi ekler; aynı marka, kod ve boya markası için kayıt varsa yenisiyle değiştirir.</summary>
    public IslemSonucu Kaydet(Tarif tarif)
    {
        string kod = tarif.Kod.Trim();
        string ad = tarif.Ad.Trim();
        if (tarif.Marka.Length == 0)
        {
            return Sonuc(false, "Önce aracın markasını seçin.");
        }
        if (kod.Length == 0 || kod.Length > EnUzunKod)
        {
            return Sonuc(false, "Boya kodunu yazın (en çok " + EnUzunKod + " karakter).");
        }
        if (ad.Length == 0 || ad.Length > EnUzunAd)
        {
            return Sonuc(false, "Renk adını yazın (en çok " + EnUzunAd + " karakter).");
        }

        HashSet<string> urunler = new HashSet<string>();
        foreach (KarisimSatiri urun in UrunleriGetir(tarif.BoyaMarkasi))
        {
            urunler.Add(urun.UrunNumarasi);
        }
        List<KarisimSatiri> dolu = new List<KarisimSatiri>();
        foreach (KarisimSatiri satir in tarif.Satirlar)
        {
            if (satir.Gram < 0 || satir.Gram > EnFazlaGram)
            {
                return Sonuc(false, satir.UrunNumarasi + " için 0 ile " + EnFazlaGram + " arasında gram yazın.");
            }
            if (satir.Gram == 0)
            {
                continue;
            }
            // Bir ürün iki kez yazılırsa tarifin toplamı belirsiz kalır; listeden çıkararak bu da yakalanır.
            if (!urunler.Remove(satir.UrunNumarasi))
            {
                return Sonuc(false, "Bu boya markasında geçersiz veya yinelenen ürün: " + satir.UrunNumarasi);
            }
            dolu.Add(satir);
        }
        if (dolu.Count == 0)
        {
            return Sonuc(false, "En az bir boya için gram yazın.");
        }

        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteTransaction islem = baglanti.BeginTransaction();
        Sil(baglanti, islem, tarif.Marka, kod, tarif.BoyaMarkasi);
        using SqliteCommand ekle = baglanti.CreateCommand();
        ekle.Transaction = islem;
        ekle.CommandText = @"INSERT INTO Tarifler (Marka, Kod, Ad, BoyaMarkasi)
                             VALUES ($marka, $kod, $ad, $boya) RETURNING Id";
        ekle.Parameters.AddWithValue("$marka", tarif.Marka);
        ekle.Parameters.AddWithValue("$kod", kod);
        ekle.Parameters.AddWithValue("$ad", ad);
        ekle.Parameters.AddWithValue("$boya", tarif.BoyaMarkasi);
        long id = Convert.ToInt64(ekle.ExecuteScalar());
        foreach (KarisimSatiri satir in dolu)
        {
            Veritabani.Calistir(baglanti, islem,
                @"INSERT INTO TarifSatirlari (TarifId, UrunNumarasi, LitreBasinaGram)
                  VALUES ($tarif, $numara, $gram)",
                ("$tarif", id), ("$numara", satir.UrunNumarasi), ("$gram", satir.Gram));
        }
        islem.Commit();
        return Sonuc(true, "Tarif kaydedildi.");
    }

    public bool Sil(string marka, string kod, string boyaMarkasi)
    {
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        return Sil(baglanti, null, marka, kod.Trim(), boyaMarkasi) > 0;
    }

    private static int Sil(SqliteConnection baglanti, SqliteTransaction? islem, string marka, string kod, string boyaMarkasi)
    {
        return Veritabani.Calistir(baglanti, islem,
            "DELETE FROM Tarifler WHERE Marka = $marka AND Kod = $kod AND BoyaMarkasi = $boya",
            ("$marka", marka), ("$kod", kod), ("$boya", boyaMarkasi));
    }

    /// <summary>Tarifi istenen litreye çevirir; geçersiz litrede ArgumentOutOfRangeException fırlatır.</summary>
    public static List<KarisimSatiri> Hesapla(Tarif tarif, decimal litre)
    {
        BoyaServisi.LitreyiDenetle(litre);
        List<KarisimSatiri> satirlar = new List<KarisimSatiri>();
        foreach (KarisimSatiri kaynak in tarif.Satirlar)
        {
            KarisimSatiri satir = new KarisimSatiri();
            satir.UrunNumarasi = kaynak.UrunNumarasi;
            satir.UrunAdi = kaynak.UrunAdi;
            satir.Gram = BoyaServisi.GramHesapla(kaynak.Gram, litre);
            satirlar.Add(satir);
        }
        return satirlar;
    }

    private static IslemSonucu Sonuc(bool basarili, string mesaj)
    {
        IslemSonucu sonuc = new IslemSonucu();
        sonuc.Basarili = basarili;
        sonuc.Mesaj = mesaj;
        return sonuc;
    }
}