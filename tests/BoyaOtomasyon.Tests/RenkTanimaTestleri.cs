using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;

namespace BoyaOtomasyon.Tests;

public class RenkTanimaTestleri
{
    private readonly RenkTanimaServisi _servis = new RenkTanimaServisi();

    [Fact]
    public void Gurultulu_fotografta_baskin_renk_ve_payi_bulunur()
    {
        // %70 mavi kaporta, %20 koyu lastik, %10 beyaz parlama
        List<byte> pikseller = new List<byte>();
        Random rastgele = new Random(5);
        Ekle(pikseller, rastgele, 7000, 0x16, 0x60, 0xA8);
        Ekle(pikseller, rastgele, 2000, 0x15, 0x15, 0x16);
        Ekle(pikseller, rastgele, 1000, 0xF4, 0xF5, 0xF4);

        List<BaskinRenk> sonuc = _servis.BaskinRenkleriBul(pikseller.ToArray());

        Assert.Equal("Mavi", sonuc[0].Aile);
        Assert.InRange(sonuc[0].Oran, 0.65, 0.75);
        Assert.Equal("Siyah", sonuc[1].Aile);
        double toplam = 0;
        foreach (BaskinRenk renk in sonuc)
        {
            toplam += renk.Oran;
        }
        Assert.Equal(1, toplam, 6);
    }

