using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class MusteriTestleri : IDisposable
{
    private readonly string _dosya = Path.GetTempFileName();
    private readonly Veritabani _db;
    private readonly MusteriServisi _servis;

    public MusteriTestleri()
    {
        _db = new Veritabani(_dosya);
        _db.Hazirla();
        _servis = new MusteriServisi(_db);
    }

    private MusteriAraci Ekle()
    {
        var arac = new MusteriAraci { Plaka = "34 abc-12", AdSoyad = "İpek Test", Telefon = "555 123-45" };
        Assert.True(_servis.Kaydet(arac).Basarili);
        Assert.True(arac.Id > 0 && arac.MusteriId > 0);
        return arac;
    }

    [Fact]
    public void PlakaDuzenlenirVeTekrarKaydedilemez()
    {
        Assert.Equal("34ABC12", Ekle().Plaka);
        var tekrar = new MusteriAraci { Plaka = "34-ABC12", AdSoyad = "Test" };
        Assert.False(_servis.Kaydet(tekrar).Basarili);
        Assert.Single(_servis.Ara(""));
        Assert.Equal(0, tekrar.Id);
    }

    [Theory]
    [InlineData("X")]
    [InlineData("1234567890123456")]
    [InlineData("A/B")]
    public void GecersizPlakaReddedilir(string plaka)
    {
        Assert.False(_servis.Kaydet(new MusteriAraci { AdSoyad = "Test", Plaka = plaka }).Basarili);
    }

    [Fact]
    public void AramaVeDuzenleme()
    {
        var arac = Ekle();
        foreach (string arama in new[] { "34-ab", "ipek", "555123", "123 45" })
        {
            Assert.Equal(arac.Id, Assert.Single(_servis.Ara(arama)).Id);
        }
        arac.Plaka = "B-Q7";
        Assert.True(_servis.Kaydet(arac).Basarili);
        Assert.Empty(_servis.Ara("34abc"));
        Assert.Equal("BQ7", Assert.Single(_servis.Ara("")).Plaka);
    }

    [Fact]
    public void SonAracSilineneKadarMusteriKalir()
    {
        var ilk = Ekle();
        var ikinci = new MusteriAraci { MusteriId = ilk.MusteriId, AdSoyad = ilk.AdSoyad, Plaka = "AB" };
        Assert.True(_servis.Kaydet(ikinci).Basarili);
        Assert.True(_servis.Sil(ilk.Id));
        Assert.Equal(ikinci.Id, Assert.Single(_servis.Ara("")).Id);
        Assert.True(_servis.Sil(ikinci.Id));
        using var db = _db.BaglantiAc();
        using var sorgu = db.CreateCommand();
        sorgu.CommandText = "SELECT COUNT(*) FROM Musteriler";
        Assert.Equal(0L, sorgu.ExecuteScalar());
    }

    [Fact]
    public void AracSilininceSatisAracsizKalir()
    {
        var arac = Ekle();
        var kullanici = new KullaniciServisi(_db);
        kullanici.UyeOl("Test", "test", "deneme");
        int id = kullanici.GirisYap("test", "deneme")!.Id;
        var hesap = new HesapKaydi { Tarih = DateTime.Now, Litre = 1 };
        new GecmisServisi(_db).Kaydet(id, hesap, new List<KarisimSatiri> { new KarisimSatiri { Gram = 5 } });
        using var db = _db.BaglantiAc();
        using var sorgu = db.CreateCommand();
        sorgu.CommandText = @"INSERT INTO Satislar(HesapId, AracId, Tarih, Maliyet, KdvOrani, Fiyat, StokDustu)
            VALUES($hesap,$arac,$tarih,'10','20','15',0)";
        sorgu.Parameters.AddWithValue("$hesap", hesap.Id);
        sorgu.Parameters.AddWithValue("$arac", arac.Id);
        sorgu.Parameters.AddWithValue("$tarih", DateTime.Now);
        sorgu.ExecuteNonQuery();
        Assert.True(_servis.Sil(arac.Id));
        Assert.Empty(_servis.Ara(""));
        sorgu.Parameters.Clear();
        sorgu.CommandText = "SELECT COUNT(*) FROM Satislar WHERE AracId IS NULL";
        Assert.Equal(1L, sorgu.ExecuteScalar());
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_dosya);
    }
}
