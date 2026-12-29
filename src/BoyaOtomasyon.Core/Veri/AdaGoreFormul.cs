using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace BoyaOtomasyon.Core.Veri;

/// <summary>
/// Formülü kayıtlı olmayan renkler için yalnızca renk adına bakarak genel bir ÖRNEK formül üretir.
/// Aynı ada benzeyen bütün renkler aynı formülü alır; gerçek boya karışımında kullanılamaz.
/// Adından rengi anlaşılmayan kayıtlar için formül üretilmez.
/// </summary>
internal static class AdaGoreFormul
{
    private const int LitreBasinaGram = 1000;

    // Renk | 1 litredeki pigmentler (gram). Kısaltmalar OrnekVeri.Urunler içindedir.
    private static readonly string[] Pigmentler =
    {
        "Beyaz|BYZ:820,SYH:4",
        "Siyah|KSY:300,MAV:12",
        "Gri|SYH:110,BYZ:160,MAV:8",
        "Gumus|SYH:22,BYZ:30",
        "Kirmizi|PKR:360,KRM:90",
        "Bordo|BRD:300,PKR:70,SYH:15",
        "Mavi|MAV:320,OKM:60",
        "Turkuaz|OKM:260,SAR:50,BYZ:60",
        "Yesil|OKM:210,SAR:170,SYH:25",
        "Kahve|OKR:220,BRD:90,SYH:80",
        "Bej|BYZ:420,OKR:90,SYH:12",
        "Altin|OKR:200,SAR:60,SYH:20",
        "Sari|SAR:420,BYZ:60",
        "Turuncu|PKR:210,SAR:230",
        "Mor|MAV:200,BRD:150,SYH:15",
        "Pembe|BYZ:480,PKR:130"
    };

    // Renk | tek başına geçen kelimeler | kelimenin sonunda da geçebilenler (TORNADOROT, SHADOWBLUE)
    private static readonly string[] AnaKelimeler =
    {
        "Beyaz|BLANC,BLANCHE,BIANCO,BIANCA,BLANCO,BRANCO,BILA|WHITE,WEISS",
        "Siyah|NOIR,NOIRE,NERO,NERA,NEGRO,PRETO,CERNA,BLACKSAPPHIRE|BLACK,SCHWARZ",
        "Gri|GRIS,GRIGIO,GRIGIA,CINZA,SEDA|GREY,GRAY,GRAU",
        "Gumus|ARGENT,ARGENTO,PLATA,PRATA|SILVER,SILBER",
        "Kirmizi|RED,ROUGE,ROSSO,ROSSA,ROJO,CERVENA,VERMELHO|ROT",
        "Bordo|BORDEAUX,BURGUNDY,MAROON|BORDEAUXROT",
        "Mavi|BLEU,BLU,AZUL,AZZURRO,MODRA|BLUE,BLAU",
        "Turkuaz|TURQUOISE,TEAL|TUERKIS,TURKIS",
        "Yesil|VERT,VERDE,ZELENA|GREEN,GRUEN,GRUN",
        "Kahve|BRUN,MARRONE,MARRON|BROWN,BRAUN",
        "Bej|BEIGE|BEIGE",
        "Altin|GOLD,OR,ORO,DORE|GOLD",
        "Sari|YELLOW,JAUNE,GIALLO,AMARILLO|GELB",
        "Turuncu|ORANGE,ARANCIO,ARANCIA|ORANGE",
        "Mor|PURPLE,VIOLET,VIOLETT,VIOLA|VIOLETT"
    };

