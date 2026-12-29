namespace BoyaOtomasyon.Core.Modeller;

/// <summary>Özet sayfasının verisi. İptal edilen satışlar hiçbir toplama girmez.</summary>
public class Ozet
{
    /// <summary>Ayın KDV dahil satış toplamı.</summary>
    public decimal Satis { get; set; }
    /// <summary>Bir önceki ayın tamamının KDV dahil satış toplamı.</summary>
    public decimal OncekiAySatis { get; set; }
    /// <summary>Ayın KDV hariç kârı (Satis.Kar toplamı).</summary>
    public decimal Kar { get; set; }
    public int Adet { get; set; }
    /// <summary>Ayın her günü için bir kayıt; satış olmayan günler sıfırdır.</summary>
    public List<GunlukSatis> Gunler { get; set; } = new List<GunlukSatis>();
    /// <summary>Litreye göre çoktan aza en fazla 5 renk; kalanlar "Diğer" adıyla sonda toplanır.</summary>
    public List<RenkPayi> Renkler { get; set; } = new List<RenkPayi>();
    /// <summary>Tarihten bağımsız en yeni 8 satış, yeniden eskiye.</summary>
    public List<Satis> SonSatislar { get; set; } = new List<Satis>();
    /// <summary>Bütün boya markalarında uyarı sınırına inen boyalar.</summary>
    public List<StokKalemi> AzalanBoyalar { get; set; } = new List<StokKalemi>();
}

public class GunlukSatis
{
    public DateTime Gun { get; set; }
    public decimal Tutar { get; set; }
}

public class RenkPayi
{
    /// <summary>"040 - Super White" biçiminde; toplanan kalanlar için "Diğer".</summary>
    public string Renk { get; set; } = "";
    public decimal Litre { get; set; }
    /// <summary>Katalogdaki önizleme rengi (#RRGGBB); bilinmiyorsa boş, uydurulmaz.</summary>
    public string HexRenk { get; set; } = "";
}