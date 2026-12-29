using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class ProfilTestleri : IDisposable
{
    private readonly string _dosya = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".db");
    private readonly Veritabani _veritabani;
    private readonly ProfilServisi _profiller;
    private readonly int _ilkId;
    private readonly int _ikinciId;

    public ProfilTestleri()
    {
        _veritabani = new Veritabani(_dosya);
        _veritabani.Hazirla();
        _profiller = new ProfilServisi(_veritabani);
        KullaniciServisi kullanicilar = new KullaniciServisi(_veritabani);
        kullanicilar.UyeOl("Birinci Kişi", "birinci", "parola1");
        kullanicilar.UyeOl("İkinci Kişi", "ikinci", "parola2");
        _ilkId = kullanicilar.GirisYap("birinci", "parola1")!.Id;
        _ikinciId = kullanicilar.GirisYap("ikinci", "parola2")!.Id;
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_dosya);
    }

    [Fact]
    public void KaydedilmemisProfilBosGelir()
    {
        Profil profil = _profiller.Getir(_ilkId);
        Assert.Equal("Birinci Kişi", profil.AdSoyad);
        Assert.Equal("birinci", profil.KullaniciAdi);
        Assert.Equal("", profil.BayiAdi);
    }

    [Fact]
    public void TumAlanlarKaydedilirVeBaskaKullaniciEtkilenmez()
    {
        Assert.True(_profiller.Kaydet(_ilkId, DoluProfil()).Basarili);

        Profil profil = _profiller.Getir(_ilkId);
        Assert.Equal("Yeni Ad", profil.AdSoyad);
        Assert.Equal("birinci", profil.KullaniciAdi);
        Assert.Equal("Usta", profil.Gorev);
        Assert.Equal("0212 555 00 00", profil.Telefon);
        Assert.Equal("ad@ornek.com", profil.Eposta);
        Assert.Equal("Örnek Boya", profil.BayiAdi);
        Assert.Equal("B-01", profil.BayiKodu);
        Assert.Equal("Standox", profil.BayiMarkasi);
        Assert.Equal("Örnek VD", profil.VergiDairesi);
        Assert.Equal("1234567890", profil.VergiNo);
        Assert.Equal("İstanbul", profil.Il);
        Assert.Equal("Şişli", profil.Ilce);
        Assert.Equal("Örnek Sokak 1", profil.Adres);
        Assert.Equal("İkinci Kişi", _profiller.Getir(_ikinciId).AdSoyad);
        Assert.Equal("", _profiller.Getir(_ikinciId).BayiAdi);
    }

    [Fact]
    public void IkinciKayitOncekininYerineGecer()
    {
        _profiller.Kaydet(_ilkId, DoluProfil());
        Profil profil = DoluProfil();
        profil.BayiAdi = "Değişen Bayi";
        profil.Telefon = "";
        Assert.True(_profiller.Kaydet(_ilkId, profil).Basarili);
        Assert.Equal("Değişen Bayi", _profiller.Getir(_ilkId).BayiAdi);
        Assert.Equal("", _profiller.Getir(_ilkId).Telefon);
    }

    [Theory]
    [InlineData("", "", "", "")]
    [InlineData("Ad", "555", "", "")]
    [InlineData("Ad", "telefon yok 1", "", "")]
    [InlineData("Ad", "", "adres", "")]
    [InlineData("Ad", "", "a@b@c.com", "")]
    [InlineData("Ad", "", "", "12345")]
    [InlineData("Ad", "", "", "12345abcde")]
    public void HataliBilgiKaydedilmez(string adSoyad, string telefon, string eposta, string vergiNo)
    {
        Profil profil = new Profil();
        profil.AdSoyad = adSoyad;
        profil.Telefon = telefon;
        profil.Eposta = eposta;
        profil.VergiNo = vergiNo;
        Assert.False(_profiller.Kaydet(_ilkId, profil).Basarili);
        Assert.Equal("Birinci Kişi", _profiller.Getir(_ilkId).AdSoyad);
    }

    [Fact]
    public void OlmayanKullaniciyaKaydedilmez()
    {
        Assert.False(_profiller.Kaydet(9999, DoluProfil()).Basarili);
    }

    /// <summary>Profil bölümünden önce oluşturulmuş dosyalar da açılabilmelidir.</summary>
    [Fact]
    public void EskiVeritabaninaTabloEklenirKullanicilarKorunur()
    {
        using (SqliteConnection baglanti = _veritabani.BaglantiAc())
        using (SqliteCommand komut = baglanti.CreateCommand())
        {
            komut.CommandText = "DROP TABLE Profiller";
            komut.ExecuteNonQuery();
        }

        _veritabani.Hazirla();
        Assert.Equal("Birinci Kişi", _profiller.Getir(_ilkId).AdSoyad);
        Assert.True(_profiller.Kaydet(_ilkId, DoluProfil()).Basarili);
    }

    private static Profil DoluProfil()
    {
        Profil profil = new Profil();
        profil.AdSoyad = " Yeni Ad ";
        profil.Gorev = "Usta";
        profil.Telefon = "0212 555 00 00";
        profil.Eposta = "ad@ornek.com";
        profil.BayiAdi = "Örnek Boya";
        profil.BayiKodu = "B-01";
        profil.BayiMarkasi = "Standox";
        profil.VergiDairesi = "Örnek VD";
        profil.VergiNo = "1234567890";
        profil.Il = "İstanbul";
        profil.Ilce = "Şişli";
        profil.Adres = "Örnek Sokak 1";
        return profil;
    }
}