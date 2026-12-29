using System.Globalization;
using System.Text;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

public class MusteriServisi
{
    private readonly Veritabani _db;
    private static readonly CompareInfo Turkce = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

    public MusteriServisi(Veritabani db)
    {
        _db = db;
    }

    public static string PlakaDuzenle(string plaka)
    {
        var sonuc = new StringBuilder();
        foreach (char c in plaka ?? "")
        {
            if (c != '-' && !char.IsWhiteSpace(c))
            {
                sonuc.Append(c == 'ı' ? 'I' : char.ToUpperInvariant(c));
            }
        }
        return sonuc.ToString();
    }

    private static string Rakamlar(string metin)
    {
        return new string(metin.Where(char.IsDigit).ToArray());
    }

    public List<MusteriAraci> Ara(string metin)
    {
        string arama = (metin ?? "").Trim();
        string plaka = PlakaDuzenle(arama);
        string numara = arama.Any(char.IsLetter) ? "" : Rakamlar(arama);
        var sonuc = new List<MusteriAraci>();
        using var db = _db.BaglantiAc();
        using var komut = db.CreateCommand();
        komut.CommandText = @"SELECT a.Id, a.MusteriId, m.AdSoyad, m.Telefon, a.Plaka, a.Marka,
            a.Model, a.Yil, a.RenkKodu, a.Aciklama FROM MusteriAraclari a
            JOIN Musteriler m ON m.Id=a.MusteriId ORDER BY a.Plaka";
        using var satir = komut.ExecuteReader();
        while (satir.Read())
        {
            if (arama.Length > 0 &&
                !(plaka.Length > 0 && satir.GetString(4).Contains(plaka)) &&
                !(numara.Length > 0 && Rakamlar(satir.GetString(3)).Contains(numara)) &&
                Turkce.IndexOf(satir.GetString(2), arama, CompareOptions.IgnoreCase) < 0)
            {
                continue;
            }
            sonuc.Add(new MusteriAraci
            {
                Id = satir.GetInt32(0), MusteriId = satir.GetInt32(1),
                AdSoyad = satir.GetString(2), Telefon = satir.GetString(3),
                Plaka = satir.GetString(4), Marka = satir.GetString(5), Model = satir.GetString(6),
                Yil = satir.GetInt32(7), RenkKodu = satir.GetString(8), Aciklama = satir.GetString(9)
            });
        }
        return sonuc;
    }

    public IslemSonucu Kaydet(MusteriAraci arac)
    {
        string plaka = PlakaDuzenle(arac.Plaka);
        if (plaka.Length < 2 || plaka.Length > 15 || !plaka.All(char.IsLetterOrDigit))
        {
            return Hata("Plaka 2 ile 15 harf veya rakamdan oluşmalıdır.");
        }
        if (string.IsNullOrWhiteSpace(arac.AdSoyad))
        {
            return Hata("Müşterinin adını girin.");
        }

        using var db = _db.BaglantiAc();
        using var islem = db.BeginTransaction();
        int musteri = arac.MusteriId;
        if (arac.Id != 0)
        {
            musteri = AracSahibi(db, islem, arac.Id);
            if (musteri == 0 || (arac.MusteriId != 0 && arac.MusteriId != musteri))
            {
                return Hata("Araç bulunamadı. Listeyi yenileyin.");
            }
        }
        if (musteri == 0)
        {
            Veritabani.Calistir(db, islem, "INSERT INTO Musteriler(AdSoyad,Telefon) VALUES($ad,$tel)",
                ("$ad", arac.AdSoyad.Trim()), ("$tel", arac.Telefon.Trim()));
            musteri = SonId(db, islem);
        }
        else if (Veritabani.Calistir(db, islem, "UPDATE Musteriler SET AdSoyad=$ad, Telefon=$tel WHERE Id=$id",
            ("$ad", arac.AdSoyad.Trim()), ("$tel", arac.Telefon.Trim()), ("$id", musteri)) != 1)
        {
            return Hata("Müşteri bulunamadı. Listeyi yenileyin.");
        }

        string sql = arac.Id == 0
            ? @"INSERT INTO MusteriAraclari(MusteriId,Plaka,Marka,Model,Yil,RenkKodu,Aciklama)
                VALUES($m,$p,$marka,$model,$y,$r,$a)"
            : @"UPDATE MusteriAraclari SET Plaka=$p, Marka=$marka, Model=$model, Yil=$y,
                RenkKodu=$r, Aciklama=$a WHERE Id=$id AND MusteriId=$m";
        try
        {
            Veritabani.Calistir(db, islem, sql, ("$m", musteri), ("$id", arac.Id), ("$p", plaka),
                ("$marka", arac.Marka.Trim()), ("$model", arac.Model.Trim()), ("$y", arac.Yil),
                ("$r", arac.RenkKodu.Trim()), ("$a", arac.Aciklama.Trim()));
        }
        catch (SqliteException hata) when (hata.SqliteExtendedErrorCode == 2067)
        {
            return Hata("Bu plaka zaten kayıtlı. Mevcut aracı düzenleyin.");
        }
        int id = arac.Id == 0 ? SonId(db, islem) : arac.Id;
        islem.Commit();
        arac.Id = id;
        arac.MusteriId = musteri;
        arac.Plaka = plaka;
        return new IslemSonucu { Basarili = true, Mesaj = "Araç kaydedildi." };
    }

    public bool Sil(int aracId)
    {
        using var db = _db.BaglantiAc();
        using var islem = db.BeginTransaction();
        int musteri = AracSahibi(db, islem, aracId);
        if (musteri == 0)
        {
            return false;
        }
        Veritabani.Calistir(db, islem, "DELETE FROM MusteriAraclari WHERE Id=$id", ("$id", aracId));
        Veritabani.Calistir(db, islem, @"DELETE FROM Musteriler WHERE Id=$m
            AND NOT EXISTS (SELECT 1 FROM MusteriAraclari WHERE MusteriId=$m)", ("$m", musteri));
        islem.Commit();
        return true;
    }

    private static int AracSahibi(SqliteConnection db, SqliteTransaction islem, int id)
    {
        using var komut = db.CreateCommand();
        komut.Transaction = islem;
        komut.CommandText = "SELECT MusteriId FROM MusteriAraclari WHERE Id=$id";
        komut.Parameters.AddWithValue("$id", id);
        return Convert.ToInt32(komut.ExecuteScalar());
    }

    private static int SonId(SqliteConnection db, SqliteTransaction islem)
    {
        using var komut = db.CreateCommand();
        komut.Transaction = islem;
        komut.CommandText = "SELECT last_insert_rowid()";
        return Convert.ToInt32(komut.ExecuteScalar());
    }

    private static IslemSonucu Hata(string mesaj)
    {
        return new IslemSonucu { Basarili = false, Mesaj = mesaj };
    }
}
