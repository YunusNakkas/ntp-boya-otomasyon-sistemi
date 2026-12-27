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

    [Fact]
    public void KodAramasiAracSecmedenTumMarkalariTarar()
    {
        List<KodEslesmesi> sonuc = _boyalar.KoduAra(" 369 ");
        HashSet<string> markalar = new HashSet<string>();
        foreach (KodEslesmesi kayit in sonuc)
        {
            Assert.Equal("369", kayit.Kod);
            markalar.Add(kayit.Marka);
        }
        Assert.Contains("Renault", markalar);
        Assert.Contains("Dacia", markalar);
        Assert.NotEmpty(_boyalar.KoduAra(" 356b "));
        Assert.NotEmpty(_boyalar.KoduAra("040"));
        Assert.Empty(_boyalar.KoduAra(" "));
        Assert.Empty(_boyalar.KoduAra("%' OR 1=1 --"));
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

        Assert.True(once >= 30);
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
        Assert.True(_araclar.MarkalariGetir().Count >= 30);
    }

    [Fact]
    public void OrnekFormullerHerIkiBoyaMarkasindaGecerli()
    {
        List<BoyaMarkasi> boyalar = _boyalar.BoyaMarkalariniGetir();
        Assert.Equal(2, boyalar.Count);

        int formulSayisi = 0;
        foreach (Marka marka in _araclar.MarkalariGetir())
        {
            Assert.NotEmpty(_araclar.ModelleriGetir(marka.Id));
            List<Renk> renkler = _boyalar.RenkleriGetir(marka.Id, 2012);
            foreach (Renk renk in renkler)
            {
                // Ada göre üretilenler AdaGoreFormulTestleri içinde sınanır.
                if (renk.Id == 0)
                {
                    continue;
                }
                formulSayisi++;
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
        Assert.Equal(63, formulSayisi);
    }

    private List<Renk> Liste(string marka, string ad, int yil)
    {
        AracModeli? model = AracServisi.ModelBul(_araclar.ModelleriGetir(MarkaId(marka)), ad);
        Assert.NotNull(model);
        return _boyalar.ModelRenkleriGetir(model, yil);
    }

    [Fact]
    public void ModelVeYilBirlikteFiltrelenir()
    {
        AracModeli? model = AracServisi.ModelBul(_araclar.ModelleriGetir(MarkaId("Fiat")), "Egea");
        Assert.NotNull(model);
        List<int> yillar = _araclar.YillariGetir(model);
        Assert.Contains(2020, yillar);
        Assert.DoesNotContain(2015, yillar);
        Assert.Contains(2015, _araclar.KatalogYillari(model.MarkaId, null));
        List<Renk> egea = Liste("Fiat", "Egea", 2020);
        Assert.NotNull(BoyaServisi.RenkBul(egea, "249"));
        Assert.Null(BoyaServisi.RenkBul(egea, "356B"));
        Renk? doblo = BoyaServisi.RenkBul(Liste("Fiat", "Doblo", 2020), " 356b ");
        Assert.NotNull(doblo);
        Assert.Contains("/2020/doblo/", doblo.Kaynak);
        Assert.Equal(0, doblo.Id);
        Assert.True(doblo.FormulAdaGore);
        Assert.Empty(_boyalar.Hesapla(doblo.Id, 1, 1m));
        Assert.Null(BoyaServisi.RenkBul(egea, "417"));
        Assert.NotNull(BoyaServisi.RenkBul(Liste("Fiat", "Egea", 2023), "417"));
        Assert.Empty(Liste("Fiat", "Egea", 2014));
    }

    [Fact]
    public void KaynakliKodlardaBastakiSifirVeOrnekFormulKorunur()
    {
        List<Renk> renkler = Liste("Toyota", "Corolla", 2020);
        Renk? beyaz = BoyaServisi.RenkBul(renkler, "040");
        Assert.NotNull(beyaz);
        Assert.True(beyaz.OrnekFormulVar);
        Assert.False(beyaz.FormulAdaGore);
        Assert.NotEmpty(beyaz.Kaynak);
        Assert.NotEmpty(_boyalar.Hesapla(beyaz.Id, 1, 2m));
        Assert.NotNull(BoyaServisi.RenkBul(Liste("Renault", "Clio", 2020), "369"));
        Assert.NotNull(BoyaServisi.RenkBul(Liste("Volkswagen", "Golf", 2020), "lc9x"));
    }

    [Fact]
    public void KatalogdaCakisanYilAraligiYoktur()
    {
        using SqliteConnection db = _veritabani.BaglantiAc();
        using SqliteCommand say = db.CreateCommand();
        say.CommandText = @"SELECT COUNT(DISTINCT ModelId), COUNT(DISTINCT Kod),
                              SUM(CASE WHEN IlkYil <= onceki THEN 1 ELSE 0 END)
                           FROM (SELECT *, MAX(SonYil) OVER (PARTITION BY ModelId, Kod
                                 ORDER BY IlkYil ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING) AS onceki
                                 FROM ModelRenkleri)";
        using SqliteDataReader sonuc = say.ExecuteReader();
        Assert.True(sonuc.Read());
        Assert.True(sonuc.GetInt32(0) >= 500);
        Assert.True(sonuc.GetInt32(1) >= 5000);
        Assert.Equal(0, sonuc.GetInt32(2));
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
        Assert.Null(_boyalar.RenkBul(honda, 1993, "NH578"));
        Renk? yeni = _boyalar.RenkBul(honda, 2020, "NH578");
        Assert.NotNull(yeni);
        Assert.True(yeni.FormulAdaGore);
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
