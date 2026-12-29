using System.Globalization;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;

namespace BoyaOtomasyon.Core.Servisler;

/// <summary>
/// Fotoğraftaki baskın renkleri bulur ve benzeyen boya kodlarını önerir.
/// Pikseller ML.NET K-Means ile (gözetimsiz öğrenme) gruplanır; model her fotoğrafta bu bilgisayarda yeniden eğitilir.
/// </summary>
public class RenkTanimaServisi
{
    private const int GrupSayisi = 4;
    private const int EnFazlaOneri = 40;

    /// <summary>Beyaz boyanın iyi ışıktaki parlaklığı (Lab L).</summary>
    private const double BeyazParlakligi = 96;

    /// <summary>Bu farktan uzaktaki kodlar başka bir renktir, önerilmez.</summary>
    private const double EnFazlaFark = 22;

    /// <summary>Bundan yakın gruplar aynı rengin ışık farkıdır, birleştirilir.</summary>
    private const double AyniRenkFarki = 8;

    // Aile | ekranda yazan ad | koyu, orta ve açık tonun temsilî rengi
    private static readonly string[] Aileler =
    {
        "Beyaz|Beyaz|#E6E7E3|#F4F5F2|#FAFAF8",
        "Siyah|Siyah|#0C0D0F|#131418|#26282C",
        "Gri|Gri|#3E4145|#6B6E72|#96999C",
        "Gumus|Gümüş|#9A9DA0|#B4B6B7|#CDCFD0",
        "Kirmizi|Kırmızı|#8C0F18|#B8121B|#DB3A38",
        "Bordo|Bordo|#3A1016|#6B1420|#85283A",
        "Mavi|Mavi|#17243D|#1A4F94|#7FA9D0",
        "Turkuaz|Turkuaz|#0C4A52|#14808A|#6FBFC4",
        "Yesil|Yeşil|#16342A|#2F6B45|#8DB48C",
        "Kahve|Kahverengi|#33231B|#5E4231|#8C6A50",
        "Bej|Bej|#A8997F|#CDBFA3|#E4DBC6",
        "Altin|Altın|#83693A|#B0935A|#D0BA86",
        "Sari|Sarı|#C79A10|#F0C419|#F6DE6E",
        "Turuncu|Turuncu|#B54A12|#E3661B|#F0935A",
        "Mor|Mor|#2E1D3F|#5A3A78|#9C86B8",
        "Pembe|Pembe|#B0476E|#DB7C9D|#EDB6C6"
    };

    private static readonly Dictionary<string, AileBilgisi> AileTablosu = AileleriOku();

    /// <summary>Pikseller sırayla kırmızı, yeşil, mavi baytlarıdır. Sonuç, payı büyük olandan küçüğe sıralıdır.</summary>
    public List<BaskinRenk> BaskinRenkleriBul(byte[] rgbPikseller)
    {
        ArgumentNullException.ThrowIfNull(rgbPikseller);
        if (rgbPikseller.Length == 0 || rgbPikseller.Length % 3 != 0)
        {
            throw new ArgumentException("Her piksel için üç bayt gerekir.", nameof(rgbPikseller));
        }

        List<Piksel> pikseller = new List<Piksel>();
        HashSet<int> farkliRenkler = new HashSet<int>();
        for (int i = 0; i < rgbPikseller.Length; i += 3)
        {
            byte r = rgbPikseller[i];
            byte g = rgbPikseller[i + 1];
            byte b = rgbPikseller[i + 2];
            farkliRenkler.Add(r << 16 | g << 8 | b);
            Lab renk = LabaCevir(r, g, b);
            pikseller.Add(new Piksel { Ozellikler = new float[] { (float)renk.L, (float)renk.A, (float)renk.B } });
        }

        List<Grup> gruplar = Grupla(pikseller, Math.Min(GrupSayisi, farkliRenkler.Count));
        YakinlariBirlestir(gruplar);
        gruplar.Sort(BuyukGrupOnce);

        List<BaskinRenk> sonuc = new List<BaskinRenk>();
        foreach (Grup grup in gruplar)
        {
            BaskinRenk renk = new BaskinRenk();
            renk.HexRenk = HexeCevir(grup.Merkez);
            renk.Aile = GolgedeBeyazOlabilir(grup.Merkez) ? "Gümüş veya beyaz" : EnYakinAile(grup.Merkez);
            renk.Oran = (double)grup.Adet / pikseller.Count;
            sonuc.Add(renk);
        }
        return sonuc;
    }

