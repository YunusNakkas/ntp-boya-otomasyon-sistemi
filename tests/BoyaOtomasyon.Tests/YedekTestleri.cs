using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class YedekTestleri : IDisposable
{
    private readonly string _klasor = Directory.CreateTempSubdirectory("boya-test-").FullName;
    private readonly string _ana;
    private readonly string _yol;
    private readonly YedekServisi _servis;
    private readonly KullaniciServisi _kullanicilar;

    public YedekTestleri()
    {
        _ana = Path.Combine(_klasor, "boya.db");
        _yol = Path.Combine(_klasor, "yedek.db");
        var db = new Veritabani(_ana);
        db.Hazirla();
        _servis = new YedekServisi(db);
        _kullanicilar = new KullaniciServisi(db);
        Assert.True(_kullanicilar.UyeOl("Test", "test", "deneme").Basarili);
    }

    [Fact]
    public void GeriYuklemeOncekiVerileriAyricaKorur()
    {
        Assert.True(_servis.Yedekle(_yol).Basarili);
        Assert.True(_kullanicilar.UyeOl("Yeni", "yeni", "deneme").Basarili);
        Assert.True(_servis.GeriYukle(_yol).Basarili);
        Assert.NotNull(_kullanicilar.GirisYap("test", "deneme"));
        Assert.Null(_kullanicilar.GirisYap("yeni", "deneme"));
        string onceki = Assert.Single(Directory.GetFiles(_klasor, "geri-yukleme-oncesi-*.db"));
        var yedek = new KullaniciServisi(new Veritabani(onceki));
        Assert.NotNull(yedek.GirisYap("yeni", "deneme"));
    }

    [Fact]
    public void BozukVeYabanciDosyaReddedilir()
    {
        File.WriteAllText(_yol, "geçersiz");
        Assert.False(_servis.GeriYukle(_yol).Basarili);
        File.Delete(_yol);
        using (var db = new SqliteConnection("Data Source=" + _yol + ";Pooling=False"))
        {
            db.Open();
            using var sql = db.CreateCommand();
            sql.CommandText = "CREATE TABLE Diger (Id INTEGER)";
            sql.ExecuteNonQuery();
        }
        Assert.False(_servis.GeriYukle(_yol).Basarili);
        Assert.NotNull(_kullanicilar.GirisYap("test", "deneme"));
    }

    [Fact]
    public void AnaDosyaYedekOlarakSecilemez()
    {
        Assert.False(_servis.Yedekle(_ana).Basarili);
        Assert.False(_servis.GeriYukle(_ana).Basarili);
        Assert.NotNull(_kullanicilar.GirisYap("test", "deneme"));
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        Directory.Delete(_klasor, true);
    }
}
