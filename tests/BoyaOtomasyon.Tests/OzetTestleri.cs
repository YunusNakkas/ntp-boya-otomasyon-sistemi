using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class OzetTestleri : IDisposable
{
    private readonly string _dosya = Path.GetTempFileName();
    private readonly Veritabani _db;
    private readonly OzetServisi _ozet;
    private readonly SatisServisi _satislar;
    private readonly GecmisServisi _gecmis;
    private readonly int _kullanici;
    private readonly DateTime _gun = new DateTime(2024, 2, 15);

    public OzetTestleri()
    {
        _db = new Veritabani(_dosya);
        _db.Hazirla();
        _ozet = new OzetServisi(_db);
        _satislar = new SatisServisi(_db);
        _gecmis = new GecmisServisi(_db);
        var kullanicilar = new KullaniciServisi(_db);
        kullanicilar.UyeOl("Test", "test", "deneme");
        _kullanici = kullanicilar.GirisYap("test", "deneme")!.Id;
    }

    private int Sat(DateTime tarih, string kod = "040", decimal litre = 1, decimal tutar = 120)
    {
        var hesap = new HesapKaydi
        {
            Marka = "Toyota", Yil = 2020, RenkKodu = kod, RenkAdi = "Super White",
            Tarih = tarih, Litre = litre, BoyaMarkasi = "Standox Standoblue"
        };
        var satirlar = new List<KarisimSatiri> { new KarisimSatiri { UrunNumarasi = "MIX 151", Gram = 10 } };
        _gecmis.Kaydet(_kullanici, hesap, satirlar);
        var satis = new Satis { HesapId = hesap.Id, Tarih = tarih, Fiyat = tutar, Maliyet = 60, KdvOrani = 20 };
        Assert.True(_satislar.Kaydet(satis, satirlar).Basarili);
        return satis.Id;
    }

    [Fact]
    public void SatisOlmadanHerGunSifirdir()
    {
        var sonuc = _ozet.Getir(_gun);
        Assert.Equal(29, sonuc.Gunler.Count);
        foreach (var gun in sonuc.Gunler)
        {
            Assert.Equal(0m, gun.Tutar);
        }
        Assert.Empty(sonuc.Renkler);
        Assert.Empty(sonuc.SonSatislar);
        Assert.Empty(sonuc.AzalanBoyalar);
    }

    [Fact]
    public void AySinirlariVeOncekiAy()
    {
        Sat(new DateTime(2023, 12, 31));
        Sat(new DateTime(2024, 1, 1), tutar: 72);
        Sat(new DateTime(2024, 1, 31, 23, 59, 59));
        Sat(new DateTime(2024, 2, 1));
        Sat(new DateTime(2024, 2, 29, 23, 59, 59));
        int son = Sat(new DateTime(2024, 3, 1));
        var sonuc = _ozet.Getir(_gun);
        Assert.Equal(192m, sonuc.OncekiAySatis);
        Assert.Equal(240m, sonuc.Satis);
        Assert.Equal(80m, sonuc.Kar);
        Assert.Equal(2, sonuc.Adet);
        Assert.Equal(120m, sonuc.Gunler[0].Tutar);
        Assert.Equal(120m, sonuc.Gunler[28].Tutar);
        Assert.Equal(son, sonuc.SonSatislar[0].Id);
        var renk = Assert.Single(sonuc.Renkler);
        Assert.Equal(2m, renk.Litre);
        Assert.Matches("^#[0-9A-Fa-f]{6}$", renk.HexRenk);
    }

    [Fact]
    public void IptallerToplamlaraGirmez()
    {
        Assert.True(_satislar.IptalEt(Sat(_gun)).Basarili);
        Assert.True(_satislar.IptalEt(Sat(_gun.AddMonths(-1))).Basarili);
        var sonuc = _ozet.Getir(_gun);
        Assert.Equal(0, sonuc.Adet);
        Assert.Equal(0m, sonuc.Satis);
        Assert.Equal(0m, sonuc.OncekiAySatis);
        Assert.Equal(0m, sonuc.Kar);
        Assert.Equal(0m, sonuc.Gunler[14].Tutar);
        Assert.Empty(sonuc.Renkler);
    }

    [Fact]
    public void IlkBesRenkVeKalanLitreler()
    {
        int son = 0;
        for (int i = 1; i <= 9; i++)
        {
            son = Sat(_gun, "TEST" + i, i);
        }
        var sonuc = _ozet.Getir(_gun);
        Assert.Equal(8, sonuc.SonSatislar.Count);
        Assert.Equal(son, sonuc.SonSatislar[0].Id);
        Assert.Equal(6, sonuc.Renkler.Count);
        Assert.Equal(9m, sonuc.Renkler[0].Litre);
        Assert.Empty(sonuc.Renkler[0].HexRenk);
        Assert.Equal("Diğer", sonuc.Renkler[5].Renk);
        Assert.Equal(10m, sonuc.Renkler[5].Litre);
    }

    [Fact]
    public void TumMarkalardaEsigeInenBoyalar()
    {
        var stok = new StokServisi(_db);
        var kalemler = new List<StokKalemi>();
        foreach (var marka in new BoyaServisi(_db).BoyaMarkalariniGetir())
        {
            var kalem = stok.Listele(marka.Ad)[0];
            kalem.Gram = kalem.UyariGram = 50;
            kalemler.Add(kalem);
        }
        Assert.NotEmpty(kalemler);
        Assert.True(stok.Kaydet(kalemler).Basarili);
        Assert.Equal(kalemler.Count, _ozet.Getir(_gun).AzalanBoyalar.Count);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_dosya);
    }
}
