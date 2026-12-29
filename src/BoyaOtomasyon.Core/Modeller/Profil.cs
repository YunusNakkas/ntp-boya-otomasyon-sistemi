namespace BoyaOtomasyon.Core.Modeller;

/// <summary>Kullanıcının kişisel ve bayi bilgileri. Doldurulmamış alanlar boş metindir.</summary>
public class Profil
{
    public string AdSoyad { get; set; } = "";
    /// <summary>Giriş adıdır; profil kaydedilirken değiştirilmez.</summary>
    public string KullaniciAdi { get; set; } = "";
    public string Gorev { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Eposta { get; set; } = "";

    public string BayiAdi { get; set; } = "";
    public string BayiKodu { get; set; } = "";
    /// <summary>Bayisi olunan marka, örn. Standox.</summary>
    public string BayiMarkasi { get; set; } = "";
    public string VergiDairesi { get; set; } = "";
    public string VergiNo { get; set; } = "";
    public string Il { get; set; } = "";
    public string Ilce { get; set; } = "";
    public string Adres { get; set; } = "";
}