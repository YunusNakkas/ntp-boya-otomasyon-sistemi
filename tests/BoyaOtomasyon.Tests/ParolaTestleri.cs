using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class ParolaTestleri : IDisposable
{
    private readonly string _dosya = Path.GetTempFileName();
    private readonly KullaniciServisi _servis;
    private readonly int _id;

    public ParolaTestleri()
    {
        var db = new Veritabani(_dosya);
        db.Hazirla();
        _servis = new KullaniciServisi(db);
        Assert.True(_servis.UyeOl("Test", "test", "ilk123").Basarili);
        _id = _servis.GirisYap("test", "ilk123")!.Id;
    }

    [Fact]
    public void DegisimdenSonraYalnizYeniParolaGecerlidir()
    {
        Assert.True(_servis.ParolaDegistir(_id, "ilk123", "son456").Basarili);
        Assert.Null(_servis.GirisYap("test", "ilk123"));
        Assert.Equal(_id, _servis.GirisYap("test", "son456")!.Id);
    }

    [Theory]
    [InlineData("yanlis", "son456")]
    [InlineData("ilk123", "12345")]
    public void HataliGiristeEskiParolaKorunur(string eski, string yeni)
    {
        Assert.False(_servis.ParolaDegistir(_id, eski, yeni).Basarili);
        Assert.NotNull(_servis.GirisYap("test", "ilk123"));
        Assert.Null(_servis.GirisYap("test", yeni));
    }

    [Fact]
    public void DigerKullanicininParolasiKorunur()
    {
        Assert.True(_servis.UyeOl("Test 2", "ikinci", "ilk123").Basarili);
        Assert.True(_servis.ParolaDegistir(_id, "ilk123", "son456").Basarili);
        Assert.NotNull(_servis.GirisYap("ikinci", "ilk123"));
        Assert.Null(_servis.GirisYap("ikinci", "son456"));
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_dosya);
    }
}
