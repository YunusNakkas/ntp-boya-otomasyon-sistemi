using System.Globalization;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class GecmisTestleri : IDisposable
{
    private readonly string _dosya;
    private readonly Veritabani _veritabani;
    private readonly GecmisServisi _gecmis;
    private readonly int _ali;
    private readonly int _veli;

    public GecmisTestleri()
    {
        _dosya = Path.Combine(Path.GetTempPath(), "boya-test-" + Guid.NewGuid() + ".db");
        _veritabani = new Veritabani(_dosya);
        _veritabani.Hazirla();
        _gecmis = new GecmisServisi(_veritabani);
        _ali = UyeOl("ali");
        _veli = UyeOl("veli");
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_dosya);
    }

    private int UyeOl(string ad)
    {
        KullaniciServisi servis = new KullaniciServisi(_veritabani);
        servis.UyeOl(ad, ad, "parola1");
        Kullanici? kullanici = servis.GirisYap(ad, "parola1");
        Assert.NotNull(kullanici);
        return kullanici.Id;
    }

    private static HesapKaydi Kayit(string kod, DateTime tarih)
    {
        HesapKaydi kayit = new HesapKaydi();
        kayit.Tarih = tarih;
        kayit.Marka = "Toyota";
        kayit.Model = "Corolla";
        kayit.Yil = 2020;
        kayit.RenkKodu = kod;
        kayit.RenkAdi = "Super White";
        kayit.BoyaMarkasi = "Standox Standoblue";
        kayit.Litre = 2.75m;
        return kayit;
    }

    private static List<KarisimSatiri> Satirlar()
    {
        KarisimSatiri beyaz = new KarisimSatiri();
        beyaz.UrunNumarasi = "MIX 151";
        beyaz.UrunAdi = "White";
        beyaz.Gram = 2296.3m;
        KarisimSatiri mavi = new KarisimSatiri();
        mavi.UrunNumarasi = "MIX 172";
        mavi.UrunAdi = "Blue";
        mavi.Gram = 8.3m;
        return new List<KarisimSatiri> { beyaz, mavi };
    }

    [Fact]
    public void KaydedilenHesapAynenGeriGelir()
    {
        CultureInfo eski = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
        try
        {
            DateTime tarih = new DateTime(2026, 12, 27, 20, 30, 15);
            _gecmis.Kaydet(_ali, Kayit("040", tarih), Satirlar());

            HesapKaydi kayit = Assert.Single(_gecmis.Listele(_ali));
            Assert.Equal(tarih, kayit.Tarih);
            Assert.Equal("Toyota Corolla 2020", kayit.Arac);
            Assert.Equal("040 - Super White", kayit.Renk);
            Assert.Equal("Standox Standoblue", kayit.BoyaMarkasi);
            Assert.Equal(2.75m, kayit.Litre);
            Assert.Equal(2304.6m, kayit.ToplamGram);

            List<KarisimSatiri> satirlar = _gecmis.SatirlariGetir(_ali, kayit.Id);
            Assert.Equal(2, satirlar.Count);
            Assert.Equal("MIX 151", satirlar[0].UrunNumarasi);
            Assert.Equal(2296.3m, satirlar[0].Gram);
            Assert.Equal(8.3m, satirlar[1].Gram);
        }
        finally
        {
            CultureInfo.CurrentCulture = eski;
        }
    }

    [Fact]
    public void EnYeniHesapEnUstteGelir()
    {
        _gecmis.Kaydet(_ali, Kayit("ESKI", new DateTime(2026, 1, 5)), Satirlar());
        _gecmis.Kaydet(_ali, Kayit("YENI", new DateTime(2026, 11, 2)), Satirlar());
        _gecmis.Kaydet(_ali, Kayit("ORTA", new DateTime(2026, 2, 20)), Satirlar());

        List<HesapKaydi> kayitlar = _gecmis.Listele(_ali);
        Assert.Equal("YENI", kayitlar[0].RenkKodu);
        Assert.Equal("ORTA", kayitlar[1].RenkKodu);
        Assert.Equal("ESKI", kayitlar[2].RenkKodu);
    }

    [Fact]
    public void KullaniciBaskasininHesabiniGoremez()
    {
        HesapKaydi kayit = Kayit("040", DateTime.Now);
        _gecmis.Kaydet(_ali, kayit, Satirlar());

        Assert.Empty(_gecmis.Listele(_veli));
        Assert.Empty(_gecmis.SatirlariGetir(_veli, kayit.Id));
        Assert.Equal(2, _gecmis.SatirlariGetir(_ali, kayit.Id).Count);
    }

    [Fact]
    public void KatalogYenileninceGecmisSilinmez()
    {
        _gecmis.Kaydet(_ali, Kayit("040", DateTime.Now), Satirlar());
        using (SqliteConnection baglanti = _veritabani.BaglantiAc())
        {
            Veritabani.Calistir(baglanti, null, "PRAGMA user_version = 0");
        }
        _veritabani.Hazirla();

        Assert.Single(new GecmisServisi(_veritabani).Listele(_ali));
    }

    [Fact]
    public void BosHesapKaydedilmez()
    {
        void Kaydet()
        {
            _gecmis.Kaydet(_ali, Kayit("040", DateTime.Now), new List<KarisimSatiri>());
        }

        Assert.Throws<ArgumentException>(Kaydet);
        Assert.Empty(_gecmis.Listele(_ali));
    }
}