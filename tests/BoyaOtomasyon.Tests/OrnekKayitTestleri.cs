using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class OrnekKayitTestleri : IDisposable
{
    private readonly string _dosya = Path.GetTempFileName();
    private readonly Veritabani _db;
    private readonly int _kullanici;

    public OrnekKayitTestleri()
    {
        _db = new Veritabani(_dosya);
        _db.Hazirla();
        KullaniciServisi kullanicilar = new KullaniciServisi(_db);
        kullanicilar.UyeOl("Test", "test", "deneme");
        _kullanici = kullanicilar.GirisYap("test", "deneme")!.Id;
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 12)]
    [InlineData(31, 23)]
    public void BosProgramaYuklenirVeHerSayfaDolar(int gun, int saat)
    {
        DateTime simdi = new DateTime(2026, 12, gun, saat, 0, 0);
        OrnekKayitServisi ornek = new OrnekKayitServisi(_db);
        Assert.True(ornek.Bos());
        Assert.True(ornek.Yukle(_kullanici, simdi).Basarili);
        Assert.False(ornek.Bos());

        Ozet ozet = new OzetServisi(_db).Getir(simdi);
        Assert.Equal(6, ozet.Adet);
        Assert.True(ozet.Satis > 0 && ozet.Kar > 0 && ozet.OncekiAySatis > 0);
        Assert.NotEmpty(ozet.Renkler);
        Assert.NotEmpty(ozet.AzalanBoyalar);
        foreach (Satis satis in ozet.SonSatislar)
        {
            Assert.True(satis.Tarih <= simdi);
        }
        Assert.Equal(5, new MusteriServisi(_db).Ara("").Count);
        Assert.Equal(10, new GecmisServisi(_db).Listele(_kullanici).Count);
        foreach (BoyaMarkasi boya in new BoyaServisi(_db).BoyaMarkalariniGetir())
        {
            foreach (StokKalemi kalem in new StokServisi(_db).Listele(boya.Ad))
            {
                Assert.True(kalem.Gram > 0 && kalem.KiloFiyati > 0, kalem.UrunNumarasi);
            }
        }
    }

    [Fact]
    public void KayitVarkenHicbirSeyEklenmez()
    {
        MusteriAraci arac = new MusteriAraci();
        arac.AdSoyad = "Gerçek Müşteri";
        arac.Plaka = "34ABC12";
        arac.Marka = "Toyota";
        arac.Model = "Corolla";
        arac.Yil = 2020;
        Assert.True(new MusteriServisi(_db).Kaydet(arac).Basarili);

        Assert.False(new OrnekKayitServisi(_db).Yukle(_kullanici, DateTime.Now).Basarili);
        Assert.Single(new MusteriServisi(_db).Ara(""));
        Assert.Empty(new GecmisServisi(_db).Listele(_kullanici));
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_dosya);
    }
}