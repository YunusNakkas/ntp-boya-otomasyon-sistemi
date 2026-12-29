using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class AdaGoreFormulTestleri : IDisposable
{
    private readonly string _dosya = Path.Combine(Path.GetTempPath(), "boya-ad-" + Guid.NewGuid() + ".db");
    private readonly BoyaServisi _boyalar;

    public AdaGoreFormulTestleri()
    {
        Veritabani veritabani = new Veritabani(_dosya);
        veritabani.Hazirla();
        _boyalar = new BoyaServisi(veritabani);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_dosya);
    }

    [Theory]
    [InlineData("GLACIER WHITE", "BYZ")]
    [InlineData("TIEFSCHWARZ", "KSY")]
    [InlineData("Silver Grey", "BYZ")]
    [InlineData("CRYSTAL SILVER MET.", "GMI")]
    [InlineData("TORNADOROT", "PKR")]
    [InlineData("BLEU NACRÉ", "MAV")]
    [InlineData("GRAPHITGRUEN MET.", "OKM")]
    [InlineData("BEIGE", "BYZ")]
    [InlineData("Caviar Metallic", "KSY")]
    [InlineData("DUNKELVIOLET", "MAV")]
    [InlineData("NOCCIOLA UNI", "OKR")]
    [InlineData("PINK", "BYZ")]
    public void AnaPigmentRenkAdinaUyar(string ad, string beklenen)
    {
        Dictionary<string, int>? formul = AdaGoreFormul.Uret(ad);
        Assert.NotNull(formul);
        string enCok = "";
        int enCokGram = 0;
        foreach (KeyValuePair<string, int> bilesen in formul)
        {
            // SFF şeffaf bağlayıcıdır, renk vermez.
            if (bilesen.Key != "SFF" && bilesen.Value > enCokGram)
            {
                enCok = bilesen.Key;
                enCokGram = bilesen.Value;
            }
        }
        Assert.Equal(beklenen, enCok);
    }

    [Theory]
    [InlineData("")]
    [InlineData("OP-79U/OP-20R")]
    [InlineData("STARDUST MET.")]
    [InlineData("HYUNDAI YK / HYUNDAI SG")]
    [InlineData("INFRARED PRL.")]
    [InlineData("CARROT")]
    public void RengiAnlasilmayanAdaFormulUretilmez(string ad)
    {
        // INFRARED ve CARROT, içinde RED ve ROT geçse de renk sayılmaz.
        Assert.False(AdaGoreFormul.Var(ad));
        Assert.Null(AdaGoreFormul.Uret(ad));
    }

    [Fact]
    public void KatalogdakiButunFormullerBirLitredeBinGramdir()
    {
        int toplamSatir = 0;
        int formullu = 0;
        using Stream? kaynak = typeof(Veritabani).Assembly.GetManifestResourceStream("Katalog.txt");
        Assert.NotNull(kaynak);
        using StreamReader okuyucu = new StreamReader(kaynak);
        string? satir;
        while ((satir = okuyucu.ReadLine()) != null)
        {
            if (satir.StartsWith('@'))
            {
                continue;
            }
            toplamSatir++;
            string ad = satir.Split('|')[1];
            Dictionary<string, int>? formul = AdaGoreFormul.Uret(ad);
            if (formul == null)
            {
                continue;
            }
            formullu++;
            int gram = 0;
            foreach (KeyValuePair<string, int> bilesen in formul)
            {
                Assert.True(bilesen.Value > 0, ad + " " + bilesen.Key);
                Assert.Equal(2, OrnekVeri.UrunNumaralari(bilesen.Key).Length);
                gram += bilesen.Value;
            }
            Assert.True(gram == 1000, ad + ": " + gram);
        }
        Assert.True(formullu > toplamSatir * 9 / 10, formullu + "/" + toplamSatir);
    }

    [Fact]
    public void YuklenenHerRenginTarifiVardir()
    {
        Veritabani veritabani = new Veritabani(_dosya);
        AracServisi araclar = new AracServisi(veritabani);
        int renkSayisi = 0;
        foreach (Marka marka in araclar.MarkalariGetir())
        {
            for (int yil = 1990; yil <= DateTime.Today.Year; yil++)
            {
                foreach (Renk renk in _boyalar.RenkleriGetir(marka.Id, yil))
                {
                    renkSayisi++;
                    Assert.True(renk.OrnekFormulVar, marka.Ad + " " + yil + " " + renk.Kod + " " + renk.Ad);
                }
            }
        }
        Assert.True(renkSayisi > 0);
    }

    [Fact]
    public void HesapLitreyeVeBoyaMarkasinaGoreYapilir()
    {
        Renk renk = new Renk();
        renk.Ad = "GLACIER WHITE";
        renk.FormulAdaGore = true;
        foreach (BoyaMarkasi boya in _boyalar.BoyaMarkalariniGetir())
        {
            List<KarisimSatiri> satirlar = _boyalar.Hesapla(renk, boya.Id, 2.5m);
            Assert.Equal(3, satirlar.Count);
            Assert.Equal(2050m, satirlar[0].Gram);
            Assert.Equal(440m, satirlar[1].Gram);
            Assert.Equal(10m, satirlar[2].Gram);
            Assert.StartsWith(boya.Ad.StartsWith("Standox") ? "MIX" : "DX", satirlar[0].UrunNumarasi);
        }

        void SinirDisi()
        {
            _boyalar.Hesapla(renk, 1, 101m);
        }
        Assert.Throws<ArgumentOutOfRangeException>(SinirDisi);
    }
}