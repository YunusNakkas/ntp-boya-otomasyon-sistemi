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

        Assert.Equal(13, once);
        Assert.Equal(once, _araclar.MarkalariGetir().Count);
    }

    [Fact]
    public void EskiKatalogYenilenirKullanicilarKorunur()
    {
        _kullanicilar.UyeOl("Test Kişi", "deneme", "parola1");
        using (SqliteConnection baglanti = _veritabani.BaglantiAc())
        using (SqliteCommand komut = baglanti.CreateCommand())
        {
            // İlk sürümün katalog tablosu ve sürüm numarası.
            komut.CommandText = @"CREATE TABLE Bilesenler (Kod TEXT PRIMARY KEY, Ad TEXT);
                                  PRAGMA user_version = 0;";
            komut.ExecuteNonQuery();
        }

        _veritabani.Hazirla();

        Assert.NotNull(_kullanicilar.GirisYap("deneme", "parola1"));
        Assert.Equal(13, _araclar.MarkalariGetir().Count);
    }

    [Fact]
    public void HerRenginHerBoyaMarkasindaAyniToplamliFormuluVardir()
    {
        List<BoyaMarkasi> boyalar = _boyalar.BoyaMarkalariniGetir();
        Assert.Equal(2, boyalar.Count);

        foreach (Marka marka in _araclar.MarkalariGetir())
        {
            Assert.True(_araclar.ModelleriGetir(marka.Id).Count >= 8, marka.Ad);
            List<Renk> renkler = _boyalar.RenkleriGetir(marka.Id, 2012);
            Assert.True(renkler.Count >= 3, marka.Ad);
            foreach (Renk renk in renkler)
            {
                foreach (BoyaMarkasi boya in boyalar)
                {
                    decimal toplam = 0;
                    foreach (KarisimSatiri satir in _boyalar.Hesapla(renk.Id, boya.Id, 1m))
                    {
                        toplam += satir.Gram;
                    }
                    Assert.True(toplam >= 990 && toplam <= 1110,
                        marka.Ad + " " + renk.Kod + " " + boya.Ad + ": " + toplam);
                }
            }
        }
    }

    [Theory]
    [InlineData("fiat", "Fiat")]
    [InlineData(" FİAT ", "Fiat")]
    [InlineData("FIAT", "Fiat")]
    [InlineData("fıat", "Fiat")]
    [InlineData("Citroën", "Citroen")]
    [InlineData("fia", null)]
    [InlineData("", null)]
    public void ElleYazilanMarkaBulunur(string yazilan, string? beklenen)
    {
        Assert.Equal(beklenen, AracServisi.MarkaBul(_araclar.MarkalariGetir(), yazilan)?.Ad);
    }

    [Fact]
    public void ElleYazilanModelBulunur()
    {
        List<AracModeli> modeller = _araclar.ModelleriGetir(MarkaId("Hyundai"));

        Assert.Equal("i20", AracServisi.ModelBul(modeller, "İ20")?.Ad);
        Assert.Null(AracServisi.ModelBul(modeller, "Egea"));
    }

    [Fact]
    public void RenkKoduYilaGoreSuzulurVeHarfDuyarsizBulunur()
    {
        int honda = MarkaId("Honda");

        Assert.Equal("NH578", _boyalar.RenkBul(honda, 2010, " nh578 ")?.Kod);
        Assert.Null(_boyalar.RenkBul(honda, 2020, "NH578"));
        Assert.Null(_boyalar.RenkBul(honda, 2010, "249"));
    }

    [Fact]
    public void GramlarLitreyeVeBoyaMarkasinaGoreHesaplanir()
    {
        Renk? renk = _boyalar.RenkBul(MarkaId("Fiat"), 2020, "249");
        Assert.NotNull(renk);
        List<BoyaMarkasi> boyalar = _boyalar.BoyaMarkalariniGetir();

        List<KarisimSatiri> standox = _boyalar.Hesapla(renk.Id, boyalar[0].Id, 2.5m);
        List<KarisimSatiri> duxone = _boyalar.Hesapla(renk.Id, boyalar[1].Id, 1m);

        Assert.Equal(4, standox.Count);
        Assert.Equal("MIX 151", standox[0].UrunNumarasi);
        Assert.Equal(2050m, standox[0].Gram);
        Assert.Equal(10m, standox[3].Gram);
        Assert.Equal("DX701", duxone[0].UrunNumarasi);
        Assert.Equal(820m, duxone[0].Gram);
    }

    [Fact]
    public void FormulYoksaBosListeDoner()
    {
        Assert.Empty(_boyalar.Hesapla(999999, 1, 1m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(0.09)]
    [InlineData(100.01)]
    [InlineData(101)]
    public void GecersizLitreKabulEdilmez(double litre)
    {
        void Hesapla()
        {
            _boyalar.Hesapla(1, 1, (decimal)litre);
        }

        Assert.Throws<ArgumentOutOfRangeException>(Hesapla);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(100)]
    public void SinirdakiLitreKabulEdilir(double litre)
    {
        Renk? renk = _boyalar.RenkBul(MarkaId("Toyota"), 2020, "040");
        Assert.NotNull(renk);
        int boyaMarkaId = _boyalar.BoyaMarkalariniGetir()[0].Id;
        Assert.NotEmpty(_boyalar.Hesapla(renk.Id, boyaMarkaId, (decimal)litre));
    }
}
