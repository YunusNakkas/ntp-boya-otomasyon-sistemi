using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

public class YedekServisi
{
    private readonly Veritabani _db;

    public YedekServisi(Veritabani db)
    {
        _db = db;
    }

    public IslemSonucu Yedekle(string dosyaYolu)
    {
        try
        {
            using var kaynak = _db.BaglantiAc();
            string hedef = Path.GetFullPath(dosyaYolu);
            if (AyniDosya(kaynak, hedef))
            {
                return Sonuc(false, "Yedek için ana veritabanından farklı bir dosya seçin.");
            }
            YedekYaz(kaynak, hedef);
            return Sonuc(true, "Yedek kaydedildi.");
        }
        catch (Exception hata) when (DosyaHatasi(hata))
        {
            return Sonuc(false, "Yedek oluşturulamadı. Klasörü ve yazma iznini kontrol edin.");
        }
    }

    public IslemSonucu GeriYukle(string dosyaYolu)
    {
        try
        {
            using var hedef = _db.BaglantiAc();
            string yol = Path.GetFullPath(dosyaYolu);
            if (AyniDosya(hedef, yol))
            {
                return Sonuc(false, "Geri yüklemek için ayrı bir yedek dosyası seçin.");
            }

            // Denetlenen görüntü ile geri yüklenen görüntü aynı olmalı.
            using var goruntu = new SqliteConnection("Data Source=:memory:");
            goruntu.Open();
            using (var kaynak = Ac(yol, SqliteOpenMode.ReadOnly))
            {
                kaynak.BackupDatabase(goruntu);
            }
            if (!Gecerli(goruntu))
            {
                return Sonuc(false, "Geçerli bir Boya Otomasyon yedeği seçin.");
            }

            string koruma = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(hedef.DataSource))!,
                "geri-yukleme-oncesi-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff") + ".db");
            YedekYaz(hedef, koruma);
            goruntu.BackupDatabase(hedef);
            try
            {
                _db.Hazirla();
            }
            catch (Exception)
            {
                try
                {
                    using var onceki = Ac(koruma, SqliteOpenMode.ReadOnly);
                    onceki.BackupDatabase(hedef);
                    return Sonuc(false, "Yedek açılamadı. Önceki veriler geri alındı.");
                }
                catch (Exception hata) when (DosyaHatasi(hata))
                {
                    return Sonuc(false, "Önceki veriler otomatik yüklenemedi. Koruma yedeği\n" + koruma);
                }
            }
            return Sonuc(true, "Yedek geri yüklendi. Önceki verilerin yedeği\n" + koruma);
        }
        catch (Exception hata) when (DosyaHatasi(hata))
        {
            return Sonuc(false, "Geri yükleme başarısız. Yedek dosyasını ve klasör izinlerini kontrol edin.");
        }
    }

    private static bool AyniDosya(SqliteConnection db, string yol)
    {
        return string.Equals(Path.GetFullPath(db.DataSource), yol, StringComparison.OrdinalIgnoreCase);
    }

    private static SqliteConnection Ac(string yol, SqliteOpenMode mod)
    {
        var ayarlar = new SqliteConnectionStringBuilder { DataSource = yol, Mode = mod, Pooling = false };
        var baglanti = new SqliteConnection(ayarlar.ToString());
        baglanti.Open();
        return baglanti;
    }

    private static void YedekYaz(SqliteConnection kaynak, string yol)
    {
        string gecici = yol + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var hedef = Ac(gecici, SqliteOpenMode.ReadWriteCreate))
            {
                kaynak.BackupDatabase(hedef);
                if (!Gecerli(hedef))
                {
                    throw new IOException("Yedek doğrulanamadı.");
                }
            }
            File.Move(gecici, yol, true);
        }
        finally
        {
            File.Delete(gecici);
        }
    }

    private static bool Gecerli(SqliteConnection db)
    {
        using var komut = db.CreateCommand();
        komut.CommandText = "PRAGMA integrity_check";
        if (!Equals(komut.ExecuteScalar(), "ok"))
        {
            return false;
        }
        komut.CommandText = @"SELECT COUNT(*) FROM sqlite_master WHERE type='table'
                              AND name IN ('Kullanicilar', 'Markalar')";
        if (Convert.ToInt32(komut.ExecuteScalar()) != 2)
        {
            return false;
        }
        komut.CommandText = "SELECT Id, AdSoyad, KullaniciAdi, ParolaOzeti, ParolaTuzu FROM Kullanicilar LIMIT 0";
        komut.ExecuteNonQuery();
        return true;
    }

    private static bool DosyaHatasi(Exception hata)
    {
        return hata is SqliteException or IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException;
    }

    private static IslemSonucu Sonuc(bool basarili, string mesaj)
    {
        return new IslemSonucu { Basarili = basarili, Mesaj = mesaj };
    }
}
