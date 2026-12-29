using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Veri;

public class Veritabani
{
    // Araç/renk/boya kataloğu değiştiğinde artırılır; eski katalog silinip yeniden yüklenir.
    // Kullanıcılar bundan etkilenmez.
    private const int KatalogSurumu = 4;

    private readonly string _baglantiMetni;

    public Veritabani(string dosyaYolu)
    {
        SqliteConnectionStringBuilder olusturucu = new SqliteConnectionStringBuilder();
        olusturucu.DataSource = dosyaYolu;
        olusturucu.ForeignKeys = true;
        _baglantiMetni = olusturucu.ToString();
    }

    public static string VarsayilanDosyaYolu()
    {
        string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BoyaOtomasyon");
        Directory.CreateDirectory(klasor);
        return Path.Combine(klasor, "boya.db");
    }

    public SqliteConnection BaglantiAc()
    {
        SqliteConnection baglanti = new SqliteConnection(_baglantiMetni);
        baglanti.Open();
        return baglanti;
    }

    /// <summary>Tabloları oluşturur; katalog yoksa veya eskiyse örnek verileri yükler.</summary>
    public void Hazirla()
    {
        using SqliteConnection baglanti = BaglantiAc();
        using SqliteTransaction islem = baglanti.BeginTransaction();

        Calistir(baglanti, islem, KullaniciSemasi);

        using SqliteCommand surumKomutu = baglanti.CreateCommand();
        surumKomutu.Transaction = islem;
        surumKomutu.CommandText = "PRAGMA user_version";
        long surum = Convert.ToInt64(surumKomutu.ExecuteScalar());

        if (surum < KatalogSurumu)
        {
            Calistir(baglanti, islem, KatalogSilme);
            Calistir(baglanti, islem, KatalogSemasi);
            OrnekVeri.Ekle(baglanti, islem);
            ModelKatalogu.Yukle(baglanti, islem);
            Calistir(baglanti, islem, "PRAGMA user_version = " + KatalogSurumu);
        }

        islem.Commit();
    }

    /// <summary>Komutu çalıştırır ve etkilenen satır sayısını döner.</summary>
    internal static int Calistir(
        SqliteConnection baglanti,
        SqliteTransaction? islem,
        string sql,
        params (string Ad, object Deger)[] parametreler)
    {
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.Transaction = islem;
        komut.CommandText = sql;
        foreach ((string ad, object deger) in parametreler)
        {
            komut.Parameters.AddWithValue(ad, deger);
        }
        return komut.ExecuteNonQuery();
    }

