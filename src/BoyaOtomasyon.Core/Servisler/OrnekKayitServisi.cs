using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

/// <summary>
/// Programı tanıtmak için uydurma stok, müşteri ve satış ekler. Yalnızca bu tablolar tamamen
/// boşken çalışır; gerçek kayıtların arasına karışmaz.
/// </summary>
public class OrnekKayitServisi
{
    // Ürün numarası, gram, kilo fiyatı (TL). Fiyatlar uydurmadır.
    private static readonly (string Numara, decimal Gram, decimal Fiyat)[] Stok =
    {
        ("MIX 111", 2000, 2400), ("MIX 115", 400, 2500), ("MIX 119", 1500, 2500), ("MIX 135", 5000, 1700),
        ("MIX 138", 4000, 1650), ("MIX 151", 12000, 900), ("MIX 152", 6000, 950), ("MIX 156", 3000, 1200),
        ("MIX 158", 3000, 1600), ("MIX 163", 3000, 1750), ("MIX 165", 4000, 1900), ("MIX 166", 3000, 1800),
        ("MIX 171", 3000, 1550), ("MIX 172", 4000, 1500), ("MIX 180", 5000, 1100), ("MIX 191", 15000, 600),
        ("MIX 199", 3000, 800),
        ("DX040", 3000, 550), ("DX056", 15000, 400), ("DX613", 4000, 1080), ("DX617", 5000, 1100),
        ("DX635", 400, 1650), ("DX644", 1500, 1650), ("DX665", 2000, 1600), ("DX701", 12000, 600),
        ("DX707", 6000, 620), ("DX708", 5000, 720), ("DX766", 3000, 800), ("DX780", 3000, 1000),
        ("DX781", 4000, 980), ("DX788", 3000, 1050), ("DX793", 4000, 1250), ("DX795", 3000, 1200),
        ("DX797", 3000, 1150)
    };

    private static readonly (string Ad, string Telefon, string Plaka, string Marka, string Model, string Kod)[] Araclar =
    {
        ("Örnek Müşteri Ahmet", "0555 000 00 01", "34ORN01", "Toyota", "Corolla", "040"),
        ("Örnek Müşteri Ahmet", "0555 000 00 01", "34ORN02", "Fiat", "Doblo", "356B"),
        ("Örnek Müşteri Ayşe", "0555 000 00 02", "06ORN03", "Toyota", "Corolla", "1F7"),
        ("Örnek Müşteri Mehmet", "0555 000 00 03", "35ORN04", "Toyota", "Corolla", "3R3"),
        ("Örnek Oto Servis", "0555 000 00 04", "16ORN05", "Toyota", "Corolla", "1G3")
    };

    // Araç sırası, boya markası sırası, litre.
    private static readonly (int Arac, int Boya, decimal Litre)[] GecenAy =
    {
        (2, 0, 1m), (4, 1, 1.5m), (0, 1, 1m), (3, 0, 0.5m)
    };

    private static readonly (int Arac, int Boya, decimal Litre)[] BuAy =
    {
        (0, 0, 1m), (2, 0, 1.5m), (3, 1, 0.5m), (4, 0, 2m), (1, 1, 1m), (0, 0, 0.5m)
    };

    private const int Yil = 2020;
    private const decimal KarOrani = 40m;
    private const decimal KdvOrani = 20m;

    private readonly Veritabani _veritabani;
    private readonly AracServisi _araclar;
    private readonly BoyaServisi _boyalar;
    private readonly StokServisi _stok;
    private readonly MusteriServisi _musteriler;
    private readonly GecmisServisi _gecmis;
    private readonly SatisServisi _satislar;

    public OrnekKayitServisi(Veritabani veritabani)
    {
        _veritabani = veritabani;
        _araclar = new AracServisi(veritabani);
        _boyalar = new BoyaServisi(veritabani);
        _stok = new StokServisi(veritabani);
        _musteriler = new MusteriServisi(veritabani);
        _gecmis = new GecmisServisi(veritabani);
        _satislar = new SatisServisi(veritabani);
    }

    /// <summary>Hiç stok, müşteri ve satış kaydı yoksa true döner.</summary>
    public bool Bos()
    {
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText = @"SELECT EXISTS (SELECT 1 FROM Stoklar) OR EXISTS (SELECT 1 FROM Musteriler)
                                  OR EXISTS (SELECT 1 FROM Satislar)";
        return Convert.ToInt64(komut.ExecuteScalar()) == 0;
    }

