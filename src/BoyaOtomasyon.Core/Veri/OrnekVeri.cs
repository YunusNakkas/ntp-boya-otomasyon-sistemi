using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Veri;

/// <summary>
/// Katalog verileri. Ürün numaraları ve renk kodlarının kaynakları KAYNAKLAR.md dosyasındadır.
/// FORMÜL GRAMLARI ÖRNEKTİR: üreticilerin formülleri herkese açık değildir,
/// gerçek boya karışımında kullanılmamalıdır. Model yılları yaklaşıktır.
/// </summary>
internal static class OrnekVeri
{
    private const string Standox = "Standox Standoblue";
    private const string Duxone = "Duxone Basecoat";

    // Kısaltma | Standoblue numarası | adı | Duxone numarası | adı
    private static readonly string[] Urunler =
    {
        "BYZ|MIX 151|White|DX701|White",
        "SYH|MIX 152|Black|DX707|Black",
        "KSY|MIX 180|Midnight Black|DX708|Jet Black",
        "MAV|MIX 172|Blue|DX781|Medium Blue",
        "OKM|MIX 171|Ocean Blue|DX780|Ocean Blue",
        "KRM|MIX 166|Red|DX795|Red",
        "PKR|MIX 165|Brilliant Red|DX793|Vivid Red",
        "BRD|MIX 163|Maroon|DX797|Maroon",
        "SAR|MIX 158|Yellow|DX788|Golden Yellow",
        "OKR|MIX 156|Ochre|DX766|Clay Yellow",
        "GMI|MIX 135|Silver Dollar Fine|DX617|Fine Platinum",
        "GMK|MIX 138|Silverdollar Coarse|DX613|Coarse Platinum",
        "SDB|MIX 111|White Pearl|DX665|Medium Flake Pearl White",
        "SDM|MIX 119|Blue Pearl Fine|DX644|Blue Pearl",
        "SDK|MIX 115|Red Pearl Fine|DX635|Red Pearl",
        "EKM|MIX 199|Metallic Additive|DX040|Metallic Additive",
        "SFF|MIX 191|Transparent|DX056|Blending Additive"
    };