    [Fact]
    public void Ayni_fotograf_her_zaman_ayni_sonucu_verir()
    {
        List<byte> pikseller = new List<byte>();
        Random rastgele = new Random(9);
        Ekle(pikseller, rastgele, 3000, 0xC4, 0x12, 0x1B);
        Ekle(pikseller, rastgele, 2000, 0x6B, 0x6E, 0x72);

        List<BaskinRenk> ilk = _servis.BaskinRenkleriBul(pikseller.ToArray());
        List<BaskinRenk> ikinci = _servis.BaskinRenkleriBul(pikseller.ToArray());

        Assert.Equal(ilk.Count, ikinci.Count);
        for (int i = 0; i < ilk.Count; i++)
        {
            Assert.Equal(ilk[i].HexRenk, ikinci[i].HexRenk);
            Assert.Equal(ilk[i].Oran, ikinci[i].Oran);
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(500)]
    public void Tek_renkli_alan_tek_grup_verir(int adet)
    {
        List<byte> pikseller = new List<byte>();
        for (int i = 0; i < adet; i++)
        {
            pikseller.AddRange(new byte[] { 0xC4, 0x12, 0x1B });
        }

        BaskinRenk renk = Assert.Single(_servis.BaskinRenkleriBul(pikseller.ToArray()));

        Assert.Equal("#C4121B", renk.HexRenk);
        Assert.Equal("Kırmızı", renk.Aile);
        Assert.Equal(1, renk.Oran);
    }

    [Fact]
    public void Iki_farkli_pikselle_de_calisir()
    {
        List<BaskinRenk> sonuc = _servis.BaskinRenkleriBul(new byte[] { 255, 255, 255, 0, 0, 0 });

        Assert.Equal(2, sonuc.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void Eksik_piksel_verisi_reddedilir(int uzunluk)
    {
        Assert.Throws<ArgumentException>(delegate { _servis.BaskinRenkleriBul(new byte[uzunluk]); });
    }

    [Theory]
    [InlineData("#F7F8F7", "Beyaz")]
    [InlineData("#121317", "Siyah")]
    [InlineData("#5B5E61", "Gri")]
    [InlineData("#B7B9BB", "Gümüş veya beyaz")]
    [InlineData("#B5121B", "Kırmızı")]
    [InlineData("#17243D", "Mavi")]
    [InlineData("#2F6B45", "Yeşil")]
    [InlineData("#F0C419", "Sarı")]
    public void Renk_ailesi_dogru_bulunur(string hex, string aile)
    {
        byte[] piksel = Convert.FromHexString(hex.Substring(1));

        Assert.Equal(aile, _servis.BaskinRenkleriBul(piksel)[0].Aile);
    }

    [Fact]
    public void Oneriler_yakinliga_gore_siralanir_ve_uzak_renk_cikar()
    {
        List<Renk> renkler = new List<Renk>();
        renkler.Add(YeniRenk("K1", "Tornado Red", "#C4121B"));
        renkler.Add(YeniRenk("M1", "Night Blue", "#17243D"));
        renkler.Add(YeniRenk("M2", "Blue Streak", "#1660A8"));
        renkler.Add(YeniRenk("A1", "BLEU MET.", ""));
        renkler.Add(YeniRenk("A2", "ROSSO ALFA", ""));
        renkler.Add(YeniRenk("A3", "DOLOMITES", ""));

        List<RenkOnerisi> sonuc = _servis.Oner("#1660A8", renkler);

        Assert.Equal("M2", sonuc[0].Kod);
        Assert.Equal(0, sonuc[0].Fark, 6);
        Assert.False(sonuc[0].AdaGore);
        List<string> kodlar = new List<string>();
        foreach (RenkOnerisi oneri in sonuc)
        {
            kodlar.Add(oneri.Kod);
            if (oneri.Kod == "A1")
            {
                Assert.True(oneri.AdaGore);
                Assert.Equal("Renk adı", oneri.Dayanak);
            }
        }
        Assert.Contains("A1", kodlar);
        Assert.DoesNotContain("K1", kodlar);
        Assert.DoesNotContain("A2", kodlar);
        Assert.DoesNotContain("A3", kodlar);
    }

    [Fact]
    public void Golgedeki_beyaz_icin_hem_beyaz_hem_gumus_onerilir()
    {
        // Kapalı alanda çekilmiş beyaz bir aracın fotoğrafından ölçülen renk
        List<Renk> renkler = new List<Renk>();
        renkler.Add(YeniRenk("GUMUS", "REFLEXSILBER MET.", ""));
        renkler.Add(YeniRenk("BEYAZ", "CANDY WEISS", ""));
        renkler.Add(YeniRenk("BEYAZ2", "Pure White", "#F7F8F7"));
        renkler.Add(YeniRenk("SIYAH", "BLACK", ""));

        List<RenkOnerisi> sonuc = _servis.Oner("#A8A8A2", renkler);

        Assert.Equal(3, sonuc.Count);
        foreach (RenkOnerisi oneri in sonuc)
        {
            Assert.NotEqual("SIYAH", oneri.Kod);
            Assert.True(oneri.Fark < 6);
        }
    }

    [Fact]
    public void Addaki_koyu_ve_acik_ton_dikkate_alinir()
    {
        List<Renk> renkler = new List<Renk>();
        renkler.Add(YeniRenk("ACIK", "LIGHT BLUE", ""));
        renkler.Add(YeniRenk("KOYU", "DARK BLUE", ""));

        Assert.Equal("KOYU", _servis.Oner("#17243D", renkler)[0].Kod);
        Assert.Equal("ACIK", _servis.Oner("#7FA9D0", renkler)[0].Kod);
    }

    [Fact]
    public void Gecersiz_renk_reddedilir_ve_bos_liste_bos_doner()
    {
        Assert.Empty(_servis.Oner("#FFFFFF", new List<Renk>()));
        Assert.Throws<ArgumentException>(delegate { _servis.Oner("mavi", new List<Renk>()); });
    }

    private static Renk YeniRenk(string kod, string ad, string hex)
    {
        Renk renk = new Renk();
        renk.Kod = kod;
        renk.Ad = ad;
        renk.HexRenk = hex;
        return renk;
    }

    private static void Ekle(List<byte> pikseller, Random rastgele, int adet, int r, int g, int b)
    {
        for (int i = 0; i < adet; i++)
        {
            int sapma = rastgele.Next(-6, 7);
            pikseller.Add((byte)Math.Clamp(r + sapma, 0, 255));
            pikseller.Add((byte)Math.Clamp(g + sapma, 0, 255));
            pikseller.Add((byte)Math.Clamp(b + sapma, 0, 255));
        }
    }
}
