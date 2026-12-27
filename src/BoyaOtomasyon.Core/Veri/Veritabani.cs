using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Veri;

public class Veritabani
{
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

    /// <summary>Tabloları oluşturur; veritabanı boşsa örnek verileri ekler.</summary>
    public void Hazirla()
    {
        using SqliteConnection baglanti = BaglantiAc();
        using SqliteTransaction islem = baglanti.BeginTransaction();

        Calistir(baglanti, islem, Sema);

        using SqliteCommand sayac = baglanti.CreateCommand();
        sayac.Transaction = islem;
        sayac.CommandText = "SELECT COUNT(*) FROM Markalar";
        long markaSayisi = Convert.ToInt64(sayac.ExecuteScalar());

        if (markaSayisi == 0)
        {
            OrnekVeri.Ekle(baglanti, islem);
        }

        islem.Commit();
    }

    internal static void Calistir(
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
        komut.ExecuteNonQuery();
    }

    private const string Sema = @"
CREATE TABLE IF NOT EXISTS Kullanicilar (
    Id INTEGER PRIMARY KEY,
    AdSoyad TEXT NOT NULL,
    KullaniciAdi TEXT NOT NULL UNIQUE,
    ParolaOzeti BLOB NOT NULL,
    ParolaTuzu BLOB NOT NULL
);
CREATE TABLE IF NOT EXISTS Markalar (
    Id INTEGER PRIMARY KEY,
    Ad TEXT NOT NULL UNIQUE
);
CREATE TABLE IF NOT EXISTS AracModelleri (
    Id INTEGER PRIMARY KEY,
    MarkaId INTEGER NOT NULL REFERENCES Markalar(Id),
    Ad TEXT NOT NULL,
    BaslangicYili INTEGER NOT NULL,
    BitisYili INTEGER NOT NULL,
    UNIQUE (MarkaId, Ad)
);
CREATE TABLE IF NOT EXISTS Renkler (
    Id INTEGER PRIMARY KEY,
    MarkaId INTEGER NOT NULL REFERENCES Markalar(Id),
    Kod TEXT NOT NULL,
    Ad TEXT NOT NULL,
    HexRenk TEXT NOT NULL,
    BaslangicYili INTEGER NOT NULL,
    BitisYili INTEGER NOT NULL,
    UNIQUE (MarkaId, Kod)
);
CREATE TABLE IF NOT EXISTS Bilesenler (
    Kod TEXT PRIMARY KEY,
    Ad TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS FormulSatirlari (
    RenkId INTEGER NOT NULL REFERENCES Renkler(Id),
    BilesenKodu TEXT NOT NULL REFERENCES Bilesenler(Kod),
    LitreBasinaGram INTEGER NOT NULL CHECK (LitreBasinaGram > 0),
    PRIMARY KEY (RenkId, BilesenKodu)
);";
}
