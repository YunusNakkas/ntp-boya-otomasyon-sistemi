using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class ServisTestleri : IDisposable
{
    private readonly string _dosya;
    private readonly Veritabani _veritabani;
    private readonly KullaniciServisi _kullanicilar;
    private readonly AracServisi _araclar;
    private readonly BoyaServisi _boyalar;

    public ServisTestleri()
    {
        _dosya = Path.Combine(Path.GetTempPath(), "boya-test-" + Guid.NewGuid() + ".db");
        _veritabani = new Veritabani(_dosya);
        _veritabani.Hazirla();
        _kullanicilar = new KullaniciServisi(_veritabani);
        _araclar = new AracServisi(_veritabani);
        _boyalar = new BoyaServisi(_veritabani);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_dosya);
    }

    private int MarkaId(string ad)
    {
        foreach (Marka marka in _araclar.MarkalariGetir())
        {
            if (marka.Ad == ad)
            {
                return marka.Id;
            }
        }
        throw new InvalidOperationException("Marka yok: " + ad);
    }

    [Fact]
    public void UyeOlanKullaniciGirisYapabilir()
    {
        Assert.True(_kullanicilar.UyeOl("Test Kişi", " Deneme ", "parola1").Basarili);

        Kullanici? kullanici = _kullanicilar.GirisYap("DENEME", "parola1");

        Assert.NotNull(kullanici);
        Assert.Equal("Test Kişi", kullanici.AdSoyad);
    }

    [Fact]
    public void YanlisBilgiyleGirisYapilamaz()
    {
        _kullanicilar.UyeOl("Test Kişi", "deneme", "parola1");

        Assert.Null(_kullanicilar.GirisYap("deneme", "Parola1"));
        Assert.Null(_kullanicilar.GirisYap("olmayan", "parola1"));
        Assert.Null(_kullanicilar.GirisYap("' OR 1=1 --", "parola1"));
    }

    [Fact]
    public void AyniKullaniciAdiIkinciKezAlinamaz()
    {
        _kullanicilar.UyeOl("Birinci", "deneme", "parola1");

        Assert.False(_kullanicilar.UyeOl("İkinci", "Deneme", "parola2").Basarili);
    }

    [Theory]
    [InlineData("", "deneme", "parola1")]
    [InlineData("Test", "ab", "parola1")]
    [InlineData("Test", "deneme", "12345")]
    public void EksikBilgiyleUyeOlunamaz(string adSoyad, string kullaniciAdi, string parola)
    {
        Assert.False(_kullanicilar.UyeOl(adSoyad, kullaniciAdi, parola).Basarili);
    }

    [Fact]
    public void HazirlaTekrarCagrilincaVeriCogalmaz()
    {
        int once = _araclar.MarkalariGetir().Count;

        _veritabani.Hazirla();

        Assert.Equal(5, once);
        Assert.Equal(once, _araclar.MarkalariGetir().Count);
    }

    [Fact]
    public void HerAracYilindaBirdenFazlaRenkVeFormulVardir()
    {
        foreach (Marka marka in _araclar.MarkalariGetir())
        {
            List<AracModeli> modeller = _araclar.ModelleriGetir(marka.Id);
            Assert.NotEmpty(modeller);
            foreach (AracModeli model in modeller)
            {
                foreach (int yil in _araclar.YillariGetir(model))
                {
                    Assert.True(_boyalar.RenkleriGetir(marka.Id, yil).Count > 1);
                }
            }
            foreach (Renk renk in _boyalar.RenkleriGetir(marka.Id, 2020))
            {
                Assert.True(_boyalar.Hesapla(renk.Id, 1m).Count > 1);
            }
        }
    }

    [Fact]
    public void RenkKoduYilaGoreSuzulurVeHarfDuyarsizBulunur()
    {
        int volkswagen = MarkaId("Volkswagen");

        Assert.Equal("LH5X", _boyalar.RenkBul(volkswagen, 2020, " lh5x ")?.Kod);
        Assert.Null(_boyalar.RenkBul(volkswagen, 2010, "LH5X"));
        Assert.Null(_boyalar.RenkBul(volkswagen, 2020, "249"));
    }

    [Fact]
    public void GramlarLitreyeGoreHesaplanir()
    {
        Renk? renk = _boyalar.RenkBul(MarkaId("Fiat"), 2020, "249");
        Assert.NotNull(renk);

        List<KarisimSatiri> satirlar = _boyalar.Hesapla(renk.Id, 2.5m);

        Assert.Equal(4, satirlar.Count);
        Assert.Equal("BYZ", satirlar[0].BilesenKodu);
        Assert.Equal(2050m, satirlar[0].Gram);
        Assert.Equal(675m, satirlar[1].Gram);
        Assert.Equal(15m, satirlar[2].Gram);
        Assert.Equal(10m, satirlar[3].Gram);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public void GecersizLitreKabulEdilmez(int litre)
    {
        void Hesapla()
        {
            _boyalar.Hesapla(1, litre);
        }

        Assert.Throws<ArgumentOutOfRangeException>(Hesapla);
    }
}
