using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Servisler;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Tests;

public class StokSatisTestleri : IDisposable
{
    private const string Boya = "Standox Standoblue";
    private readonly string _dosya = Path.Combine(Path.GetTempPath(), "boya-satis-" + Guid.NewGuid() + ".db");
    private readonly Veritabani _veritabani;
    private readonly StokServisi _stok;
    private readonly SatisServisi _satislar;
    private readonly List<KarisimSatiri> _satirlar = new List<KarisimSatiri>();

    public StokSatisTestleri()
    {
        _veritabani = new Veritabani(_dosya);
        _veritabani.Hazirla();
        _stok = new StokServisi(_veritabani);
        _satislar = new SatisServisi(_veritabani);
        _satirlar.Add(Satir("MIX 151", 800m));
        _satirlar.Add(Satir("MIX 152", 12.5m));
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_dosya);
    }

    private static KarisimSatiri Satir(string numara, decimal gram)
    {
        KarisimSatiri satir = new KarisimSatiri();
        satir.UrunNumarasi = numara;
        satir.Gram = gram;
        return satir;
    }

    private static StokKalemi Kalem(string numara, decimal gram, decimal fiyat)
    {
        StokKalemi kalem = new StokKalemi();
        kalem.BoyaMarkasi = Boya;
        kalem.UrunNumarasi = numara;
        kalem.Gram = gram;
        kalem.KiloFiyati = fiyat;
        return kalem;
    }

    private void StokGir(decimal beyaz, decimal siyah)
    {
        Assert.True(_stok.Kaydet(new List<StokKalemi> { Kalem("MIX 151", beyaz, 1000m), Kalem("MIX 152", siyah, 2000m) }).Basarili);
    }

    private decimal Gram(string numara)
    {
        foreach (StokKalemi kalem in _stok.Listele(Boya))
        {
            if (kalem.UrunNumarasi == numara)
            {
                return kalem.Gram;
            }
        }
        throw new InvalidOperationException(numara);
    }

    private int HesapEkle()
    {
        KullaniciServisi kullanicilar = new KullaniciServisi(_veritabani);
        kullanicilar.UyeOl("Deneme", "deneme", "deneme123");
        HesapKaydi kayit = new HesapKaydi();
        kayit.Tarih = DateTime.Now;
        kayit.Marka = "Toyota";
        kayit.Yil = 2020;
        kayit.RenkKodu = "040";
        kayit.BoyaMarkasi = Boya;
        kayit.Litre = 1;
        new GecmisServisi(_veritabani).Kaydet(kullanicilar.GirisYap("deneme", "deneme123")!.Id, kayit, _satirlar);
        return kayit.Id;
    }

    private static Satis Yeni(int hesapId, bool stok)
    {
        Satis satis = new Satis();
        satis.HesapId = hesapId;
        satis.Tarih = DateTime.Now;
        satis.Maliyet = 825m;
        satis.KdvOrani = 20m;
        satis.Fiyat = 1200m;
        satis.StokDustu = stok;
        return satis;
    }

    [Fact]
    public void GelenBoyaStokaEklenirVeKatalogYenilenirkenKorunur()
    {
        Assert.Equal(17, _stok.Listele(Boya).Count);
        StokKalemi kalem = Kalem("MIX 151", 500m, 1000m);
        kalem.UyariGram = 750.5m;
        Assert.True(_stok.Kaydet(new List<StokKalemi> { kalem }).Basarili);
        Assert.True(_stok.Hareket(Boya, "MIX 151", 250.5m, false).Basarili);

        using (SqliteConnection baglanti = _veritabani.BaglantiAc())
        {
            Veritabani.Calistir(baglanti, null, "PRAGMA user_version = 0");
        }
        _veritabani.Hazirla();
        Assert.Equal(750.5m, Gram("MIX 151"));
        int azalan = 0;
        foreach (StokKalemi okunan in _stok.Listele(Boya))
        {
            azalan += okunan.Azaldi ? 1 : 0;
        }
        Assert.Equal(1, azalan);
    }

    [Fact]
    public void StoktanCikarmaSifirinAltinaInmezVeFiyatiKorur()
    {
        StokGir(1000m, 50m);
        Assert.True(_stok.Hareket(Boya, "MIX 151", 400.5m, true).Basarili);
        Assert.Equal(599.5m, Gram("MIX 151"));
        Assert.False(_stok.Hareket(Boya, "MIX 151", 600m, true).Basarili);
        Assert.False(_stok.Hareket(Boya, "MIX 151", 0m, false).Basarili);
        Assert.False(_stok.Hareket(Boya, "MIX 151", StokServisi.EnFazlaGram, false).Basarili);
        Assert.False(_stok.Hareket(Boya, "YOK", 10m, false).Basarili);
        Assert.Equal(599.5m, Gram("MIX 151"));
        Assert.Equal(50m, Gram("MIX 152"));
        Assert.True(_stok.Hareket(Boya, "MIX 151", 599.5m, true).Basarili);
        Assert.Equal(0m, Gram("MIX 151"));
        Assert.Equal(1000m, _stok.MaliyetHesapla(Boya, new List<KarisimSatiri> { Satir("MIX 151", 1000m) }).Tutar);
    }

    [Fact]
    public void YeniBoyaStoktaVeTarifteKullanilirKatalogYenilenirkenKorunur()
    {
        StokKalemi yeni = Kalem(" ozel 1 ", 250m, 500m);
        yeni.UrunAdi = "Özel sedef";
        Assert.True(_stok.YeniUrun(yeni).Basarili);
        StokKalemi ayni = Kalem("Ozel 1", 1m, 1m);
        ayni.UrunAdi = "Başka";
        Assert.False(_stok.YeniUrun(ayni).Basarili);
        StokKalemi katalogdaki = Kalem("mix 151", 1m, 1m);
        katalogdaki.UrunAdi = "Beyaz";
        Assert.False(_stok.YeniUrun(katalogdaki).Basarili);
        Assert.False(_stok.YeniUrun(Kalem("ADSIZ", 1m, 1m)).Basarili);

        using (SqliteConnection baglanti = _veritabani.BaglantiAc())
        {
            Veritabani.Calistir(baglanti, null, "PRAGMA user_version = 0");
        }
        _veritabani.Hazirla();
        Assert.Equal(18, _stok.Listele(Boya).Count);
        Assert.Equal(250m, Gram("OZEL 1"));

        TarifServisi tarifler = new TarifServisi(_veritabani);
        Tarif tarif = new Tarif();
        tarif.Marka = "Toyota";
        tarif.Kod = "K1";
        tarif.Ad = "Deneme";
        tarif.BoyaMarkasi = Boya;
        tarif.Satirlar.Add(Satir("OZEL 1", 100m));
        Assert.True(tarifler.Kaydet(tarif).Basarili);
        Assert.Equal("Özel sedef", Assert.Single(tarifler.Getir("Toyota", "K1", Boya)!.Satirlar).UrunAdi);

        Assert.False(_stok.UrunSil(Boya, "OZEL 1").Basarili);
        Assert.True(tarifler.Sil("Toyota", "K1", Boya));
        Assert.True(_stok.UrunSil(Boya, "OZEL 1").Basarili);
        Assert.False(_stok.UrunSil(Boya, "MIX 151").Basarili);
        Assert.Equal(17, _stok.Listele(Boya).Count);
    }

    [Fact]
    public void HataliStokHicbirKalemiDegistirmez()
    {
        StokGir(100m, 100m);
        Assert.False(_stok.Kaydet(new List<StokKalemi> { Kalem("MIX 151", 5m, 1m), Kalem("MIX 152", -1m, 1m) }).Basarili);
        Assert.False(_stok.Kaydet(new List<StokKalemi> { Kalem("MIX 151", 5m, -1m) }).Basarili);
        Assert.Equal(100m, Gram("MIX 151"));
    }

    [Fact]
    public void MaliyetFiyatVeEksiklerHesaplanir()
    {
        MaliyetSonucu bos = _stok.MaliyetHesapla(Boya, _satirlar);
        Assert.Equal(0m, bos.Tutar);
        Assert.Equal(2, bos.FiyatiEksik.Count);
        Assert.Equal(2, bos.StokuYetersiz.Count);

        StokGir(800m, 12m);
        MaliyetSonucu sonuc = _stok.MaliyetHesapla(Boya, _satirlar);
        Assert.Equal(825m, sonuc.Tutar);
        Assert.Empty(sonuc.FiyatiEksik);
        Assert.Equal("MIX 152", Assert.Single(sonuc.StokuYetersiz));

        Assert.Equal(1485m, SatisServisi.FiyatOner(825m, 50m, 20m));
        Assert.Equal(175m, Yeni(1, false).Kar);
    }

    [Fact]
    public void SatisStoktanDuserIptalGeriEkler()
    {
        StokGir(1000m, 100m);
        int hesap = HesapEkle();
        Satis satis = Yeni(hesap, true);
        Assert.True(_satislar.Kaydet(satis, _satirlar).Basarili);
        Assert.Equal(200m, Gram("MIX 151"));
        Assert.Equal(87.5m, Gram("MIX 152"));

        // Aynı karışım ikinci kez satılıp stoktan iki kez düşmemeli.
        Assert.False(_satislar.Kaydet(Yeni(hesap, true), _satirlar).Basarili);
        Assert.Equal(200m, Gram("MIX 151"));

        Satis okunan = Assert.Single(_satislar.Listele(DateTime.Today, DateTime.Today));
        Assert.Equal(1200m, okunan.Fiyat);
        Assert.Equal("", okunan.Plaka);
        Assert.Null(okunan.AracId);
        Assert.Empty(_satislar.Listele(DateTime.Today.AddDays(-2), DateTime.Today.AddDays(-1)));

        Assert.True(_satislar.IptalEt(satis.Id).Basarili);
        Assert.False(_satislar.IptalEt(satis.Id).Basarili);
        Assert.Equal(1000m, Gram("MIX 151"));
        Assert.Equal(100m, Gram("MIX 152"));
        Assert.True(Assert.Single(_satislar.Listele(DateTime.Today, DateTime.Today)).Iptal);
        Assert.True(_satislar.Kaydet(Yeni(hesap, false), _satirlar).Basarili);
    }

    [Fact]
    public void StokYetmezseSatisVeStokDegismez()
    {
        StokGir(1000m, 10m);
        int hesap = HesapEkle();
        IslemSonucu sonuc = _satislar.Kaydet(Yeni(hesap, true), _satirlar);
        Assert.False(sonuc.Basarili);
        Assert.Contains("MIX 152", sonuc.Mesaj);
        Assert.Equal(1000m, Gram("MIX 151"));
        Assert.Empty(_satislar.Listele(DateTime.Today, DateTime.Today));

        // Stoktan düşmeden satılan karışım iptal edilince stok artmamalı.
        Satis stoksuz = Yeni(hesap, false);
        Assert.True(_satislar.Kaydet(stoksuz, _satirlar).Basarili);
        Assert.True(_satislar.IptalEt(stoksuz.Id).Basarili);
        Assert.Equal(1000m, Gram("MIX 151"));
    }

    [Fact]
    public void OranlarSaklanir()
    {
        Assert.Equal(20m, _satislar.OranlariGetir().Kdv);
        SatisOranlari oranlar = new SatisOranlari();
        oranlar.Kar = 37.5m;
        oranlar.Kdv = 10m;
        Assert.True(_satislar.OranlariKaydet(oranlar).Basarili);
        Assert.Equal(37.5m, _satislar.OranlariGetir().Kar);
        Assert.Equal(10m, _satislar.OranlariGetir().Kdv);
        oranlar.Kdv = 101m;
        Assert.False(_satislar.OranlariKaydet(oranlar).Basarili);
    }
}