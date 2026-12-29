using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

/// <summary>Kullanıcıların yaptığı hesapları saklar. Herkes yalnızca kendi kayıtlarını görür.</summary>
public class GecmisServisi
{
    private readonly Veritabani _veritabani;

    public GecmisServisi(Veritabani veritabani)
    {
        _veritabani = veritabani;
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        Veritabani.Calistir(baglanti, null, Sema);

        // Eski veritabanlarında bu sütun yoktur; oradaki hesapların hepsi örnek formülle yapılmıştır.
        using SqliteCommand sutun = baglanti.CreateCommand();
        sutun.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Hesaplar') WHERE name = 'KendiTarifi'";
        if (Convert.ToInt64(sutun.ExecuteScalar()) == 0)
        {
            Veritabani.Calistir(baglanti, null,
                "ALTER TABLE Hesaplar ADD COLUMN KendiTarifi INTEGER NOT NULL DEFAULT 0");
        }
    }

    /// <summary>Hesabı bileşenleriyle kaydeder; kaydın Id ve ToplamGram değerlerini doldurur.</summary>
    public void Kaydet(int kullaniciId, HesapKaydi kayit, List<KarisimSatiri> satirlar)
    {
        if (satirlar.Count == 0)
        {
            throw new ArgumentException("Bileşeni olmayan hesap kaydedilemez.", nameof(satirlar));
        }

        decimal toplam = 0;
        foreach (KarisimSatiri satir in satirlar)
        {
            toplam += satir.Gram;
        }

        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteTransaction islem = baglanti.BeginTransaction();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.Transaction = islem;
        komut.CommandText =
            @"INSERT INTO Hesaplar
                (KullaniciId, Tarih, Marka, Model, Yil, RenkKodu, RenkAdi, BoyaMarkasi, Litre, ToplamGram, KendiTarifi)
              VALUES ($kullanici, $tarih, $marka, $model, $yil, $kod, $renk, $boya, $litre, $toplam, $kendi)
              RETURNING Id";
        komut.Parameters.AddWithValue("$kullanici", kullaniciId);
        komut.Parameters.AddWithValue("$tarih", kayit.Tarih);
        komut.Parameters.AddWithValue("$marka", kayit.Marka);
        komut.Parameters.AddWithValue("$model", kayit.Model);
        komut.Parameters.AddWithValue("$yil", kayit.Yil);
        komut.Parameters.AddWithValue("$kod", kayit.RenkKodu);
        komut.Parameters.AddWithValue("$renk", kayit.RenkAdi);
        komut.Parameters.AddWithValue("$boya", kayit.BoyaMarkasi);
        komut.Parameters.AddWithValue("$litre", kayit.Litre);
        komut.Parameters.AddWithValue("$toplam", toplam);
        komut.Parameters.AddWithValue("$kendi", kayit.KendiTarifi);
        int id = Convert.ToInt32(komut.ExecuteScalar());

        for (int i = 0; i < satirlar.Count; i++)
        {
            Veritabani.Calistir(baglanti, islem,
                @"INSERT INTO HesapSatirlari (HesapId, Sira, UrunNumarasi, UrunAdi, Gram)
                  VALUES ($hesap, $sira, $numara, $ad, $gram)",
                ("$hesap", id), ("$sira", i), ("$numara", satirlar[i].UrunNumarasi),
                ("$ad", satirlar[i].UrunAdi), ("$gram", satirlar[i].Gram));
        }
        islem.Commit();

        kayit.Id = id;
        kayit.ToplamGram = toplam;
    }

    /// <summary>Kullanıcının hesapları, en yenisi önce.</summary>
    public List<HesapKaydi> Listele(int kullaniciId)
    {
        List<HesapKaydi> kayitlar = new List<HesapKaydi>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText =
            @"SELECT Id, Tarih, Marka, Model, Yil, RenkKodu, RenkAdi, BoyaMarkasi, Litre, ToplamGram, KendiTarifi
              FROM Hesaplar WHERE KullaniciId = $kullanici ORDER BY Tarih DESC, Id DESC";
        komut.Parameters.AddWithValue("$kullanici", kullaniciId);

        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            HesapKaydi kayit = new HesapKaydi();
            kayit.Id = okuyucu.GetInt32(0);
            kayit.Tarih = okuyucu.GetDateTime(1);
            kayit.Marka = okuyucu.GetString(2);
            kayit.Model = okuyucu.GetString(3);
            kayit.Yil = okuyucu.GetInt32(4);
            kayit.RenkKodu = okuyucu.GetString(5);
            kayit.RenkAdi = okuyucu.GetString(6);
            kayit.BoyaMarkasi = okuyucu.GetString(7);
            kayit.Litre = okuyucu.GetDecimal(8);
            kayit.ToplamGram = okuyucu.GetDecimal(9);
            kayit.KendiTarifi = okuyucu.GetBoolean(10);
            kayitlar.Add(kayit);
        }
        return kayitlar;
    }

    /// <summary>Kaydın bileşenleri; kayıt başka kullanıcınınsa liste boştur.</summary>
    public List<KarisimSatiri> SatirlariGetir(int kullaniciId, int hesapId)
    {
        List<KarisimSatiri> satirlar = new List<KarisimSatiri>();
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText =
            @"SELECT s.UrunNumarasi, s.UrunAdi, s.Gram FROM HesapSatirlari s
              JOIN Hesaplar h ON h.Id = s.HesapId
              WHERE s.HesapId = $hesap AND h.KullaniciId = $kullanici
              ORDER BY s.Sira";
        komut.Parameters.AddWithValue("$hesap", hesapId);
        komut.Parameters.AddWithValue("$kullanici", kullaniciId);

        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            KarisimSatiri satir = new KarisimSatiri();
            satir.UrunNumarasi = okuyucu.GetString(0);
            satir.UrunAdi = okuyucu.GetString(1);
            satir.Gram = okuyucu.GetDecimal(2);
            satirlar.Add(satir);
        }
        return satirlar;
    }

    // Katalog tablolarına bağlı değildir; katalog yenilenince geçmiş silinmez.
    private const string Sema = @"
CREATE TABLE IF NOT EXISTS Hesaplar (
    Id INTEGER PRIMARY KEY,
    KullaniciId INTEGER NOT NULL REFERENCES Kullanicilar(Id),
    Tarih TEXT NOT NULL,
    Marka TEXT NOT NULL,
    Model TEXT NOT NULL,
    Yil INTEGER NOT NULL,
    RenkKodu TEXT NOT NULL,
    RenkAdi TEXT NOT NULL,
    BoyaMarkasi TEXT NOT NULL,
    Litre TEXT NOT NULL,
    ToplamGram TEXT NOT NULL
);
CREATE INDEX IF NOT EXISTS HesaplarKullanici ON Hesaplar (KullaniciId, Tarih);
CREATE TABLE IF NOT EXISTS HesapSatirlari (
    HesapId INTEGER NOT NULL REFERENCES Hesaplar(Id),
    Sira INTEGER NOT NULL,
    UrunNumarasi TEXT NOT NULL,
    UrunAdi TEXT NOT NULL,
    Gram TEXT NOT NULL,
    PRIMARY KEY (HesapId, Sira)
);";
}