    /// <summary>Örnekleri ekler; satışlar verilen ana kadar bu aya ve geçen aya yayılır.</summary>
    public IslemSonucu Yukle(int kullaniciId, DateTime simdi)
    {
        if (!Bos())
        {
            return Sonuc(false, "Kayıtlı stok, müşteri veya satış var. Örnek veriler yalnızca boş programa yüklenir.");
        }

        List<BoyaMarkasi> boyaMarkalari = _boyalar.BoyaMarkalariniGetir();
        foreach (BoyaMarkasi boya in boyaMarkalari)
        {
            StogaYaz(boya.Ad);
        }
        List<MusteriAraci> araclar = MusterileriEkle();

        DateTime buAy = new DateTime(simdi.Year, simdi.Month, 1);
        DateTime gecenAy = buAy.AddMonths(-1);
        for (int i = 0; i < GecenAy.Length; i++)
        {
            Sat(kullaniciId, araclar[GecenAy[i].Arac], boyaMarkalari[GecenAy[i].Boya], GecenAy[i].Litre,
                gecenAy.AddDays(3 + i * 7).AddHours(10 + i));
        }
        for (int i = 0; i < BuAy.Length; i++)
        {
            // Ayın başında bile hiçbir satış ileri tarihli olmasın.
            DateTime tarih = buAy.AddDays((simdi.Day - 1) * i / (BuAy.Length - 1)).AddHours(9 + i);
            Sat(kullaniciId, araclar[BuAy[i].Arac], boyaMarkalari[BuAy[i].Boya], BuAy[i].Litre,
                tarih > simdi ? simdi : tarih);
        }
        return Sonuc(true, "Örnek veriler yüklendi.");
    }

    private void StogaYaz(string boyaMarkasi)
    {
        List<StokKalemi> kalemler = _stok.Listele(boyaMarkasi);
        foreach (StokKalemi kalem in kalemler)
        {
            foreach ((string numara, decimal gram, decimal fiyat) in Stok)
            {
                if (numara == kalem.UrunNumarasi)
                {
                    kalem.Gram = gram;
                    kalem.KiloFiyati = fiyat;
                    kalem.UyariGram = 500;
                }
            }
        }
        Dogrula(_stok.Kaydet(kalemler));
    }

    private List<MusteriAraci> MusterileriEkle()
    {
        List<MusteriAraci> araclar = new List<MusteriAraci>();
        foreach ((string ad, string telefon, string plaka, string marka, string model, string kod) in Araclar)
        {
            MusteriAraci arac = new MusteriAraci();
            if (araclar.Count > 0 && araclar[araclar.Count - 1].AdSoyad == ad)
            {
                arac.MusteriId = araclar[araclar.Count - 1].MusteriId;
            }
            arac.AdSoyad = ad;
            arac.Telefon = telefon;
            arac.Plaka = plaka;
            arac.Marka = marka;
            arac.Model = model;
            arac.Yil = Yil;
            arac.RenkKodu = kod;
            arac.Aciklama = "Örnek kayıt";
            Dogrula(_musteriler.Kaydet(arac));
            araclar.Add(arac);
        }
        return araclar;
    }

    private void Sat(int kullaniciId, MusteriAraci arac, BoyaMarkasi boya, decimal litre, DateTime tarih)
    {
        Marka marka = AracServisi.MarkaBul(_araclar.MarkalariGetir(), arac.Marka)!;
        AracModeli model = AracServisi.ModelBul(_araclar.ModelleriGetir(marka.Id), arac.Model)!;
        Renk renk = BoyaServisi.RenkBul(_boyalar.ModelRenkleriGetir(model, arac.Yil), arac.RenkKodu)!;
        List<KarisimSatiri> satirlar = _boyalar.Hesapla(renk, boya.Id, litre);

        HesapKaydi hesap = new HesapKaydi();
        hesap.Tarih = tarih;
        hesap.Marka = arac.Marka;
        hesap.Model = arac.Model;
        hesap.Yil = arac.Yil;
        hesap.RenkKodu = renk.Kod;
        hesap.RenkAdi = renk.Ad;
        hesap.BoyaMarkasi = boya.Ad;
        hesap.Litre = litre;
        _gecmis.Kaydet(kullaniciId, hesap, satirlar);

        Satis satis = new Satis();
        satis.HesapId = hesap.Id;
        satis.AracId = arac.Id;
        satis.Tarih = tarih;
        satis.Maliyet = _stok.MaliyetHesapla(boya.Ad, satirlar).Tutar;
        satis.KdvOrani = KdvOrani;
        satis.Fiyat = SatisServisi.FiyatOner(satis.Maliyet, KarOrani, KdvOrani);
        satis.StokDustu = true;
        Dogrula(_satislar.Kaydet(satis, satirlar));
    }

    private static void Dogrula(IslemSonucu sonuc)
    {
        if (!sonuc.Basarili)
        {
            throw new InvalidOperationException(sonuc.Mesaj);
        }
    }

    private static IslemSonucu Sonuc(bool basarili, string mesaj)
    {
        IslemSonucu sonuc = new IslemSonucu();
        sonuc.Basarili = basarili;
        sonuc.Mesaj = mesaj;
        return sonuc;
    }
}