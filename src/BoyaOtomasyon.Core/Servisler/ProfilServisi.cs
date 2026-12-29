using BoyaOtomasyon.Core.Modeller;
using BoyaOtomasyon.Core.Veri;
using Microsoft.Data.Sqlite;

namespace BoyaOtomasyon.Core.Servisler;

public class ProfilServisi
{
    private readonly Veritabani _veritabani;

    public ProfilServisi(Veritabani veritabani)
    {
        _veritabani = veritabani;
    }

    /// <summary>Profili hiç kaydedilmemiş kullanıcıda yalnızca ad soyad ve kullanıcı adı dolu gelir.</summary>
    public Profil Getir(int kullaniciId)
    {
        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText =
            @"SELECT k.AdSoyad, k.KullaniciAdi,
                     COALESCE(p.Gorev, ''), COALESCE(p.Telefon, ''), COALESCE(p.Eposta, ''),
                     COALESCE(p.BayiAdi, ''), COALESCE(p.BayiKodu, ''), COALESCE(p.BayiMarkasi, ''),
                     COALESCE(p.VergiDairesi, ''), COALESCE(p.VergiNo, ''),
                     COALESCE(p.Il, ''), COALESCE(p.Ilce, ''), COALESCE(p.Adres, '')
              FROM Kullanicilar k LEFT JOIN Profiller p ON p.KullaniciId = k.Id
              WHERE k.Id = $id";
        komut.Parameters.AddWithValue("$id", kullaniciId);

        Profil profil = new Profil();
        using SqliteDataReader okuyucu = komut.ExecuteReader();
        if (okuyucu.Read())
        {
            profil.AdSoyad = okuyucu.GetString(0);
            profil.KullaniciAdi = okuyucu.GetString(1);
            profil.Gorev = okuyucu.GetString(2);
            profil.Telefon = okuyucu.GetString(3);
            profil.Eposta = okuyucu.GetString(4);
            profil.BayiAdi = okuyucu.GetString(5);
            profil.BayiKodu = okuyucu.GetString(6);
            profil.BayiMarkasi = okuyucu.GetString(7);
            profil.VergiDairesi = okuyucu.GetString(8);
            profil.VergiNo = okuyucu.GetString(9);
            profil.Il = okuyucu.GetString(10);
            profil.Ilce = okuyucu.GetString(11);
            profil.Adres = okuyucu.GetString(12);
        }
        return profil;
    }

    /// <summary>Ad soyad zorunludur; diğer alanlar boş olabilir ama doluysa biçimi denetlenir.</summary>
    public IslemSonucu Kaydet(int kullaniciId, Profil profil)
    {
        string hata = Denetle(profil);
        if (hata.Length > 0)
        {
            return Sonuc(false, hata);
        }

        using SqliteConnection baglanti = _veritabani.BaglantiAc();
        using SqliteTransaction islem = baglanti.BeginTransaction();
        int etkilenen = Veritabani.Calistir(baglanti, islem,
            "UPDATE Kullanicilar SET AdSoyad = $adSoyad WHERE Id = $id",
            ("$adSoyad", profil.AdSoyad.Trim()), ("$id", kullaniciId));
        if (etkilenen == 0)
        {
            return Sonuc(false, "Kullanıcı bulunamadı.");
        }

        Veritabani.Calistir(baglanti, islem,
            @"INSERT OR REPLACE INTO Profiller
                  (KullaniciId, Gorev, Telefon, Eposta, BayiAdi, BayiKodu, BayiMarkasi,
                   VergiDairesi, VergiNo, Il, Ilce, Adres)
              VALUES ($id, $gorev, $telefon, $eposta, $bayiAdi, $bayiKodu, $bayiMarkasi,
                      $vergiDairesi, $vergiNo, $il, $ilce, $adres)",
            ("$id", kullaniciId), ("$gorev", profil.Gorev.Trim()), ("$telefon", profil.Telefon.Trim()),
            ("$eposta", profil.Eposta.Trim()), ("$bayiAdi", profil.BayiAdi.Trim()),
            ("$bayiKodu", profil.BayiKodu.Trim()), ("$bayiMarkasi", profil.BayiMarkasi.Trim()),
            ("$vergiDairesi", profil.VergiDairesi.Trim()), ("$vergiNo", profil.VergiNo.Trim()),
            ("$il", profil.Il.Trim()), ("$ilce", profil.Ilce.Trim()), ("$adres", profil.Adres.Trim()));
        islem.Commit();
        return Sonuc(true, "Profil kaydedildi.");
    }

    private static string Denetle(Profil profil)
    {
        if (profil.AdSoyad.Trim().Length == 0)
        {
            return "Ad soyad boş bırakılamaz.";
        }

        string telefon = profil.Telefon.Trim();
        if (telefon.Length > 0 && !TelefonGecerli(telefon))
        {
            return "Telefonu alan koduyla yazın. Örnek: 0212 555 00 00";
        }

        string eposta = profil.Eposta.Trim();
        if (eposta.Length > 0 && !EpostaGecerli(eposta))
        {
            return "E-posta adresi geçerli değil. Örnek: ad@firma.com";
        }

        string vergiNo = profil.VergiNo.Trim();
        if (vergiNo.Length > 0 && (!SadeceRakam(vergiNo) || (vergiNo.Length != 10 && vergiNo.Length != 11)))
        {
            return "Vergi numarası 10 haneli olmalıdır. Şahıs firmasında 11 haneli kimlik numarası yazılabilir.";
        }
        return "";
    }

    private static bool TelefonGecerli(string telefon)
    {
        int rakam = 0;
        foreach (char harf in telefon)
        {
            if (harf >= '0' && harf <= '9')
            {
                rakam++;
            }
            else if (" ()+-".IndexOf(harf) < 0)
            {
                return false;
            }
        }
        return rakam >= 10 && rakam <= 13;
    }

    private static bool EpostaGecerli(string eposta)
    {
        int isaret = eposta.IndexOf('@');
        int nokta = eposta.LastIndexOf('.');
        return isaret > 0 && isaret == eposta.LastIndexOf('@') && nokta > isaret + 1
            && nokta < eposta.Length - 1 && !eposta.Contains(' ');
    }

    private static bool SadeceRakam(string metin)
    {
        foreach (char harf in metin)
        {
            if (harf < '0' || harf > '9')
            {
                return false;
            }
        }
        return true;
    }

    private static IslemSonucu Sonuc(bool basarili, string mesaj)
    {
        IslemSonucu sonuc = new IslemSonucu();
        sonuc.Basarili = basarili;
        sonuc.Mesaj = mesaj;
        return sonuc;
    }
}