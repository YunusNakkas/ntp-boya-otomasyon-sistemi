using System.Globalization;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

/// <summary>Karışım satışları. Gramlar satış kaydedilince stoktan düşer, iptal edilince geri eklenir.</summary>
public class SatisServisi
{
    public const decimal EnFazlaOran = 1000m;
    public const decimal EnFazlaTutar = 10000000m;

    private readonly Veritabani _veritabani;

    public SatisServisi(Veritabani veritabani)
    {
        _veritabani = veritabani;
        // Satışlar hesap geçmişine bağlıdır; geçmiş tablolarının hazır olmasını sağlar.
        _ = new GecmisServisi(veritabani);
    }

    /// <summary>KDV hariç maliyete kâr ve KDV ekler.</summary>
    public static decimal FiyatOner(decimal maliyet, decimal karOrani, decimal kdvOrani)
    {
        return Math.Round(maliyet * (1 + karOrani / 100) * (1 + kdvOrani / 100), 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Satışı kaydeder ve satis.Id alanını doldurur. satis.StokDustu ise gramlar aynı işlemde stoktan
    /// düşer; bir boya bile yetmezse hiçbir şey kaydedilmez.
    /// </summary>
    public IslemSonucu Kaydet(Satis satis, List<KarisimSatiri> satirlar)
    {
        if (satis.Maliyet < 0 || satis.Maliyet > EnFazlaTutar || satis.Fiyat < 0 || satis.Fiyat > EnFazlaTutar)
        {
            return Sonuc(false, "Geçerli bir satış fiyatı yazın.");
        }
        if (satis.KdvOrani < 0 || satis.KdvOrani > 100)
        {
            return Sonuc(false, "KDV oranı 0 ile 100 arasında olmalıdır.");
        }

        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteTransaction islem = baglanti.BeginTransaction();
        using SqliteCommand hesap = baglanti.CreateCommand();
        hesap.Transaction = islem;
        hesap.CommandText = @"SELECT h.BoyaMarkasi,
                                EXISTS (SELECT 1 FROM Satislar s WHERE s.HesapId = h.Id AND s.Iptal = 0)
                              FROM Hesaplar h WHERE h.Id = $hesap";
        hesap.Parameters.AddWithValue("$hesap", satis.HesapId);
        string boyaMarkasi;
        using (SqliteDataReader okuyucu = hesap.ExecuteReader())
        {
            if (!okuyucu.Read())
            {
                return Sonuc(false, "Hesap kaydı bulunamadı. Karışımı yeniden hesaplayın.");
            }
            if (okuyucu.GetBoolean(1))
            {
                return Sonuc(false, "Bu karışımın satışı zaten kaydedildi.");
            }
            boyaMarkasi = okuyucu.GetString(0);
        }

        if (satis.StokDustu)
        {
            List<string> yetersiz = StokServisi.Degistir(baglanti, islem, boyaMarkasi, satirlar, false);
            if (yetersiz.Count > 0)
            {
                return Sonuc(false, "Stok yetmiyor: " + string.Join(", ", yetersiz));
            }
        }

        using SqliteCommand ekle = baglanti.CreateCommand();
        ekle.Transaction = islem;
        ekle.CommandText =
            @"INSERT INTO Satislar (HesapId, AracId, Tarih, Maliyet, KdvOrani, Fiyat, StokDustu)
              VALUES ($hesap, $arac, $tarih, $maliyet, $kdv, $fiyat, $stok) RETURNING Id";
        ekle.Parameters.AddWithValue("$hesap", satis.HesapId);
        ekle.Parameters.AddWithValue("$arac", (object?)satis.AracId ?? DBNull.Value);
        ekle.Parameters.AddWithValue("$tarih", satis.Tarih);
        ekle.Parameters.AddWithValue("$maliyet", satis.Maliyet);
        ekle.Parameters.AddWithValue("$kdv", satis.KdvOrani);
        ekle.Parameters.AddWithValue("$fiyat", satis.Fiyat);
        ekle.Parameters.AddWithValue("$stok", satis.StokDustu);
        satis.Id = Convert.ToInt32(ekle.ExecuteScalar());
        islem.Commit();
        return Sonuc(true, "Satış kaydedildi.");
    }

    /// <summary>İki gün arasındaki satışlar (günler dahil), en yenisi önce.</summary>
    public List<Satis> Listele(DateTime ilkGun, DateTime sonGun)
    {
        return Oku("s.Tarih >= $ilk AND s.Tarih < $son",
            ("$ilk", ilkGun.Date), ("$son", sonGun.Date.AddDays(1)));
    }

    public List<Satis> AracSatislari(int aracId)
    {
        return Oku("s.AracId = $arac", ("$arac", aracId));
    }

    private List<Satis> Oku(string kosul, params (string Ad, object Deger)[] parametreler)
    {
        List<Satis> satislar = new List<Satis>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText =
            @"SELECT s.Id, s.HesapId, s.AracId, s.Tarih, s.Maliyet, s.KdvOrani, s.Fiyat, s.StokDustu, s.Iptal,
                     COALESCE(a.Plaka, ''), COALESCE(m.AdSoyad, ''),
                     h.Marka, h.Model, h.Yil, h.RenkKodu, h.RenkAdi, h.BoyaMarkasi, h.Litre, h.KendiTarifi
              FROM Satislar s
              JOIN Hesaplar h ON h.Id = s.HesapId
              LEFT JOIN MusteriAraclari a ON a.Id = s.AracId
              LEFT JOIN Musteriler m ON m.Id = a.MusteriId
              WHERE " + kosul + " ORDER BY s.Tarih DESC, s.Id DESC";
        foreach ((string ad, object deger) in parametreler)
        {
            komut.Parameters.AddWithValue(ad, deger);
        }

        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            HesapKaydi hesap = new HesapKaydi();
            hesap.Marka = okuyucu.GetString(11);
            hesap.Model = okuyucu.GetString(12);
            hesap.Yil = okuyucu.GetInt32(13);
            hesap.RenkKodu = okuyucu.GetString(14);
            hesap.RenkAdi = okuyucu.GetString(15);

            Satis satis = new Satis();
            satis.Id = okuyucu.GetInt32(0);
            satis.HesapId = okuyucu.GetInt32(1);
            satis.AracId = okuyucu.IsDBNull(2) ? null : okuyucu.GetInt32(2);
            satis.Tarih = okuyucu.GetDateTime(3);
            satis.Maliyet = okuyucu.GetDecimal(4);
            satis.KdvOrani = okuyucu.GetDecimal(5);
            satis.Fiyat = okuyucu.GetDecimal(6);
            satis.StokDustu = okuyucu.GetBoolean(7);
            satis.Iptal = okuyucu.GetBoolean(8);
            satis.Plaka = okuyucu.GetString(9);
            satis.Musteri = okuyucu.GetString(10);
            satis.Arac = hesap.Arac;
            satis.Renk = hesap.Renk;
            satis.BoyaMarkasi = okuyucu.GetString(16);
            satis.Litre = okuyucu.GetDecimal(17);
            satis.KendiTarifi = okuyucu.GetBoolean(18);
            satislar.Add(satis);
        }
        return satislar;
    }

    /// <summary>Satışı iptal eder; stoktan düşülmüşse gramları geri ekler. Kayıt silinmez.</summary>
    public IslemSonucu IptalEt(int satisId)
    {
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteTransaction islem = baglanti.BeginTransaction();
        if (Veritabani.Calistir(baglanti, islem,
            "UPDATE Satislar SET Iptal = 1 WHERE Id = $id AND Iptal = 0", ("$id", satisId)) == 0)
        {
            return Sonuc(false, "Satış bulunamadı veya zaten iptal edilmiş.");
        }

        using SqliteCommand komut = baglanti.CreateCommand();
        komut.Transaction = islem;
        komut.CommandText = @"SELECT h.BoyaMarkasi, l.UrunNumarasi, l.Gram FROM Satislar s
                              JOIN Hesaplar h ON h.Id = s.HesapId
                              JOIN HesapSatirlari l ON l.HesapId = h.Id
                              WHERE s.Id = $id AND s.StokDustu = 1";
        komut.Parameters.AddWithValue("$id", satisId);
        string boyaMarkasi = "";
        List<KarisimSatiri> satirlar = new List<KarisimSatiri>();
        using (SqliteDataReader okuyucu = komut.ExecuteReader())
        {
            while (okuyucu.Read())
            {
                boyaMarkasi = okuyucu.GetString(0);
                KarisimSatiri satir = new KarisimSatiri();
                satir.UrunNumarasi = okuyucu.GetString(1);
                satir.Gram = okuyucu.GetDecimal(2);
                satirlar.Add(satir);
            }
        }
        StokServisi.Degistir(baglanti, islem, boyaMarkasi, satirlar, true);
        islem.Commit();
        return Sonuc(true, satirlar.Count > 0 ? "Satış iptal edildi, boyalar stoka geri eklendi." : "Satış iptal edildi.");
    }

    /// <summary>Son kullanılan kâr ve KDV oranları.</summary>
    public SatisOranlari OranlariGetir()
    {
        SatisOranlari oranlar = new SatisOranlari();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText = "SELECT Ad, Deger FROM Ayarlar WHERE Ad IN ('KarOrani', 'KdvOrani')";
        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            decimal deger = decimal.Parse(okuyucu.GetString(1), CultureInfo.InvariantCulture);
            if (okuyucu.GetString(0) == "KarOrani")
            {
                oranlar.Kar = deger;
            }
            else
            {
                oranlar.Kdv = deger;
            }
        }
        return oranlar;
    }

    public IslemSonucu OranlariKaydet(SatisOranlari oranlar)
    {
        if (oranlar.Kar < 0 || oranlar.Kar > EnFazlaOran || oranlar.Kdv < 0 || oranlar.Kdv > 100)
        {
            return Sonuc(false, "Kâr oranı 0-" + EnFazlaOran + ", KDV oranı 0-100 arasında olmalıdır.");
        }
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        foreach ((string ad, decimal deger) in new[] { ("KarOrani", oranlar.Kar), ("KdvOrani", oranlar.Kdv) })
        {
            Veritabani.Calistir(baglanti, null,
                "INSERT INTO Ayarlar (Ad, Deger) VALUES ($ad, $deger) ON CONFLICT (Ad) DO UPDATE SET Deger = excluded.Deger",
                ("$ad", ad), ("$deger", deger.ToString(CultureInfo.InvariantCulture)));
        }
        return Sonuc(true, "Oranlar kaydedildi.");
    }

    private static IslemSonucu Sonuc(bool basarili, string mesaj)
    {
        IslemSonucu sonuc = new IslemSonucu();
        sonuc.Basarili = basarili;
        sonuc.Mesaj = mesaj;
        return sonuc;
    }
}