    // Yalnızca ana renk kelimesi yoksa bakılır (GRAPHITGRUEN yeşildir, GRAPHITE gridir).
    private static readonly string[] YardimciKelimeler =
    {
        "Gri|ANTHRACITE,ANTHRAZIT,GRAPHITE,CARBON,CHARCOAL,TITANIUM,TITANE,TUNGSTEN,GRANITE,GUNMETAL|",
        "Gumus|PLATINUM,PLATINIUM,PLATIN,PLATINE,ALUMINIUM,PALLADIUM|",
        "Kirmizi|RUBY,SCARLET,CRIMSON|",
        "Bordo|CHERRY,GARNET,WINE,CLARET|",
        "Mavi|SAPPHIRE,NAVY,COBALT|",
        "Turkuaz|AQUA|",
        "Yesil|EMERALD,OLIVE,JADE|",
        "Kahve|BRONZE,BRONZO,COPPER,CHOCOLATE,MOCHA,TOFFEE,CAPPUCCINO|",
        "Bej|CHAMPAGNE,IVORY,IVOIRE,SAND,SABLE,CREAM|ELFENBEIN",
        "Mor|AMETHYST,AMETHIST,LILAC,LAVENDER|"
    };

    // En son bakılır: rengi söylemeyen ama tek bir rengi anlatan taş, bitki ve maden adları.
    // Dağ, şehir, hız gibi renk bildirmeyen adlar (DOLOMITES, STARDUST) bilerek eklenmez.
    private static readonly string[] CagrisimKelimeleri =
    {
        "Beyaz|GLACIER,ARCTIC,SNOWFLAKE,WHITEWATER,BLANK,GYPSE,GIVRE,SEASHELL|",
        "Siyah|CAVIAR,EBONY,OBSIDIAN,ONYX,PANTHERA,BLACKISH|",
        "Gri|CERAMIC,SLATE,ANVIL,PEWTER,STEEL,GUN,BATTLESHIP,TANK,HEMATITE,GALENA,STONE,MOONDUST,MICASTONE,SMOKESTONE,GRANNIT,TITANIO,TITAN,GREYISH|",
        "Gumus|BILLET,INGOT,STERLING,PALADIO,CHROMIUM,IRIDIUM,SILVERSTONE,SILVERESSENCE,SILBERBIRD,PRECIOUS METAL,POLISHED METAL,HEAVY METAL,SATIN METAL|",
        "Kirmizi|REDLINE,HOTCHILLIRED,CANYONRED,REDFIRE,IMPERIALRED,FIREPEPPER,VERMILLION,CARMINE,TOMATO,CAYENNE,LAVA|",
        "Bordo|SANGRIA,BURGUNDER,AMARANTE,CRANBERRY,BRANDYWINE,BELLADONNA,ROSEWOODRED|RUBIN",
        "Mavi|BLUISH,BLUEWATER,BLUESTONE,BLEUGRAPHIT,BLUEBERRY,MLUEBERRY,BLAUANTHRAZIT,CYAN,INDIGO,PERVINCA,LAGUNA,AZZ|",
        "Turkuaz|TURCHESE,PETROLIO,PETROL,PETROLMICA,AQUAMARINE,CARIBBEAN|",
        "Yesil|OLIVIN,OLIVINE,KHAKI,LIME,PISTACHE,GUACAMOLE,EUCALYPTUS,FERN,SPRUCE,SAGE,SAGEBRUSH,CHARTREUSE,GECKO,MINT,MINTY,GRASSHOPER,SHERWOOD,MATCHA,GIADA,FOREST,GRENN,GREN|OLIV,OLIVE",
        "Kahve|NOCCIOLA,PLANITBRONZE,VERMONTBRONZE,BRONZIT,CANELLE,OAK,ROSENHOLZ,MAHAGONI,CHESTNUT,WALNUT,COFFEE,ESPRESSO,CAFFE,CARAMEL,COCONUT,HAVANA,CHOCOLAT,CUIVRE,COBRE,COPPERTINO,SEPIA,AUBURN,BROWNSTONE,BRANDY,TRUFFLE,CARIBOU,HNEDA,MARROM,TERRA,TERRE D.OMBRE,ROSEWOOD,BRUNE,BROON,TAUPE|",
        "Bej|SANDSTONE,SABBIA,DUNE,GOBI,VANILLA,CASHMERE,AVORIO,CREME,CREMA,MATIVOIRE,FLAXEN,SANDAL,NUDE,BEZOVA|FENBEIN",
        "Altin|GOLDEN,BRASS|",
        "Sari|SUNFLOWER,GOLDYELLOW,LEMON,CITRUS,MUSTARD,OCRA,YELL,YELLOOW,AMARILOO,CALENDULA,SULFUR,SAFFRAN|",
        "Turuncu|MANGO,MANDARIN,MANDARINA,TANGERINE,PAPAYA,APRICOT,APRIKOT,PEACH,ORANGEBURST,ORANGEFLAME,AMBER,AMBRA|",
        "Mor|AUBERGINE,AUBER,PRUGNA,PRUNE,PLUM,PLUMMIST,MULBERRY,GRAPE,ULTRAVIOLET,AMETRIN,AMETYSTE,AMETISTA,LOBELIA,LILACK,IRIS|VIOLET",
        "Pembe|PINK,ROSE,MAGENTA,FUCHSIA,RASPBERRY,ROSEBUD,CERISE,CORALLO,CORAL,KORAL|"
    };