    // Marka | Model:başlangıç-bitiş, ...
    private static readonly string[] Modeller =
    {
        "Fiat|Egea:2015-2026,Linea:2007-2018,Doblo:2001-2026,Fiorino:2007-2024,Punto:1994-2018,Grande Punto:2005-2012,Albea:2002-2012,Palio:1998-2012,Siena:1998-2012,Panda:2003-2026,500:2007-2026,500L:2012-2022,500X:2014-2024,Bravo:2007-2014,Stilo:2001-2008,Marea:1996-2007,Ducato:1994-2026,Tipo:1990-2000,Uno:1990-2002",
        "Renault|Clio:1990-2026,Megane:1995-2026,Symbol:1999-2021,Taliant:2021-2026,Fluence:2009-2017,Captur:2013-2026,Kadjar:2015-2022,Austral:2022-2026,Koleos:2008-2024,Laguna:1994-2015,Latitude:2010-2015,Talisman:2015-2022,Scenic:1996-2026,Kangoo:1998-2026,Twingo:1993-2024,Trafic:2001-2026,Master:1998-2026,Zoe:2012-2024",
        "Dacia|Duster:2010-2026,Sandero:2008-2026,Sandero Stepway:2009-2026,Logan:2004-2026,Logan MCV:2006-2020,Lodgy:2012-2022,Dokker:2012-2021,Jogger:2021-2026,Spring:2021-2026",
        "Volkswagen|Golf:1990-2026,Polo:1994-2026,Passat:1990-2026,Passat CC:2008-2017,Jetta:2005-2018,Bora:1998-2005,Tiguan:2007-2026,T-Roc:2017-2026,T-Cross:2018-2026,Taigo:2021-2026,Touareg:2002-2026,Touran:2003-2026,Arteon:2017-2024,Scirocco:2008-2017,Beetle:1998-2019,Caddy:1996-2026,Transporter:1990-2026,Amarok:2010-2026",
        "Skoda|Octavia:1996-2026,Fabia:1999-2026,Superb:2001-2026,Rapid:2012-2019,Scala:2019-2026,Kamiq:2019-2026,Karoq:2017-2026,Kodiaq:2016-2026,Roomster:2006-2015,Yeti:2009-2017,Citigo:2011-2020",
        "Toyota|Corolla:1990-2026,Yaris:1999-2026,Yaris Cross:2020-2026,Auris:2006-2018,Avensis:1997-2018,Camry:1991-2026,C-HR:2016-2026,RAV4:1994-2026,Verso:2009-2018,Land Cruiser:1990-2026,Hilux:1990-2026,Proace City:2020-2026,Prius:1997-2026",
        "Ford|Focus:1998-2025,Fiesta:1990-2023,Mondeo:1993-2022,Escort:1990-2002,Fusion:2002-2012,B-Max:2012-2017,C-Max:2003-2019,EcoSport:2013-2022,Puma:2019-2026,Kuga:2008-2026,Ka:1996-2020,Tourneo Courier:2014-2026,Transit Courier:2014-2026,Tourneo Connect:2002-2026,Transit Connect:2002-2026,Transit:1990-2026,Ranger:1999-2026",
        "Opel|Astra:1991-2026,Corsa:1993-2026,Vectra:1990-2008,Insignia:2008-2022,Mokka:2012-2026,Crossland:2017-2024,Grandland:2017-2026,Meriva:2003-2017,Zafira:1999-2019,Combo:1994-2026,Tigra:1994-2009,Adam:2012-2019,Karl:2015-2019",
        "Peugeot|106:1991-2003,206:1998-2012,207:2006-2014,208:2012-2026,301:2012-2022,306:1993-2002,307:2001-2008,308:2007-2026,407:2004-2011,408:2022-2026,508:2010-2025,2008:2013-2026,3008:2008-2026,5008:2009-2026,Partner:1996-2026,Rifter:2018-2026,Bipper:2007-2017,Expert:1995-2026,Boxer:1994-2026",
        "Citroen|C1:2005-2022,C2:2003-2009,C3:2002-2026,C3 Aircross:2017-2026,C4:2004-2026,C4 X:2022-2026,C4 Cactus:2014-2020,C5:2001-2017,C5 Aircross:2018-2026,C-Elysee:2012-2022,Saxo:1996-2004,Xsara:1997-2006,Berlingo:1996-2026,Nemo:2007-2017,Jumpy:1995-2026,Jumper:1994-2026",
        "Hyundai|i10:2007-2026,i20:2008-2026,i20 Active:2015-2020,i30:2007-2026,Accent:1994-2023,Accent Blue:2011-2018,Accent Era:2006-2012,Getz:2002-2011,Elantra:1990-2026,Bayon:2021-2026,Kona:2017-2026,Tucson:2004-2026,ix35:2009-2015,ix20:2010-2019,Santa Fe:2000-2026,Matrix:2001-2010,Sonata:1990-2026",
        "Kia|Picanto:2004-2026,Rio:2000-2023,Ceed:2006-2026,Cerato:2004-2024,Stonic:2017-2026,Sportage:1993-2026,Sorento:2002-2026,Niro:2016-2026,XCeed:2019-2026,Soul:2008-2025,Venga:2009-2019,Pride:1990-2000",
        "Honda|Civic:1990-2026,City:2002-2026,Accord:1990-2026,Jazz:2001-2026,CR-V:1995-2026,HR-V:1999-2026,CR-Z:2010-2016,Legend:1990-2012"
    };