    private const string KullaniciSemasi = @"
CREATE TABLE IF NOT EXISTS Kullanicilar (
    Id INTEGER PRIMARY KEY,
    AdSoyad TEXT NOT NULL,
    KullaniciAdi TEXT NOT NULL UNIQUE,
    ParolaOzeti BLOB NOT NULL,
    ParolaTuzu BLOB NOT NULL
);
CREATE TABLE IF NOT EXISTS Profiller (
    KullaniciId INTEGER PRIMARY KEY REFERENCES Kullanicilar(Id),
    Gorev TEXT NOT NULL,
    Telefon TEXT NOT NULL,
    Eposta TEXT NOT NULL,
    BayiAdi TEXT NOT NULL,
    BayiKodu TEXT NOT NULL,
    BayiMarkasi TEXT NOT NULL,
    VergiDairesi TEXT NOT NULL,
    VergiNo TEXT NOT NULL,
    Il TEXT NOT NULL,
    Ilce TEXT NOT NULL,
    Adres TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS Tarifler (
    Id INTEGER PRIMARY KEY,
    Marka TEXT NOT NULL,
    Kod TEXT NOT NULL COLLATE NOCASE,
    Ad TEXT NOT NULL,
    BoyaMarkasi TEXT NOT NULL,
    UNIQUE (Marka, Kod, BoyaMarkasi)
);
CREATE TABLE IF NOT EXISTS TarifSatirlari (
    TarifId INTEGER NOT NULL REFERENCES Tarifler(Id) ON DELETE CASCADE,
    UrunNumarasi TEXT NOT NULL,
    LitreBasinaGram TEXT NOT NULL,
    PRIMARY KEY (TarifId, UrunNumarasi)
);
CREATE TABLE IF NOT EXISTS Stoklar (
    BoyaMarkasi TEXT NOT NULL,
    UrunNumarasi TEXT NOT NULL,
    Gram TEXT NOT NULL,
    KiloFiyati TEXT NOT NULL,
    UyariGram TEXT NOT NULL,
    PRIMARY KEY (BoyaMarkasi, UrunNumarasi)
);
CREATE TABLE IF NOT EXISTS KendiUrunleri (
    BoyaMarkasi TEXT NOT NULL,
    Numara TEXT NOT NULL COLLATE NOCASE,
    Ad TEXT NOT NULL,
    PRIMARY KEY (BoyaMarkasi, Numara)
);
CREATE VIEW IF NOT EXISTS TumUrunler AS
    SELECT b.Ad AS BoyaMarkasi, u.Numara, u.Ad, 0 AS Kendi
    FROM BoyaUrunleri u JOIN BoyaMarkalari b ON b.Id = u.BoyaMarkaId
    UNION ALL
    SELECT k.BoyaMarkasi, k.Numara, k.Ad, 1 FROM KendiUrunleri k
    WHERE NOT EXISTS (SELECT 1 FROM BoyaUrunleri u JOIN BoyaMarkalari b ON b.Id = u.BoyaMarkaId
                      WHERE b.Ad = k.BoyaMarkasi AND u.Numara = k.Numara COLLATE NOCASE);
CREATE TABLE IF NOT EXISTS Ayarlar (
    Ad TEXT PRIMARY KEY,
    Deger TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS Musteriler (
    Id INTEGER PRIMARY KEY,
    AdSoyad TEXT NOT NULL,
    Telefon TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS MusteriAraclari (
    Id INTEGER PRIMARY KEY,
    MusteriId INTEGER NOT NULL REFERENCES Musteriler(Id) ON DELETE CASCADE,
    Plaka TEXT NOT NULL UNIQUE,
    Marka TEXT NOT NULL,
    Model TEXT NOT NULL,
    Yil INTEGER NOT NULL,
    RenkKodu TEXT NOT NULL,
    Aciklama TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS Satislar (
    Id INTEGER PRIMARY KEY,
    HesapId INTEGER NOT NULL REFERENCES Hesaplar(Id),
    AracId INTEGER REFERENCES MusteriAraclari(Id) ON DELETE SET NULL,
    Tarih TEXT NOT NULL,
    Maliyet TEXT NOT NULL,
    KdvOrani TEXT NOT NULL,
    Fiyat TEXT NOT NULL,
    StokDustu INTEGER NOT NULL,
    Iptal INTEGER NOT NULL DEFAULT 0
);
CREATE INDEX IF NOT EXISTS SatislarTarih ON Satislar (Tarih);";

    private const string KatalogSilme = @"
DROP TABLE IF EXISTS ModelRenkleri;
DROP TABLE IF EXISTS FormulSatirlari;
DROP TABLE IF EXISTS Bilesenler;
DROP TABLE IF EXISTS BoyaUrunleri;
DROP TABLE IF EXISTS BoyaMarkalari;
DROP TABLE IF EXISTS Renkler;
DROP TABLE IF EXISTS AracModelleri;
DROP TABLE IF EXISTS Markalar;";

    private const string KatalogSemasi = @"
CREATE TABLE Markalar (
    Id INTEGER PRIMARY KEY,
    Ad TEXT NOT NULL UNIQUE
);
CREATE TABLE AracModelleri (
    Id INTEGER PRIMARY KEY,
    MarkaId INTEGER NOT NULL REFERENCES Markalar(Id),
    Ad TEXT NOT NULL,
    BaslangicYili INTEGER NOT NULL,
    BitisYili INTEGER NOT NULL,
    UNIQUE (MarkaId, Ad)
);
CREATE TABLE Renkler (
    Id INTEGER PRIMARY KEY,
    MarkaId INTEGER NOT NULL REFERENCES Markalar(Id),
    Kod TEXT NOT NULL,
    Ad TEXT NOT NULL,
    HexRenk TEXT NOT NULL,
    BaslangicYili INTEGER NOT NULL,
    BitisYili INTEGER NOT NULL,
    UNIQUE (MarkaId, Kod)
);
CREATE TABLE ModelRenkleri (
    ModelId INTEGER NOT NULL REFERENCES AracModelleri(Id),
    Kod TEXT NOT NULL COLLATE NOCASE,
    Ad TEXT NOT NULL,
    IlkYil INTEGER NOT NULL,
    SonYil INTEGER NOT NULL CHECK (SonYil >= IlkYil),
    Kaynak TEXT NOT NULL,
    PRIMARY KEY (ModelId, Kod, IlkYil)
) WITHOUT ROWID;
CREATE TABLE BoyaMarkalari (
    Id INTEGER PRIMARY KEY,
    Ad TEXT NOT NULL UNIQUE
);
CREATE TABLE BoyaUrunleri (
    Id INTEGER PRIMARY KEY,
    BoyaMarkaId INTEGER NOT NULL REFERENCES BoyaMarkalari(Id),
    Numara TEXT NOT NULL,
    Ad TEXT NOT NULL,
    UNIQUE (BoyaMarkaId, Numara)
);
CREATE TABLE FormulSatirlari (
    RenkId INTEGER NOT NULL REFERENCES Renkler(Id),
    UrunId INTEGER NOT NULL REFERENCES BoyaUrunleri(Id),
    LitreBasinaGram INTEGER NOT NULL CHECK (LitreBasinaGram > 0),
    PRIMARY KEY (RenkId, UrunId)
);";
}