    private static readonly Regex Metalik = new Regex(
        @"\b(MET|METAL|METALLIC|METALIC|METALIK|METALLIQUE|METALLIZZATO|METALIZADO|MICA|M\.)", RegexOptions.CultureInvariant);
    private static readonly Regex Sedefli = new Regex(
        @"\b(PRL|PEARL|NACRE|NACREE|NACARADO|PERL\w*)", RegexOptions.CultureInvariant);
    private static readonly Regex Koyu = new Regex(
        @"\b(DARK|DK|DEEP|MIDNIGHT|NIGHT|FONCE|SCURO|DUNKEL\w*|TIEF\w*)", RegexOptions.CultureInvariant);
    private static readonly Regex Acik = new Regex(
        @"\b(LIGHT|LT|PALE|CLAIR|CHIARO|SKY|ICE|HELL\w*)\b", RegexOptions.CultureInvariant);

    private static readonly List<(string Renk, Regex Desen)> Ana = Derle(AnaKelimeler);
    private static readonly List<(string Renk, Regex Desen)> Yardimci = Derle(YardimciKelimeler);
    private static readonly List<(string Renk, Regex Desen)> Cagrisim = Derle(CagrisimKelimeleri);

    public static bool Var(string renkAdi)
    {
        return RenkBul(Duzenle(renkAdi)).Length > 0;
    }

    /// <summary>Addaki renk ailesi (Mavi, Gumus...) ve tonu: koyu -1, açık 1, belirtilmemiş 0. Rengi anlaşılmazsa aile boştur.</summary>
    public static (string Aile, int Ton) AileBul(string renkAdi)
    {
        string ad = Duzenle(renkAdi);
        int ton = 0;
        if (Koyu.IsMatch(ad))
        {
            ton = -1;
        }
        else if (Acik.IsMatch(ad))
        {
            ton = 1;
        }
        return (RenkBul(ad), ton);
    }

    /// <summary>Ürün kısaltması ve 1 litredeki gram; rengi anlaşılmazsa null.</summary>
    public static Dictionary<string, int>? Uret(string renkAdi)
    {
        string ad = Duzenle(renkAdi);
        string renk = RenkBul(ad);
        if (renk.Length == 0)
        {
            return null;
        }

        Dictionary<string, int> formul = PigmentleriOku(renk);
        bool sedefli = Sedefli.IsMatch(ad);
        // Gümüş ve altın her zaman efekt pigmentiyle yapılır.
        bool metalik = !sedefli && (Metalik.IsMatch(ad) || renk == "Gumus" || renk == "Altin");

        if (metalik)
        {
            Azalt(formul, renk == "Beyaz" ? 90 : 75);
            Ekle(formul, renk == "Gumus" ? "GMI" : "GMK", renk == "Gumus" ? 420 : 130);
            Ekle(formul, "EKM", 50);
        }
        else if (sedefli)
        {
            Azalt(formul, 80);
            Ekle(formul, SedefSec(renk), 70);
        }

        // Beyazın koyusu, siyahın açığı başka bir renk olurdu; onlarda koyuluğa bakılmaz.
        if (renk != "Beyaz" && renk != "Siyah")
        {
            if (Koyu.IsMatch(ad))
            {
                Ekle(formul, "SYH", 60);
            }
            else if (Acik.IsMatch(ad))
            {
                Azalt(formul, 60);
                Ekle(formul, "BYZ", 150);
            }
        }

        int toplam = 0;
        foreach (int gram in formul.Values)
        {
            toplam += gram;
        }
        Ekle(formul, "SFF", LitreBasinaGram - toplam);
        return formul;
    }