    // Marka | Kod | Ad | Hex | Başlangıç | Bitiş | 1 litre örnek formül (gram)
    // Kaynakta yıl aralığı verilmeyen kodlar 1990-2026 olarak bırakılmıştır.
    private static readonly string[] Renkler =
    {
        "Fiat|249|Bianco Banchisa|#F4F5F0|1990|2026|BYZ:820,SYH:4,OKR:6,SFF:270",
        "Fiat|612|Grigio Maestro Metalik|#8D9093|1990|2026|GMI:310,SYH:70,BYZ:35,EKM:55,SFF:530",
        "Fiat|695|Grigio Quarzo Metalik|#5E6164|1990|2026|GMK:250,SYH:135,MAV:12,EKM:50,SFF:553",
        "Fiat|718|Nero Cinema Metalik|#17181B|1990|2026|KSY:300,GMI:20,MAV:15,SFF:665",
        "Fiat|632|Nero Metalik|#1B1C20|1990|2026|SYH:310,SDM:25,EKM:30,SFF:635",
        "Fiat|293|Rosso Esuberante|#8F1420|1990|2026|BRD:290,PKR:110,SDK:70,SFF:530",
        "Renault|369|Blanc Glacier|#F6F7F5|1990|2026|BYZ:830,SYH:3,MAV:4,SFF:263",
        "Renault|676|Noir Nacré|#111317|1990|2026|SYH:300,SDB:40,MAV:15,SFF:645",
        "Renault|D69|Gris Platine|#A3A5A6|1990|2026|GMI:400,SYH:40,BYZ:30,EKM:60,SFF:470",
        "Renault|KNG|Gris Cassiopée|#6B6E72|1990|2026|GMK:270,SYH:110,OKR:15,EKM:55,SFF:550",
        "Renault|NNP|Rouge Flamme|#A80F1A|1990|2026|PKR:370,BRD:60,SDK:50,SFF:520",
        "Dacia|369|Glacier White|#F6F7F5|2007|2025|BYZ:830,SYH:3,MAV:4,SFF:263",
        "Dacia|676|Pearl Black|#111317|1990|2026|SYH:300,SDB:40,MAV:15,SFF:645",
        "Dacia|KNA|Slate Grey|#75787B|1990|2026|GMI:285,SYH:95,OKR:10,EKM:60,SFF:550",
        "Dacia|RPR|Cosmos Blue|#1F3E73|1990|2026|MAV:300,OKM:70,SDM:65,SYH:35,SFF:530",
        "Volkswagen|LB9A|Candy White|#F2F3EC|1990|2026|BYZ:815,OKR:9,SYH:4,SFF:272",
        "Volkswagen|LC9A|Pure White|#F7F8F7|1990|2026|BYZ:835,SYH:3,MAV:2,SFF:260",
        "Volkswagen|LC9X|Deep Black Pearl|#0E1013|1990|2026|KSY:315,SDB:30,SDM:20,SFF:635",
        "Volkswagen|LA7W|Reflex Silver Metalik|#B9BCBE|1990|2026|GMI:440,SYH:18,BYZ:25,EKM:60,SFF:457",
        "Volkswagen|LB7W|Tungsten Silver Metalik|#A9ABA9|2011|2026|GMI:410,SYH:28,OKR:12,EKM:60,SFF:490",
        "Volkswagen|LD7X|Platinum Gray Metalik|#54585C|1990|2026|GMK:240,SYH:145,MAV:14,EKM:50,SFF:551",
        "Volkswagen|LY3D|Tornado Red|#C4121B|1990|2026|PKR:460,KRM:120,SAR:15,SFF:425",
        "Volkswagen|LH5X|Night Blue Metalik|#17243D|1990|2026|MAV:220,SYH:130,SDM:60,EKM:30,SFF:560",
        "Skoda|9P9P|Candy White|#F2F3EC|1990|2026|BYZ:815,OKR:9,SYH:4,SFF:272",
        "Skoda|8E|Brilliant Silver Metalik|#B9BCBE|1990|2026|GMI:440,SYH:18,BYZ:25,EKM:60,SFF:457",
        "Skoda|8T8T|Corrida Red|#B5121B|1990|2026|PKR:440,KRM:135,SYH:5,SFF:430",
        "Skoda|8X8X|Race Blue Metalik|#0F4C9A|1990|2026|MAV:340,OKM:60,SDM:70,EKM:30,SFF:500",
        "Toyota|040|Super White|#F7F8F6|1990|2026|BYZ:835,MAV:3,SFF:262",
        "Toyota|209|Black Sand Pearl|#141519|1990|2026|SYH:305,SDB:45,OKR:10,SFF:640",
        "Toyota|1F7|Classic Silver Metalik|#B6B8B8|1990|2026|GMI:430,SYH:22,BYZ:25,EKM:60,SFF:463",
        "Toyota|1G3|Magnetic Gray Metalik|#5B5E61|1990|2026|GMK:255,SYH:130,OKR:8,EKM:50,SFF:557",
        "Toyota|3R3|Barcelona Red Metalik|#8E1520|1990|2026|BRD:300,PKR:95,GMI:35,SDK:55,SFF:515",
        "Toyota|8T7|Blue Streak Metalik|#1660A8|2008|2026|MAV:325,OKM:50,SDM:60,GMI:30,SFF:535",
        "Ford|Z2|Frozen White|#F3F5F4|2008|2023|BYZ:825,SYH:5,MAV:5,SFF:265",
        "Ford|PN|Panther Black|#121317|1990|2026|KSY:305,SDB:25,MAV:18,SFF:652",
        "Ford|J7|Magnetic Grey Metalik|#55585B|1990|2026|GMK:245,SYH:140,MAV:8,EKM:50,SFF:557",
        "Ford|M6|Moondust Silver Metalik|#B3B5B4|1990|2026|GMI:435,SYH:24,OKR:8,EKM:60,SFF:473",
        "Opel|GAZ|Olympic White|#F4F5F2|1990|2026|BYZ:822,SYH:4,OKR:4,SFF:270",
        "Opel|GAR|Carbon Flash Metalik|#17181C|1990|2026|KSY:290,SDB:40,GMI:18,SFF:652",
        "Opel|GAN|Sovereign Silver Metalik|#B0B3B5|1990|2026|GMI:425,SYH:26,BYZ:22,EKM:60,SFF:467",
        "Peugeot|EWP|Blanc Banquise|#F4F6F5|1990|2026|BYZ:826,SYH:4,MAV:3,SFF:267",
        "Peugeot|KTV|Noir Perla Nera|#131418|1990|2026|SYH:310,SDB:35,SDM:15,SFF:640",
        "Peugeot|EZR|Gris Aluminium|#AEB1B2|1990|2026|GMI:420,SYH:28,BYZ:24,EKM:60,SFF:468",
        "Peugeot|EVL|Gris Platinium|#75777A|1990|2026|GMI:290,SYH:92,OKR:12,EKM:55,SFF:551",
        "Peugeot|KTP|Gris Shark|#4C4F54|1990|2026|GMK:225,SYH:150,MAV:15,EKM:50,SFF:560",
        "Citroen|EWP|Blanc Banquise|#F4F6F5|1990|2026|BYZ:826,SYH:4,MAV:3,SFF:267",
        "Citroen|KTV|Noir Perla Nera|#131418|1990|2026|SYH:310,SDB:35,SDM:15,SFF:640",
        "Citroen|EZR|Gris Aluminium|#AEB1B2|1990|2026|GMI:420,SYH:28,BYZ:24,EKM:60,SFF:468",
        "Citroen|KTP|Gris Shark|#4C4F54|1990|2026|GMK:225,SYH:150,MAV:15,EKM:50,SFF:560",
        "Hyundai|PWT|Polar White|#F5F6F4|1990|2026|BYZ:828,SYH:4,OKR:3,SFF:265",
        "Hyundai|PAE|Phantom Black Metalik|#121316|1990|2026|KSY:300,SDM:22,EKM:25,SFF:653",
        "Hyundai|RHM|Sleek Silver Metalik|#B7B9BB|1990|2026|GMI:438,SYH:20,BYZ:22,EKM:60,SFF:460",
        "Kia|UD|Clear White|#F5F6F5|1990|2026|BYZ:829,SYH:4,MAV:2,SFF:265",
        "Kia|HW2|Deluxe White Pearl|#F1F1EC|1990|2026|BYZ:640,SDB:140,OKR:5,SFF:215",
        "Kia|3D|Bright Silver Metalik|#BABCBD|1990|2026|GMI:445,SYH:17,BYZ:24,EKM:60,SFF:454",
        "Kia|ABP|Aurora Black Pearl|#111215|1990|2026|KSY:308,SDB:38,SDM:12,SFF:642",
        "Kia|9H|Black Cherry Pearl|#2A1519|1990|2026|SYH:240,BRD:110,SDK:45,SFF:605",
        "Honda|NH578|Taffeta White|#F4F4EE|1994|2014|BYZ:820,OKR:7,SYH:4,SFF:269",
        "Honda|NH731P|Crystal Black Pearl|#101114|1990|2026|KSY:310,SDB:35,SDM:18,SFF:637",
        "Honda|NH700M|Alabaster Silver Metalik|#B4B6B7|1990|2026|GMI:432,SYH:23,BYZ:25,EKM:60,SFF:460",
        "Honda|NH788P|White Orchid Pearl|#F2F2EE|1990|2026|BYZ:630,SDB:155,OKR:4,SFF:211",
        "Honda|NH797M|Modern Steel Metalik|#54575B|1990|2026|GMK:242,SYH:142,MAV:10,EKM:50,SFF:556",
        "Honda|B593M|Brilliant Sporty Blue Metalik|#15479A|1990|2026|MAV:335,OKM:55,SDM:65,EKM:30,SFF:515"
    };

