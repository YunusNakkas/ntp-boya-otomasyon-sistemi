using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

/// <summary>
/// Boya stoku ve alış fiyatları. Bütün kullanıcılar için ortaktır.
/// Ürün numarasıyla saklanır; katalog yenilenince stok korunur.
/// </summary>
public class StokServisi
{
    public const decimal EnFazlaGram = 10000000m;
    public const decimal EnFazlaFiyat = 1000000m;

    private readonly Veritabani _veritabani;

    public StokServisi(Veritabani veritabani)
    {
        _veritabani = veritabani;
    }

    /// <summary>Boya markasının bütün ürünleri; stoku girilmemiş olanlar sıfırdır.</summary>
    public List<StokKalemi> Listele(string boyaMarkasi)
    {
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        return Oku(baglanti, null, boyaMarkasi);
    }

    private static List<StokKalemi> Oku(SqliteConnection baglanti, SqliteTransaction? islem, string boyaMarkasi)
    {
        List<StokKalemi> kalemler = new List<StokKalemi>();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.Transaction = islem;
        komut.CommandText =
            @"SELECT u.Numara, u.Ad, COALESCE(s.Gram, '0'), COALESCE(s.KiloFiyati, '0'), COALESCE(s.UyariGram, '0')
              FROM BoyaUrunleri u
              JOIN BoyaMarkalari b ON b.Id = u.BoyaMarkaId
              LEFT JOIN Stoklar s ON s.BoyaMarkasi = b.Ad AND s.UrunNumarasi = u.Numara
              WHERE b.Ad = $boya ORDER BY u.Numara";
        komut.Parameters.AddWithValue("$boya", boyaMarkasi);
        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            StokKalemi kalem = new StokKalemi();
            kalem.BoyaMarkasi = boyaMarkasi;
            kalem.UrunNumarasi = okuyucu.GetString(0);
            kalem.UrunAdi = okuyucu.GetString(1);
            kalem.Gram = okuyucu.GetDecimal(2);
            kalem.KiloFiyati = okuyucu.GetDecimal(3);
            kalem.UyariGram = okuyucu.GetDecimal(4);
            kalemler.Add(kalem);
        }
        return kalemler;
    }

    /// <summary>Kalemleri yazar. Biri bile hatalıysa hiçbirini kaydetmez.</summary>
    public IslemSonucu Kaydet(List<StokKalemi> kalemler)
    {
        foreach (StokKalemi kalem in kalemler)
        {
            if (kalem.Gram < 0 || kalem.Gram > EnFazlaGram
                || kalem.UyariGram < 0 || kalem.UyariGram > EnFazlaGram)
            {
                return Sonuc(false, kalem.UrunNumarasi + " için geçerli bir gram yazın.");
            }
            if (kalem.KiloFiyati < 0 || kalem.KiloFiyati > EnFazlaFiyat)
            {
                return Sonuc(false, kalem.UrunNumarasi + " için geçerli bir kilo fiyatı yazın.");
            }
        }

        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteTransaction islem = baglanti.BeginTransaction();
        foreach (StokKalemi kalem in kalemler)
        {
            Veritabani.Calistir(baglanti, islem,
                @"INSERT INTO Stoklar (BoyaMarkasi, UrunNumarasi, Gram, KiloFiyati, UyariGram)
                  VALUES ($boya, $numara, $gram, $fiyat, $uyari)
                  ON CONFLICT (BoyaMarkasi, UrunNumarasi) DO UPDATE SET
                    Gram = excluded.Gram, KiloFiyati = excluded.KiloFiyati, UyariGram = excluded.UyariGram",
                ("$boya", kalem.BoyaMarkasi), ("$numara", kalem.UrunNumarasi),
                ("$gram", kalem.Gram), ("$fiyat", kalem.KiloFiyati), ("$uyari", kalem.UyariGram));
        }
        islem.Commit();
        return Sonuc(true, "Stok kaydedildi.");
    }

    /// <summary>Tek boyanın stokuna gram ekler veya stoktan çıkarır. Stok sıfırın altına inmez.</summary>
    public IslemSonucu Hareket(string boyaMarkasi, string urunNumarasi, decimal gram, bool cikar)
    {
        if (gram <= 0 || gram > EnFazlaGram)
        {
            return Sonuc(false, "Sıfırdan büyük bir gram yazın.");
        }

        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteTransaction islem = baglanti.BeginTransaction();
        StokKalemi? kalem = Bul(Oku(baglanti, islem, boyaMarkasi), urunNumarasi);
        if (kalem == null)
        {
            return Sonuc(false, "Boya bulunamadı.");
        }
        if (cikar && gram > kalem.Gram)
        {
            return Sonuc(false, "Stokta " + kalem.Gram.ToString("#,0.##") + " g var. Daha fazlası çıkarılamaz.");
        }
        if (!cikar && kalem.Gram + gram > EnFazlaGram)
        {
            return Sonuc(false, "Stok en fazla " + EnFazlaGram.ToString("#,0") + " g olabilir.");
        }
        KarisimSatiri satir = new KarisimSatiri();
        satir.UrunNumarasi = urunNumarasi;
        satir.Gram = gram;
        Degistir(baglanti, islem, boyaMarkasi, new List<KarisimSatiri> { satir }, !cikar);
        islem.Commit();
        return Sonuc(true, cikar ? "Stoktan çıkarıldı." : "Stoka eklendi.");
    }

    /// <summary>Karışımın KDV hariç maliyetini, fiyatı olmayan ve stoku yetmeyen boyaları bulur.</summary>
    public MaliyetSonucu MaliyetHesapla(string boyaMarkasi, List<KarisimSatiri> satirlar)
    {
        MaliyetSonucu sonuc = new MaliyetSonucu();
        List<StokKalemi> kalemler = Listele(boyaMarkasi);
        decimal tutar = 0;
        foreach (KarisimSatiri satir in satirlar)
        {
            StokKalemi? kalem = Bul(kalemler, satir.UrunNumarasi);
            if (kalem == null || kalem.KiloFiyati == 0)
            {
                sonuc.FiyatiEksik.Add(satir.UrunNumarasi);
            }
            else
            {
                tutar += satir.Gram * kalem.KiloFiyati / 1000;
            }
            if (kalem == null || kalem.Gram < satir.Gram)
            {
                sonuc.StokuYetersiz.Add(satir.UrunNumarasi);
            }
        }
        sonuc.Tutar = Math.Round(tutar, 2, MidpointRounding.AwayFromZero);
        return sonuc;
    }

    /// <summary>
    /// Gramları stoktan düşer (iade ise geri ekler). Yetmeyen boyaların numaralarını döner;
    /// liste boş değilse çağıran işlemi geri almalıdır.
    /// </summary>
    internal static List<string> Degistir(
        SqliteConnection baglanti, SqliteTransaction islem, string boyaMarkasi, List<KarisimSatiri> satirlar, bool iade)
    {
        List<string> yetersiz = new List<string>();
        List<StokKalemi> kalemler = Oku(baglanti, islem, boyaMarkasi);
        foreach (KarisimSatiri satir in satirlar)
        {
            StokKalemi? kalem = Bul(kalemler, satir.UrunNumarasi);
            decimal yeni = (kalem?.Gram ?? 0) + (iade ? satir.Gram : -satir.Gram);
            if (yeni < 0)
            {
                yetersiz.Add(satir.UrunNumarasi);
                continue;
            }
            Veritabani.Calistir(baglanti, islem,
                @"INSERT INTO Stoklar (BoyaMarkasi, UrunNumarasi, Gram, KiloFiyati, UyariGram)
                  VALUES ($boya, $numara, $gram, '0', '0')
                  ON CONFLICT (BoyaMarkasi, UrunNumarasi) DO UPDATE SET Gram = excluded.Gram",
                ("$boya", boyaMarkasi), ("$numara", satir.UrunNumarasi), ("$gram", yeni));
        }
        return yetersiz;
    }

    private static StokKalemi? Bul(List<StokKalemi> kalemler, string numara)
    {
        foreach (StokKalemi kalem in kalemler)
        {
            if (kalem.UrunNumarasi == numara)
            {
                return kalem;
            }
        }
        return null;
    }

    private static IslemSonucu Sonuc(bool basarili, string mesaj)
    {
        IslemSonucu sonuc = new IslemSonucu();
        sonuc.Basarili = basarili;
        sonuc.Mesaj = mesaj;
        return sonuc;
    }
}