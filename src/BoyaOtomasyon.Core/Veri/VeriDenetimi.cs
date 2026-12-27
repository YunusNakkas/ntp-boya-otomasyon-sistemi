using System.Globalization;
using System.Text.RegularExpressions;

namespace BoyaOtomasyon.Core.Veri;

/// <summary>
/// Katalog satırlarını veritabanına yüklemeden denetler ve bulduğu bütün sorunları listeler.
/// Satır biçimleri OrnekVeri içinde açıklanır.
/// </summary>
internal static class VeriDenetimi
{
    // Kod alanına en fazla 20 karakter yazılabilir.
    private const int EnUzunKod = 20;

    // 1990 öncesi yıllar uygulamada yazılamaz; bu yıldan önce biten kayıt hiç görünmez.
    private const int EnEskiYil = 1990;

    public static List<string> Denetle(string[] urunler, string[] modeller, string[] renkler)
    {
        List<string> sorunlar = new List<string>();
        HashSet<string> kisaltmalar = UrunleriDenetle(urunler, sorunlar);
        HashSet<string> markalar = ModelleriDenetle(modeller, sorunlar);
        RenkleriDenetle(renkler, markalar, kisaltmalar, sorunlar);
        return sorunlar;
    }

    /// <summary>
    /// Katalog.txt satırlarını denetler. Aynı model farklı yıllar için yeniden başlayabilir;
    /// aynı modelde aynı kod ve ilk yıl ise yinelenemez.
    /// </summary>
    public static List<string> KatalogDenetle(IEnumerable<string> satirlar)
    {
        List<string> sorunlar = new List<string>();
        HashSet<string> kodlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string arac = "";
        foreach (string satir in satirlar)
        {
            if (satir.StartsWith('@'))
            {
                string[]? baslik = AlanlaraAyir(satir.Substring(1), 5, "Araç", sorunlar);
                if (baslik == null)
                {
                    arac = satir;
                    continue;
                }
                arac = baslik[0] + " " + baslik[1];
                YillariDenetle(baslik[2], baslik[3], arac, sorunlar);
                if (!baslik[4].StartsWith("https://") && !baslik[4].StartsWith("http://"))
                {
                    sorunlar.Add("Kaynak adresi yok: " + arac);
                }
                continue;
            }

            string[]? alan = AlanlaraAyir(satir, 4, "Katalog", sorunlar);
            if (alan == null)
            {
                continue;
            }
            string yer = arac + " " + satir;
            if (arac.Length == 0)
            {
                sorunlar.Add("Araç başlığından önce renk var: " + satir);
            }
            if (alan[0].Length > EnUzunKod)
            {
                sorunlar.Add("Renk kodu hatalı: " + yer);
            }
            if (!kodlar.Add(arac + "|" + alan[0] + "|" + alan[2]))
            {
                sorunlar.Add("Renk kodu yineleniyor: " + yer);
            }
            YillariDenetle(alan[2], alan[3], yer, sorunlar);
        }
        return sorunlar;
    }

