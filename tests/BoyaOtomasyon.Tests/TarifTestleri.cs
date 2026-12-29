using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class TarifTestleri : IDisposable
{
    private const string Standox = "Standox Standoblue";
    private readonly string _dosya = Path.Combine(Path.GetTempPath(), "boya-tarif-" + Guid.NewGuid() + ".db");
    private readonly Veritabani _veritabani;
    private readonly TarifServisi _tarifler;
    private readonly BoyaServisi _boyalar;

    public TarifTestleri()
    {
        _veritabani = new Veritabani(_dosya);
        _veritabani.Hazirla();
        _tarifler = new TarifServisi(_veritabani);
        _boyalar = new BoyaServisi(_veritabani);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_dosya);
    }

    private static Tarif Ornek(string kod, params (string Numara, decimal Gram)[] satirlar)
    {
        Tarif tarif = new Tarif();
        tarif.Marka = "Toyota";
        tarif.Kod = kod;
        tarif.Ad = "Deneme rengi";
        tarif.BoyaMarkasi = Standox;
        foreach ((string numara, decimal gram) in satirlar)
        {
            KarisimSatiri satir = new KarisimSatiri();
            satir.UrunNumarasi = numara;
            satir.Gram = gram;
            tarif.Satirlar.Add(satir);
        }
        return tarif;
    }

    private void SqlCalistir(string sql)
    {
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText = sql;
        komut.ExecuteNonQuery();
    }

    [Fact]
    public void KaydedilenTarifOkunurVeLitreyeCevrilir()
    {
        Assert.True(_tarifler.Kaydet(Ornek(" 040 ", ("MIX 152", 12.5m), ("MIX 151", 900m), ("MIX 172", 0m))).Basarili);

        Tarif? tarif = _tarifler.Getir("Toyota", "040", Standox);
        Assert.NotNull(tarif);
        List<KarisimSatiri> satirlar = TarifServisi.Hesapla(tarif, 1.5m);
        Assert.Equal(2, satirlar.Count);
        Assert.Equal("MIX 151", satirlar[0].UrunNumarasi);
        Assert.Equal("White", satirlar[0].UrunAdi);
        Assert.Equal(1350m, satirlar[0].Gram);
        Assert.Equal(18.8m, satirlar[1].Gram);
        Assert.Null(_tarifler.Getir("Toyota", "040", "Duxone Basecoat"));
        Assert.Null(_tarifler.Getir("Honda", "040", Standox));
    }

    [Fact]
    public void AyniKodunTarifiYenisiyleDegisirVeSilinir()
    {
        _tarifler.Kaydet(Ornek("abc", ("MIX 151", 900m), ("MIX 152", 5m)));
        _tarifler.Kaydet(Ornek("ABC", ("MIX 180", 300m)));

        Tarif? tarif = _tarifler.Getir("Toyota", "abc", Standox);
        Assert.NotNull(tarif);
        Assert.Equal(300m, Assert.Single(tarif.Satirlar).Gram);

        Assert.True(_tarifler.Sil("Toyota", "abc", Standox));
        Assert.False(_tarifler.Sil("Toyota", "abc", Standox));
        Assert.Null(_tarifler.Getir("Toyota", "abc", Standox));
    }

    [Theory]
    [InlineData("", "MIX 151", 100)]
    [InlineData("123456789012345678901", "MIX 151", 100)]
    [InlineData("ABC", "MIX 151", 0)]
    [InlineData("ABC", "MIX 151", -1)]
    [InlineData("ABC", "MIX 151", 5001)]
    [InlineData("ABC", "DX701", 100)]
    public void HataliTarifKaydedilmez(string kod, string numara, int gram)
    {
        IslemSonucu sonuc = _tarifler.Kaydet(Ornek(kod, (numara, gram)));
        Assert.False(sonuc.Basarili);
        Assert.NotEqual("", sonuc.Mesaj);
        Assert.Null(_tarifler.Getir("Toyota", kod, Standox));
    }

    [Fact]
    public void HataliKayitEskiTarifiBozmaz()
    {
        _tarifler.Kaydet(Ornek("ABC", ("MIX 151", 900m)));
        Assert.False(_tarifler.Kaydet(Ornek("ABC", ("MIX 151", 100m), ("MIX 151", 200m))).Basarili);
        Assert.Equal(900m, _tarifler.Getir("Toyota", "ABC", Standox)?.Satirlar[0].Gram);
    }

    [Fact]
    public void KatalogdaOlmayanKodListedeVeAramadaGorunur()
    {
        _tarifler.Kaydet(Ornek("OZEL1", ("MIX 151", 900m)));
        AracServisi araclar = new AracServisi(_veritabani);
        Marka? toyota = AracServisi.MarkaBul(araclar.MarkalariGetir(), "Toyota");
        Marka? honda = AracServisi.MarkaBul(araclar.MarkalariGetir(), "Honda");
        Assert.NotNull(toyota);
        Assert.NotNull(honda);

        Assert.NotNull(_boyalar.RenkBul(toyota.Id, 2020, "ozel1"));
        Assert.Null(_boyalar.RenkBul(honda.Id, 2020, "OZEL1"));
        AracModeli? model = AracServisi.ModelBul(araclar.ModelleriGetir(toyota.Id), "Corolla");
        Assert.NotNull(model);
        Assert.Equal("OZEL1", _boyalar.ModelRenkleriGetir(model, 2020)[0].Kod);

        KodEslesmesi eslesme = Assert.Single(_boyalar.KoduAra("ozel1"));
        Assert.Equal("Toyota", eslesme.Marka);
        Assert.Equal("", eslesme.Model);

        // Katalogdaki kod için tarif girmek onu ikinci kez listelemez.
        int once = _boyalar.KoduAra("040").Count;
        _tarifler.Kaydet(Ornek("040", ("MIX 151", 900m)));
        Assert.Equal(once, _boyalar.KoduAra("040").Count);
    }

    [Fact]
    public void KatalogYenilenirkenTarifKorunur()
    {
        _tarifler.Kaydet(Ornek("ABC", ("MIX 151", 900m)));
        SqlCalistir("PRAGMA user_version = 3");
        _veritabani.Hazirla();
        Assert.Equal("White", _tarifler.Getir("Toyota", "ABC", Standox)?.Satirlar[0].UrunAdi);
    }

    [Fact]
    public void EskiGecmisTablosunaTarifBilgisiEklenir()
    {
        KullaniciServisi kullanicilar = new KullaniciServisi(_veritabani);
        kullanicilar.UyeOl("Deneme", "deneme", "deneme123");
        int id = kullanicilar.GirisYap("deneme", "deneme123")?.Id ?? 0;
        List<KarisimSatiri> satirlar = Ornek("ABC", ("MIX 151", 900m)).Satirlar;
        new GecmisServisi(_veritabani).Kaydet(id, new HesapKaydi(), satirlar);
        SqlCalistir("ALTER TABLE Hesaplar DROP COLUMN KendiTarifi");

        GecmisServisi gecmis = new GecmisServisi(_veritabani);
        Assert.False(Assert.Single(gecmis.Listele(id)).KendiTarifi);
        HesapKaydi yeni = new HesapKaydi();
        yeni.Tarih = DateTime.Now;
        yeni.KendiTarifi = true;
        gecmis.Kaydet(id, yeni, satirlar);
        Assert.True(gecmis.Listele(id)[0].KendiTarifi);
    }
}