    /// <summary>Birden çok renk geçiyorsa sonuncusu esastır: "SILVER GREY" gridir.</summary>
    private static string RenkBul(string ad)
    {
        string bulunan = SonRenk(ad, Ana);
        if (bulunan.Length == 0)
        {
            bulunan = SonRenk(ad, Yardimci);
        }
        if (bulunan.Length == 0)
        {
            bulunan = SonRenk(ad, Cagrisim);
        }
        return bulunan;
    }

    private static string SonRenk(string ad, List<(string Renk, Regex Desen)> desenler)
    {
        string bulunan = "";
        int enSon = -1;
        foreach ((string renk, Regex desen) in desenler)
        {
            foreach (Match eslesme in desen.Matches(ad))
            {
                int bitis = eslesme.Index + eslesme.Length;
                if (bitis > enSon)
                {
                    enSon = bitis;
                    bulunan = renk;
                }
            }
        }
        return bulunan;
    }

    private static List<(string Renk, Regex Desen)> Derle(string[] satirlar)
    {
        List<(string Renk, Regex Desen)> desenler = new List<(string Renk, Regex Desen)>();
        foreach (string satir in satirlar)
        {
            string[] alan = satir.Split('|');
            string desen = @"\b(" + alan[1].Replace(',', '|') + @")\b";
            if (alan[2].Length > 0)
            {
                desen += @"|(?<!\bCAR)(" + alan[2].Replace(',', '|') + @")\b";
            }
            desenler.Add((alan[0], new Regex(desen, RegexOptions.CultureInvariant)));
        }
        return desenler;
    }

    private static string SedefSec(string renk)
    {
        if (renk == "Mavi" || renk == "Turkuaz" || renk == "Mor" || renk == "Yesil")
        {
            return "SDM";
        }
        if (renk == "Kirmizi" || renk == "Bordo" || renk == "Turuncu" || renk == "Kahve" || renk == "Pembe")
        {
            return "SDK";
        }
        return "SDB";
    }

    private static Dictionary<string, int> PigmentleriOku(string renk)
    {
        Dictionary<string, int> pigmentler = new Dictionary<string, int>();
        foreach (string satir in Pigmentler)
        {
            string[] alan = satir.Split('|');
            if (alan[0] != renk)
            {
                continue;
            }
            foreach (string bilesen in alan[1].Split(','))
            {
                string[] parca = bilesen.Split(':');
                pigmentler.Add(parca[0], int.Parse(parca[1], CultureInfo.InvariantCulture));
            }
        }
        return pigmentler;
    }

    private static void Azalt(Dictionary<string, int> formul, int yuzde)
    {
        foreach (string kisaltma in new List<string>(formul.Keys))
        {
            formul[kisaltma] = Math.Max(1, formul[kisaltma] * yuzde / 100);
        }
    }

    private static void Ekle(Dictionary<string, int> formul, string kisaltma, int gram)
    {
        formul.TryGetValue(kisaltma, out int eski);
        formul[kisaltma] = eski + gram;
    }

    /// <summary>Büyük harfe çevirir ve aksanları atar (Nacré -> NACRE).</summary>
    private static string Duzenle(string ad)
    {
        StringBuilder sonuc = new StringBuilder();
        foreach (char harf in (ad ?? "").ToUpperInvariant().Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(harf) != UnicodeCategory.NonSpacingMark)
            {
                sonuc.Append(harf);
            }
        }
        return sonuc.ToString().Replace("ß", "SS");
    }
}