    private static HashSet<string> UrunleriDenetle(string[] urunler, List<string> sorunlar)
    {
        HashSet<string> kisaltmalar = new HashSet<string>();
        HashSet<string> numaralar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string satir in urunler)
        {
            string[]? alan = AlanlaraAyir(satir, 5, "Ürün", sorunlar);
            if (alan == null)
            {
                continue;
            }
            if (!kisaltmalar.Add(alan[0]))
            {
                sorunlar.Add("Ürün kısaltması yineleniyor: " + satir);
            }
            // Numara iki boya markasında da geçerse formül satırı yanlış ürüne bağlanır.
            if (!numaralar.Add(alan[1]) || !numaralar.Add(alan[3]))
            {
                sorunlar.Add("Ürün numarası yineleniyor: " + satir);
            }
        }
        return kisaltmalar;
    }

    private static HashSet<string> ModelleriDenetle(string[] modeller, List<string> sorunlar)
    {
        HashSet<string> markalar = new HashSet<string>();
        foreach (string satir in modeller)
        {
            string[]? alan = AlanlaraAyir(satir, 2, "Model", sorunlar);
            if (alan == null)
            {
                continue;
            }
            if (!markalar.Add(alan[0]))
            {
                sorunlar.Add("Marka yineleniyor: " + alan[0]);
            }

            HashSet<string> adlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string model in alan[1].Split(','))
            {
                string yer = alan[0] + " " + model;
                string[] parca = model.Split(':');
                if (parca.Length != 2 || parca[0].Length == 0 || parca[0] != parca[0].Trim())
                {
                    sorunlar.Add("Model biçimi hatalı: " + yer);
                    continue;
                }
                if (!adlar.Add(parca[0]))
                {
                    sorunlar.Add("Model yineleniyor: " + yer);
                }

                string[] yillar = parca[1].Split('-');
                if (yillar.Length != 2)
                {
                    sorunlar.Add("Yıl aralığı hatalı: " + yer);
                    continue;
                }
                YillariDenetle(yillar[0], yillar[1], yer, sorunlar);
            }
        }
        return markalar;
    }

    private static void RenkleriDenetle(
        string[] renkler, HashSet<string> markalar, HashSet<string> kisaltmalar, List<string> sorunlar)
    {
        // Uygulama kodu büyük/küçük harfe bakmadan arar.
        HashSet<string> kodlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string satir in renkler)
        {
            string[]? alan = AlanlaraAyir(satir, 7, "Renk", sorunlar);
            if (alan == null)
            {
                continue;
            }
            if (!markalar.Contains(alan[0]))
            {
                sorunlar.Add("Rengin markası kayıtlı değil: " + satir);
            }
            if (alan[1].Length > EnUzunKod || !Regex.IsMatch(alan[1], "^[A-Za-z0-9][A-Za-z0-9 /.-]*$"))
            {
                sorunlar.Add("Renk kodu hatalı: " + satir);
            }
            if (!kodlar.Add(alan[0] + "|" + alan[1]))
            {
                sorunlar.Add("Renk kodu yineleniyor: " + satir);
            }
            if (!Regex.IsMatch(alan[3], "^#[0-9A-Fa-f]{6}$"))
            {
                sorunlar.Add("Önizleme rengi #RRGGBB biçiminde değil: " + satir);
            }
            YillariDenetle(alan[4], alan[5], satir, sorunlar);
            FormuluDenetle(alan[6], satir, kisaltmalar, sorunlar);
        }
    }

    private static void FormuluDenetle(
        string formul, string satir, HashSet<string> kisaltmalar, List<string> sorunlar)
    {
        HashSet<string> kullanilanlar = new HashSet<string>();
        foreach (string bilesen in formul.Split(','))
        {
            string[] parca = bilesen.Split(':');
            if (parca.Length != 2 || !SayiMi(parca[1], out int gram) || gram <= 0)
            {
                sorunlar.Add("Formül bileşeni hatalı (" + bilesen + "): " + satir);
                continue;
            }
            if (!kisaltmalar.Contains(parca[0]))
            {
                sorunlar.Add("Formüldeki ürün kayıtlı değil (" + parca[0] + "): " + satir);
            }
            if (!kullanilanlar.Add(parca[0]))
            {
                sorunlar.Add("Formülde ürün yineleniyor (" + parca[0] + "): " + satir);
            }
        }
    }

    private static void YillariDenetle(string baslangic, string bitis, string yer, List<string> sorunlar)
    {
        if (!SayiMi(baslangic, out int ilk) || !SayiMi(bitis, out int son)
            || ilk < 1900 || ilk > son || son < EnEskiYil || son > DateTime.Today.Year + 1)
        {
            sorunlar.Add("Yıl aralığı hatalı (" + baslangic + "-" + bitis + "): " + yer);
        }
    }

    private static bool SayiMi(string metin, out int sayi)
    {
        return int.TryParse(metin, NumberStyles.None, CultureInfo.InvariantCulture, out sayi);
    }

    /// <summary>Alan sayısı yanlışsa null döner; boş veya kenarında boşluk olan alanı da bildirir.</summary>
    private static string[]? AlanlaraAyir(string satir, int alanSayisi, string tur, List<string> sorunlar)
    {
        string[] alan = satir.Split('|');
        if (alan.Length != alanSayisi)
        {
            sorunlar.Add(tur + " satırında " + alanSayisi + " alan olmalı: " + satir);
            return null;
        }
        foreach (string deger in alan)
        {
            if (deger.Length == 0 || deger != deger.Trim())
            {
                sorunlar.Add(tur + " satırında boş veya kenarı boşluklu alan var: " + satir);
                break;
            }
        }
        return alan;
    }
}