    /// <summary>
    /// Verilen renge benzeyen kodlar, en yakın olan önce. Ekran rengi olan kod kendi rengiyle,
    /// olmayan kod adındaki renk ailesinin temsilî rengiyle karşılaştırılır.
    /// </summary>
    public List<RenkOnerisi> Oner(string hexRenk, List<Renk> renkler)
    {
        ArgumentNullException.ThrowIfNull(renkler);
        Lab aranan = HextenLaba(hexRenk);
        bool golgedeBeyaz = GolgedeBeyazOlabilir(aranan);
        Lab aydinlik = new Lab(BeyazParlakligi, aranan.A, aranan.B);
        List<RenkOnerisi> oneriler = new List<RenkOnerisi>();
        foreach (Renk renk in renkler)
        {
            RenkOnerisi oneri = new RenkOnerisi();
            oneri.Renk = renk;
            if (renk.HexRenk.Length > 0)
            {
                Lab kodRengi = HextenLaba(renk.HexRenk);
                oneri.Fark = Fark(aranan, kodRengi);
                if (golgedeBeyaz)
                {
                    oneri.Fark = Math.Min(oneri.Fark, Fark(aydinlik, kodRengi));
                }
            }
            else
            {
                (string aile, int ton) = AdaGoreFormul.AileBul(renk.Ad);
                if (!AileTablosu.TryGetValue(aile, out AileBilgisi? bilgi))
                {
                    continue;
                }
                oneri.AdaGore = true;
                oneri.Fark = AileFarki(aranan, bilgi, ton);
                if (golgedeBeyaz)
                {
                    oneri.Fark = Math.Min(oneri.Fark, AileFarki(aydinlik, bilgi, ton));
                }
            }
            if (oneri.Fark <= EnFazlaFark)
            {
                oneriler.Add(oneri);
            }
        }
        oneriler.Sort(YakinOlanOnce);
        if (oneriler.Count > EnFazlaOneri)
        {
            oneriler.RemoveRange(EnFazlaOneri, oneriler.Count - EnFazlaOneri);
        }
        return oneriler;
    }

    /// <summary>
    /// Gölgede çekilen beyaz araç fotoğrafta açık gri çıkar ve gümüşten ayırt edilemez.
    /// Bu tonlarda kesin konuşulmaz, iki ailenin kodları da önerilir.
    /// </summary>
    private static bool GolgedeBeyazOlabilir(Lab renk)
    {
        return renk.L >= 60 && renk.L <= 88 && Math.Sqrt(renk.A * renk.A + renk.B * renk.B) <= 6;
    }

