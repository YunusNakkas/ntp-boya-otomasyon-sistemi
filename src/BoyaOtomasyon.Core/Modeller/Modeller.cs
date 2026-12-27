namespace BoyaOtomasyon.Core.Modeller;

public class Kullanici
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string KullaniciAdi { get; set; } = "";
}

public class IslemSonucu
{
    public bool Basarili { get; set; }
    public string Mesaj { get; set; } = "";
}

public class Marka
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
}

public class AracModeli
{
    public int Id { get; set; }
    public int MarkaId { get; set; }
    public string Ad { get; set; } = "";
    public int BaslangicYili { get; set; }
    public int BitisYili { get; set; }
}

public class Renk
{
    public int Id { get; set; }
    public string Kod { get; set; } = "";
    public string Ad { get; set; } = "";

    /// <summary>Ekran önizlemesi için yaklaşık renk, örn. #FFFFFF.</summary>
    public string HexRenk { get; set; } = "";
}

public class KarisimSatiri
{
    public string BilesenKodu { get; set; } = "";
    public string BilesenAdi { get; set; } = "";
    public decimal Gram { get; set; }
}
