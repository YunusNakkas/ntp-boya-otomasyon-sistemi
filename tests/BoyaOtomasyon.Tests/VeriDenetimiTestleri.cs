using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class VeriDenetimiTestleri
{
    private const string GecerliUrun = "BYZ|MIX 1|White|DX1|White";
    private const string GecerliModel = "Fiat|Egea:2015-2026,Linea:2007-2018";
    private const string GecerliRenk = "Fiat|249|Beyaz|#F4F5F0|1990|2026|BYZ:1000";

    private static List<string> Denetle(string urun, string model, string renk)
    {
        return VeriDenetimi.Denetle(new string[] { urun }, new string[] { model }, new string[] { renk });
    }

    [Fact]
    public void UygulamaKatalogundaSorunYok()
    {
        List<string> sorunlar = OrnekVeri.Denetle();
        Assert.True(sorunlar.Count == 0, string.Join(Environment.NewLine, sorunlar));
    }

    [Fact]
    public void ModelKatalogundaSorunYok()
    {
        List<string> satirlar = new List<string>();
        using Stream? kaynak = typeof(Veritabani).Assembly.GetManifestResourceStream("Katalog.txt");
        Assert.NotNull(kaynak);
        using StreamReader okuyucu = new StreamReader(kaynak);
        string? satir;
        while ((satir = okuyucu.ReadLine()) != null)
        {
            satirlar.Add(satir);
        }

        Assert.True(satirlar.Count > 1000);
        List<string> sorunlar = VeriDenetimi.KatalogDenetle(satirlar);
        Assert.True(sorunlar.Count == 0,
            sorunlar.Count + " sorun:" + Environment.NewLine + string.Join(Environment.NewLine, sorunlar.Take(20)));
    }

    [Theory]
    [InlineData("A1|Kırmızı|2015|2010", "Yıl aralığı")]
    [InlineData("A1|Kırmızı|2010", "4 alan olmalı")]
    [InlineData("A1||2010|2015", "boş veya")]
    [InlineData("123456789012345678901|Kırmızı|2010|2015", "Renk kodu hatalı")]
    [InlineData("b2|Mavi|2010|2012", "yineleniyor")]
    public void HataliKatalogSatiriYakalanir(string satir, string beklenen)
    {
        string[] satirlar = { "@Audi|A3|2010|2015|https://ornek.com", "B2|Mavi|2010|2015", satir };
        Assert.Contains(beklenen, string.Join("\n", VeriDenetimi.KatalogDenetle(satirlar)));
    }

    [Fact]
    public void GecerliSatirlardaSorunBulunmaz()
    {
        Assert.Empty(Denetle(GecerliUrun, GecerliModel, GecerliRenk));
    }

    [Theory]
    [InlineData("Fıat|249|Beyaz|#F4F5F0|1990|2026|BYZ:1000", "markası kayıtlı değil")]
    [InlineData("Fiat|24_9|Beyaz|#F4F5F0|1990|2026|BYZ:1000", "Renk kodu hatalı")]
    [InlineData("Fiat|123456789012345678901|Beyaz|#F4F5F0|1990|2026|BYZ:1000", "Renk kodu hatalı")]
    [InlineData("Fiat| 249|Beyaz|#F4F5F0|1990|2026|BYZ:1000", "kenarı boşluklu")]
    [InlineData("Fiat|249||#F4F5F0|1990|2026|BYZ:1000", "boş veya")]
    [InlineData("Fiat|249|Beyaz|F4F5F0|1990|2026|BYZ:1000", "Önizleme rengi")]
    [InlineData("Fiat|249|Beyaz|#F4F5G0|1990|2026|BYZ:1000", "Önizleme rengi")]
    [InlineData("Fiat|249|Beyaz|#F4F5F0|2026|1990|BYZ:1000", "Yıl aralığı")]
    [InlineData("Fiat|249|Beyaz|#F4F5F0|1970|1985|BYZ:1000", "Yıl aralığı")]
    [InlineData("Fiat|249|Beyaz|#F4F5F0|1990|2206|BYZ:1000", "Yıl aralığı")]
    [InlineData("Fiat|249|Beyaz|#F4F5F0|1990|2026|XXX:1000", "ürün kayıtlı değil")]
    [InlineData("Fiat|249|Beyaz|#F4F5F0|1990|2026|BYZ:0", "Formül bileşeni hatalı")]
    [InlineData("Fiat|249|Beyaz|#F4F5F0|1990|2026|BYZ:500,BYZ:500", "ürün yineleniyor")]
    [InlineData("Fiat|249|Beyaz|#F4F5F0|1990|2026", "7 alan olmalı")]
    public void HataliRenkYakalanir(string renk, string beklenen)
    {
        Assert.Contains(beklenen, string.Join("\n", Denetle(GecerliUrun, GecerliModel, renk)));
    }

    [Theory]
    [InlineData("Fiat|Egea:2015", "Yıl aralığı")]
    [InlineData("Fiat|Egea:2026-2015", "Yıl aralığı")]
    [InlineData("Fiat|Egea", "Model biçimi")]
    [InlineData("Fiat|Egea:2015-2026, Linea:2007-2018", "Model biçimi")]
    [InlineData("Fiat|Egea:2015-2026,EGEA:2007-2018", "Model yineleniyor")]
    public void HataliModelYakalanir(string model, string beklenen)
    {
        Assert.Contains(beklenen, string.Join("\n", Denetle(GecerliUrun, model, GecerliRenk)));
    }

    [Theory]
    [InlineData("BYZ|MIX 1|White|DX1", "5 alan olmalı")]
    [InlineData("BYZ|MIX 1|White|MIX 1|White", "Ürün numarası yineleniyor")]
    public void HataliUrunYakalanir(string urun, string beklenen)
    {
        Assert.Contains(beklenen, string.Join("\n", Denetle(urun, GecerliModel, GecerliRenk)));
    }

    [Fact]
    public void AyniKodHarfBuyuklugundenBagimsizYakalanir()
    {
        string[] renkler =
        {
            "Fiat|a1|Beyaz|#F4F5F0|1990|2026|BYZ:1000",
            "Fiat|A1|Beyaz|#F4F5F0|1990|2026|BYZ:1000"
        };
        List<string> sorunlar = VeriDenetimi.Denetle(
            new string[] { GecerliUrun }, new string[] { GecerliModel }, renkler);
        Assert.Contains("Renk kodu yineleniyor", Assert.Single(sorunlar));
    }

    [Fact]
    public void MarkasiEslesmeyenRenkSessizceAtlanmaz()
    {
        string dosya = Path.Combine(Path.GetTempPath(), "boya-test-" + Guid.NewGuid() + ".db");
        try
        {
            Veritabani veritabani = new Veritabani(dosya);
            veritabani.Hazirla();
            using SqliteConnection baglanti = veritabani.BaglantiAc();
            using SqliteTransaction islem = baglanti.BeginTransaction();

            void Ekle()
            {
                OrnekVeri.RenkleriEkle(baglanti, islem,
                    new string[] { "Fıat|T1|Beyaz|#F4F5F0|1990|2026|BYZ:1000" });
            }

            InvalidOperationException hata = Assert.Throws<InvalidOperationException>(Ekle);
            Assert.Contains("Fıat T1", hata.Message);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(dosya);
        }
    }
}