    private static List<Grup> Grupla(List<Piksel> pikseller, int grupSayisi)
    {
        // Tek renkte öğrenilecek bir ayrım yoktur.
        if (grupSayisi == 1)
        {
            Grup tek = new Grup();
            foreach (Piksel piksel in pikseller)
            {
                tek.Ekle(piksel.Ozellikler);
            }
            return new List<Grup> { tek };
        }

        // Sabit tohum ve tek iş parçacığı: aynı fotoğraf her zaman aynı sonucu verir.
        MLContext ml = new MLContext(seed: 1);
        IDataView veri = ml.Data.LoadFromEnumerable(pikseller);
        KMeansTrainer.Options secenekler = new KMeansTrainer.Options();
        secenekler.FeatureColumnName = nameof(Piksel.Ozellikler);
        secenekler.NumberOfClusters = grupSayisi;
        secenekler.NumberOfThreads = 1;
        ITransformer model = ml.Clustering.Trainers.KMeans(secenekler).Fit(veri);

        Dictionary<uint, Grup> gruplar = new Dictionary<uint, Grup>();
        IDataView tahminler = model.Transform(veri);
        foreach (PikselTahmini tahmin in ml.Data.CreateEnumerable<PikselTahmini>(tahminler, false))
        {
            if (!gruplar.TryGetValue(tahmin.Grup, out Grup? grup))
            {
                grup = new Grup();
                gruplar.Add(tahmin.Grup, grup);
            }
            grup.Ekle(tahmin.Ozellikler);
        }
        return new List<Grup>(gruplar.Values);
    }

    private static void YakinlariBirlestir(List<Grup> gruplar)
    {
        for (int i = 0; i < gruplar.Count; i++)
        {
            for (int j = gruplar.Count - 1; j > i; j--)
            {
                if (Fark(gruplar[i].Merkez, gruplar[j].Merkez) < AyniRenkFarki)
                {
                    gruplar[i].Kat(gruplar[j]);
                    gruplar.RemoveAt(j);
                    // Merkez kaydı; kalan gruplara baştan bakılır.
                    j = gruplar.Count;
                }
            }
        }
    }

    private static int BuyukGrupOnce(Grup sol, Grup sag)
    {
        return sag.Adet.CompareTo(sol.Adet);
    }

    private static int YakinOlanOnce(RenkOnerisi sol, RenkOnerisi sag)
    {
        int sonuc = sol.Fark.CompareTo(sag.Fark);
        if (sonuc == 0)
        {
            sonuc = string.CompareOrdinal(sol.Kod, sag.Kod);
        }
        return sonuc;
    }

    private static string EnYakinAile(Lab renk)
    {
        string enYakin = "";
        double enAz = double.MaxValue;
        foreach (AileBilgisi bilgi in AileTablosu.Values)
        {
            double fark = AileFarki(renk, bilgi, 0);
            if (fark < enAz)
            {
                enAz = fark;
                enYakin = bilgi.Ad;
            }
        }
        return enYakin;
    }

    /// <summary>Ton belliyse yalnızca o tona, değilse en yakın tona olan fark.</summary>
    private static double AileFarki(Lab renk, AileBilgisi bilgi, int ton)
    {
        if (ton != 0)
        {
            return Fark(renk, bilgi.Tonlar[ton + 1]);
        }
        double enAz = double.MaxValue;
        foreach (Lab aday in bilgi.Tonlar)
        {
            enAz = Math.Min(enAz, Fark(renk, aday));
        }
        return enAz;
    }

    /// <summary>
    /// Delta E (CIE76), parlaklık farkı yarım sayılarak: fotoğrafta gölge ve ışık parlaklığı renk tonundan çok değiştirir.
    /// </summary>
    private static double Fark(Lab sol, Lab sag)
    {
        double l = (sol.L - sag.L) / 2;
        double a = sol.A - sag.A;
        double b = sol.B - sag.B;
        return Math.Sqrt(l * l + a * a + b * b);
    }

    private static Lab HextenLaba(string hex)
    {
        string metin = (hex ?? "").Trim().TrimStart('#');
        if (metin.Length != 6 || !int.TryParse(metin, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int sayi))
        {
            throw new ArgumentException("Renk #RRGGBB biçiminde olmalıdır.", nameof(hex));
        }
        return LabaCevir((byte)(sayi >> 16), (byte)(sayi >> 8), (byte)sayi);
    }