    public static void Ekle(SqliteConnection baglanti, SqliteTransaction islem)
    {
        UrunleriEkle(baglanti, islem);
        ModelleriEkle(baglanti, islem);
        RenkleriEkle(baglanti, islem, Renkler);
    }

    /// <summary>Kısaltmanın iki boya markasındaki ürün numaraları.</summary>
    internal static string[] UrunNumaralari(string kisaltma)
    {
        foreach (string satir in Urunler)
        {
            string[] alan = satir.Split('|');
            if (alan[0] == kisaltma)
            {
                return new string[] { alan[1], alan[3] };
            }
        }
        throw new ArgumentException("Ürün kısaltması kayıtlı değil: " + kisaltma, nameof(kisaltma));
    }

    /// <summary>Uygulamayla gelen katalogdaki sorunları listeler; sorun yoksa liste boştur.</summary>
    internal static List<string> Denetle()
    {
        return VeriDenetimi.Denetle(Urunler, Modeller, Renkler);
    }

    /// <summary>
    /// INSERT ... SELECT aranan kaydı bulamazsa hata vermeden hiçbir şey eklemez; bunu hataya çevirir.
    /// </summary>
    private static void TekSatirOlmali(int eklenen, string kayit)
    {
        if (eklenen != 1)
        {
            throw new InvalidOperationException("Katalog kaydı eklenemedi: " + kayit);
        }
    }

