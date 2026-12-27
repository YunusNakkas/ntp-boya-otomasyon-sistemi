using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Veri;

/// <summary>
/// Ödev için örnek veriler. Kodlar, yıllar ve formüller üretici verisi değildir;
/// gerçek boya karışımında kullanılmadan önce doğrulanmalıdır.
/// </summary>
internal static class OrnekVeri
{
    // Kod | Ad
    private static readonly string[] Bilesenler =
    {
        "BYZ|Beyaz",
        "SYH|Siyah",
        "MAV|Mavi",
        "KRM|Kırmızı",
        "SAR|Sarı",
        "GMS|Gümüş Metalik",
        "SDF|Sedef",
        "BGL|Bağlayıcı"
    };

    // Marka | Model | Başlangıç yılı | Bitiş yılı
    private static readonly string[] Modeller =
    {
        "Fiat|Egea|2015|2026",
        "Fiat|Linea|2007|2016",
        "Fiat|Doblo|2010|2022",
        "Renault|Clio|2012|2026",
        "Renault|Megane|2008|2026",
        "Renault|Symbol|2008|2020",
        "Volkswagen|Golf|2008|2026",
        "Volkswagen|Passat|2010|2024",
        "Volkswagen|Polo|2009|2026",
        "Toyota|Corolla|2007|2026",
        "Toyota|Yaris|2011|2026",
        "Toyota|C-HR|2016|2026",
        "Ford|Focus|2008|2025",
        "Ford|Fiesta|2008|2023",
        "Ford|Courier|2014|2026"
    };

    // Marka | Kod | Ad | Hex | Başlangıç | Bitiş | 1 litre formülü (gram)
    private static readonly string[] Renkler =
    {
        "Fiat|249|Beyaz|#F4F5F0|2007|2026|BYZ:820,SYH:4,SAR:6,BGL:270",
        "Fiat|876|Siyah|#15161A|2007|2026|SYH:310,MAV:25,SDF:45,BGL:600",
        "Fiat|695|Gri Metalik|#7D8084|2007|2026|GMS:330,SYH:85,BYZ:40,BGL:545",
        "Fiat|176|Kırmızı|#B3141C|2012|2026|KRM:430,SAR:35,SYH:10,BGL:535",
        "Renault|369|Buzul Beyazı|#F6F7F5|2007|2026|BYZ:830,SYH:3,MAV:4,BGL:265",
        "Renault|676|İnci Siyahı|#111317|2007|2026|SYH:300,SDF:70,MAV:15,BGL:605",
        "Renault|D69|Platin Gri|#A3A5A6|2007|2026|GMS:410,SYH:40,BYZ:60,BGL:490",
        "Renault|NNP|Alev Kırmızısı|#A80F1A|2012|2026|KRM:445,SDF:40,SAR:20,BGL:505",
        "Volkswagen|LB9A|Şeker Beyazı|#F2F3EC|2007|2026|BYZ:815,SAR:9,SYH:4,BGL:272",
        "Volkswagen|LC9X|Derin Siyah|#0E1013|2007|2026|SYH:315,SDF:60,BGL:610",
        "Volkswagen|LA7W|Refleks Gümüş|#B9BCBE|2007|2026|GMS:450,SYH:18,BYZ:55,BGL:475",
        "Volkswagen|LH5X|Atlantik Mavisi|#1E3450|2013|2026|MAV:340,SYH:95,SDF:50,BGL:515",
        "Toyota|040|Süper Beyaz|#F7F8F6|2007|2026|BYZ:835,MAV:3,BGL:262",
        "Toyota|202|Siyah|#101114|2007|2026|SYH:325,MAV:12,BGL:640",
        "Toyota|1F7|Gümüş Metalik|#B6B8B8|2007|2026|GMS:440,SYH:22,BYZ:50,BGL:485",
        "Toyota|3R3|Kırmızı Metalik|#8E1520|2007|2026|KRM:400,GMS:55,SYH:25,BGL:520",
        "Ford|Z2|Buz Beyazı|#F3F5F4|2007|2026|BYZ:825,SYH:5,MAV:5,BGL:266",
        "Ford|G1|Mutlak Siyah|#121317|2007|2026|SYH:305,SDF:65,MAV:20,BGL:600",
        "Ford|UX|Külçe Gümüş|#AEB1B3|2007|2026|GMS:435,SYH:28,BYZ:45,BGL:487",
        "Ford|RR|Yakut Kırmızısı|#7F1420|2012|2026|KRM:410,SDF:60,SYH:30,BGL:500"
    };

    public static void Ekle(SqliteConnection baglanti, SqliteTransaction islem)
    {
        foreach (string satir in Bilesenler)
        {
            string[] alan = satir.Split('|');
            Veritabani.Calistir(baglanti, islem,
                "INSERT INTO Bilesenler (Kod, Ad) VALUES ($kod, $ad)",
                ("$kod", alan[0]), ("$ad", alan[1]));
        }

        foreach (string satir in Modeller)
        {
            string[] alan = satir.Split('|');
            Veritabani.Calistir(baglanti, islem,
                "INSERT OR IGNORE INTO Markalar (Ad) VALUES ($ad)",
                ("$ad", alan[0]));
            Veritabani.Calistir(baglanti, islem,
                @"INSERT INTO AracModelleri (MarkaId, Ad, BaslangicYili, BitisYili)
                  SELECT Id, $ad, $bas, $bit FROM Markalar WHERE Ad = $marka",
                ("$marka", alan[0]), ("$ad", alan[1]),
                ("$bas", int.Parse(alan[2])), ("$bit", int.Parse(alan[3])));
        }

        foreach (string satir in Renkler)
        {
            string[] alan = satir.Split('|');
            Veritabani.Calistir(baglanti, islem,
                @"INSERT INTO Renkler (MarkaId, Kod, Ad, HexRenk, BaslangicYili, BitisYili)
                  SELECT Id, $kod, $ad, $hex, $bas, $bit FROM Markalar WHERE Ad = $marka",
                ("$marka", alan[0]), ("$kod", alan[1]), ("$ad", alan[2]), ("$hex", alan[3]),
                ("$bas", int.Parse(alan[4])), ("$bit", int.Parse(alan[5])));

            foreach (string bilesen in alan[6].Split(','))
            {
                string[] parca = bilesen.Split(':');
                Veritabani.Calistir(baglanti, islem,
                    @"INSERT INTO FormulSatirlari (RenkId, BilesenKodu, LitreBasinaGram)
                      SELECT r.Id, $bilesen, $gram FROM Renkler r
                      JOIN Markalar m ON m.Id = r.MarkaId
                      WHERE m.Ad = $marka AND r.Kod = $kod",
                    ("$marka", alan[0]), ("$kod", alan[1]),
                    ("$bilesen", parca[0]), ("$gram", int.Parse(parca[1])));
            }
        }
    }
}