    /// <summary>sRGB'yi, renk farkları göze göre ölçülebilen CIE Lab uzayına çevirir (D65).</summary>
    private static Lab LabaCevir(byte kirmizi, byte yesil, byte mavi)
    {
        double r = Dogrusal(kirmizi);
        double g = Dogrusal(yesil);
        double b = Dogrusal(mavi);
        double x = LabEgrisi((0.4124564 * r + 0.3575761 * g + 0.1804375 * b) / 0.95047);
        double y = LabEgrisi(0.2126729 * r + 0.7151522 * g + 0.0721750 * b);
        double z = LabEgrisi((0.0193339 * r + 0.1191920 * g + 0.9503041 * b) / 1.08883);
        return new Lab(116 * y - 16, 500 * (x - y), 200 * (y - z));
    }

    private static string HexeCevir(Lab renk)
    {
        double fy = (renk.L + 16) / 116;
        double x = LabTersi(fy + renk.A / 500) * 0.95047;
        double y = LabTersi(fy);
        double z = LabTersi(fy - renk.B / 200) * 1.08883;
        int r = Bayt(3.2404542 * x - 1.5371385 * y - 0.4985314 * z);
        int g = Bayt(-0.9692660 * x + 1.8760108 * y + 0.0415560 * z);
        int b = Bayt(0.0556434 * x - 0.2040259 * y + 1.0572252 * z);
        return "#" + r.ToString("X2") + g.ToString("X2") + b.ToString("X2");
    }

    private static double Dogrusal(byte deger)
    {
        double oran = deger / 255.0;
        return oran <= 0.04045 ? oran / 12.92 : Math.Pow((oran + 0.055) / 1.055, 2.4);
    }

    private static int Bayt(double dogrusal)
    {
        double oran = dogrusal <= 0.0031308 ? dogrusal * 12.92 : 1.055 * Math.Pow(dogrusal, 1 / 2.4) - 0.055;
        return (int)Math.Round(Math.Clamp(oran, 0, 1) * 255);
    }

    private static double LabEgrisi(double t)
    {
        return t > 216.0 / 24389 ? Math.Cbrt(t) : (24389.0 / 27 * t + 16) / 116;
    }

    private static double LabTersi(double t)
    {
        double kup = t * t * t;
        return kup > 216.0 / 24389 ? kup : (116 * t - 16) * 27 / 24389;
    }

    private static Dictionary<string, AileBilgisi> AileleriOku()
    {
        Dictionary<string, AileBilgisi> tablo = new Dictionary<string, AileBilgisi>();
        foreach (string satir in Aileler)
        {
            string[] alan = satir.Split('|');
            AileBilgisi bilgi = new AileBilgisi();
            bilgi.Ad = alan[1];
            bilgi.Tonlar = new Lab[] { HextenLaba(alan[2]), HextenLaba(alan[3]), HextenLaba(alan[4]) };
            tablo.Add(alan[0], bilgi);
        }
        return tablo;
    }

    private readonly record struct Lab(double L, double A, double B);

    private sealed class AileBilgisi
    {
        public string Ad { get; set; } = "";

        /// <summary>Sırayla koyu, orta, açık.</summary>
        public Lab[] Tonlar { get; set; } = Array.Empty<Lab>();
    }

    private sealed class Grup
    {
        private double _l;
        private double _a;
        private double _b;

        public int Adet { get; private set; }

        public Lab Merkez
        {
            get { return new Lab(_l / Adet, _a / Adet, _b / Adet); }
        }

        public void Ekle(float[] lab)
        {
            _l += lab[0];
            _a += lab[1];
            _b += lab[2];
            Adet++;
        }

        public void Kat(Grup diger)
        {
            _l += diger._l;
            _a += diger._a;
            _b += diger._b;
            Adet += diger.Adet;
        }
    }

    private sealed class Piksel
    {
        [VectorType(3)]
        public float[] Ozellikler { get; set; } = Array.Empty<float>();
    }

    private sealed class PikselTahmini
    {
        [ColumnName("PredictedLabel")]
        public uint Grup { get; set; }

        [VectorType(3)]
        public float[] Ozellikler { get; set; } = Array.Empty<float>();
    }
}
