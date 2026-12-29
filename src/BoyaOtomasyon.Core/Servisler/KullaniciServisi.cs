using System.Security.Cryptography;
using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

public class KullaniciServisi
{
    public const int EnAzParolaUzunlugu = 6;

    private const int TekrarSayisi = 210000;
    private const int OzetUzunlugu = 32;
    private const int BenzersizlikHatasi = 2067;

    private readonly Veritabani _veritabani;

    public KullaniciServisi(Veritabani veritabani)
    {
        _veritabani = veritabani;
    }

    public IslemSonucu UyeOl(string adSoyad, string kullaniciAdi, string parola)
    {
        string temizAdSoyad = (adSoyad ?? "").Trim();
        string temizKullaniciAdi = Duzenle(kullaniciAdi);

        if (temizAdSoyad.Length == 0)
        {
            return Sonuc(false, "Ad soyad boş bırakılamaz.");
        }
        if (temizKullaniciAdi.Length < 3)
        {
            return Sonuc(false, "Kullanıcı adı en az 3 karakter olmalıdır.");
        }
        if (parola == null || parola.Length < EnAzParolaUzunlugu)
        {
            return Sonuc(false, "Parola en az " + EnAzParolaUzunlugu + " karakter olmalıdır.");
        }

        byte[] tuz = RandomNumberGenerator.GetBytes(16);
        byte[] ozet = OzetHesapla(parola, tuz);

        try
        {
            using SqliteConnection baglanti = _veritabani.BaglantiAc();
            Veritabani.Calistir(baglanti, null,
                @"INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, ParolaOzeti, ParolaTuzu)
                  VALUES ($adSoyad, $kullaniciAdi, $ozet, $tuz)",
                ("$adSoyad", temizAdSoyad), ("$kullaniciAdi", temizKullaniciAdi),
                ("$ozet", ozet), ("$tuz", tuz));
        }
        catch (SqliteException hata) when (hata.SqliteExtendedErrorCode == BenzersizlikHatasi)
        {
            return Sonuc(false, "Bu kullanıcı adı zaten alınmış.");
        }

        return Sonuc(true, "Üyelik oluşturuldu. Giriş yapabilirsiniz.");
    }

    public Kullanici? GirisYap(string kullaniciAdi, string parola)
    {
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText =
            "SELECT Id, AdSoyad, KullaniciAdi, ParolaOzeti, ParolaTuzu FROM Kullanicilar WHERE KullaniciAdi = $ad";
        komut.Parameters.AddWithValue("$ad", Duzenle(kullaniciAdi));

        using SqliteDataReader okuyucu = komut.ExecuteReader();
        if (!okuyucu.Read())
        {
            return null;
        }

        byte[] kayitliOzet = okuyucu.GetFieldValue<byte[]>(3);
        byte[] tuz = okuyucu.GetFieldValue<byte[]>(4);
        byte[] girilenOzet = OzetHesapla(parola ?? "", tuz);
        if (!CryptographicOperations.FixedTimeEquals(kayitliOzet, girilenOzet))
        {
            return null;
        }

        Kullanici kullanici = new Kullanici();
        kullanici.Id = okuyucu.GetInt32(0);
        kullanici.AdSoyad = okuyucu.GetString(1);
        kullanici.KullaniciAdi = okuyucu.GetString(2);
        return kullanici;
    }

    public IslemSonucu ParolaDegistir(int kullaniciId, string eskiParola, string yeniParola)
    {
        if (yeniParola == null || yeniParola.Length < EnAzParolaUzunlugu)
        {
            return Sonuc(false, "Yeni parola en az " + EnAzParolaUzunlugu + " karakter olmalıdır.");
        }

        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        byte[] eskiTuz;
        byte[] eskiOzet;
        using (SqliteCommand sorgu = baglanti.CreateCommand())
        {
            sorgu.CommandText = "SELECT ParolaTuzu, ParolaOzeti FROM Kullanicilar WHERE Id = $id";
            sorgu.Parameters.AddWithValue("$id", kullaniciId);
            using SqliteDataReader satir = sorgu.ExecuteReader();
            if (!satir.Read())
            {
                return Sonuc(false, "Kullanıcı bulunamadı. Yeniden giriş yapın.");
            }
            eskiTuz = satir.GetFieldValue<byte[]>(0);
            eskiOzet = satir.GetFieldValue<byte[]>(1);
        }

        if (!CryptographicOperations.FixedTimeEquals(eskiOzet, OzetHesapla(eskiParola ?? "", eskiTuz)))
        {
            return Sonuc(false, "Mevcut parolanızı kontrol edip tekrar deneyin.");
        }

        byte[] yeniTuz = RandomNumberGenerator.GetBytes(16);
        using SqliteCommand guncelle = baglanti.CreateCommand();
        // Doğrulama sırasında başka bir oturumda değişen parolayı ezme.
        guncelle.CommandText = @"UPDATE Kullanicilar SET ParolaTuzu = $tuz, ParolaOzeti = $ozet
                                 WHERE Id = $id AND ParolaOzeti = $eskiOzet";
        guncelle.Parameters.AddWithValue("$id", kullaniciId);
        guncelle.Parameters.AddWithValue("$eskiOzet", eskiOzet);
        guncelle.Parameters.AddWithValue("$tuz", yeniTuz);
        guncelle.Parameters.AddWithValue("$ozet", OzetHesapla(yeniParola, yeniTuz));
        if (guncelle.ExecuteNonQuery() != 1)
        {
            return Sonuc(false, "Parola değişti. Mevcut parolanızla tekrar deneyin.");
        }
        return Sonuc(true, "Parolanız değiştirildi.");
    }

    private static string Duzenle(string kullaniciAdi)
    {
        return (kullaniciAdi ?? "").Trim().ToLowerInvariant();
    }

    private static byte[] OzetHesapla(string parola, byte[] tuz)
    {
        return Rfc2898DeriveBytes.Pbkdf2(parola, tuz, TekrarSayisi, HashAlgorithmName.SHA256, OzetUzunlugu);
    }

    private static IslemSonucu Sonuc(bool basarili, string mesaj)
    {
        IslemSonucu sonuc = new IslemSonucu();
        sonuc.Basarili = basarili;
        sonuc.Mesaj = mesaj;
        return sonuc;
    }
}