    private static void UrunleriEkle(SqliteConnection baglanti, SqliteTransaction islem)
    {
        foreach (string boya in new string[] { Standox, Duxone })
        {
            Veritabani.Calistir(baglanti, islem,
                "INSERT INTO BoyaMarkalari (Ad) VALUES ($ad)", ("$ad", boya));
        }

        foreach (string satir in Urunler)
        {
            string[] alan = satir.Split('|');
            UrunEkle(baglanti, islem, Standox, alan[1], alan[2]);
            UrunEkle(baglanti, islem, Duxone, alan[3], alan[4]);
        }
    }

    private static void UrunEkle(
        SqliteConnection baglanti, SqliteTransaction islem, string boya, string numara, string ad)
    {
        Veritabani.Calistir(baglanti, islem,
            @"INSERT INTO BoyaUrunleri (BoyaMarkaId, Numara, Ad)
              SELECT Id, $numara, $ad FROM BoyaMarkalari WHERE Ad = $boya",
            ("$numara", numara), ("$ad", ad), ("$boya", boya));
    }

    private static void ModelleriEkle(SqliteConnection baglanti, SqliteTransaction islem)
    {
        foreach (string satir in Modeller)
        {
            string[] alan = satir.Split('|');
            Veritabani.Calistir(baglanti, islem,
                "INSERT INTO Markalar (Ad) VALUES ($ad)", ("$ad", alan[0]));

            foreach (string model in alan[1].Split(','))
            {
                string[] parca = model.Split(':');
                string[] yillar = parca[1].Split('-');
                Veritabani.Calistir(baglanti, islem,
                    @"INSERT INTO AracModelleri (MarkaId, Ad, BaslangicYili, BitisYili)
                      SELECT Id, $ad, $bas, $bit FROM Markalar WHERE Ad = $marka",
                    ("$marka", alan[0]), ("$ad", parca[0]),
                    ("$bas", int.Parse(yillar[0])), ("$bit", int.Parse(yillar[1])));
            }
        }
    }

    internal static void RenkleriEkle(SqliteConnection baglanti, SqliteTransaction islem, string[] renkler)
    {
        Dictionary<string, string[]> urunler = new Dictionary<string, string[]>();
        foreach (string satir in Urunler)
        {
            string[] alan = satir.Split('|');
            urunler.Add(alan[0], new string[] { alan[1], alan[3] });
        }

        foreach (string satir in renkler)
        {
            string[] alan = satir.Split('|');
            int eklenen = Veritabani.Calistir(baglanti, islem,
                @"INSERT INTO Renkler (MarkaId, Kod, Ad, HexRenk, BaslangicYili, BitisYili)
                  SELECT Id, $kod, $ad, $hex, $bas, $bit FROM Markalar WHERE Ad = $marka",
                ("$marka", alan[0]), ("$kod", alan[1]), ("$ad", alan[2]), ("$hex", alan[3]),
                ("$bas", int.Parse(alan[4])), ("$bit", int.Parse(alan[5])));
            TekSatirOlmali(eklenen, alan[0] + " " + alan[1]);

            foreach (string bilesen in alan[6].Split(','))
            {
                string[] parca = bilesen.Split(':');
                foreach (string numara in urunler[parca[0]])
                {
                    eklenen = Veritabani.Calistir(baglanti, islem,
                        @"INSERT INTO FormulSatirlari (RenkId, UrunId, LitreBasinaGram)
                          SELECT r.Id, u.Id, $gram FROM Renkler r
                          JOIN Markalar m ON m.Id = r.MarkaId
                          JOIN BoyaUrunleri u ON u.Numara = $numara
                          WHERE m.Ad = $marka AND r.Kod = $kod",
                        ("$marka", alan[0]), ("$kod", alan[1]),
                        ("$numara", numara), ("$gram", int.Parse(parca[1])));
                    TekSatirOlmali(eklenen, alan[0] + " " + alan[1] + " formülü, " + numara);
                }
            }
        }
    }
}
