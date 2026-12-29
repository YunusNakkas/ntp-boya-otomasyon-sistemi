namespace BoyaOtomasyon.Core.Modeller;

/// <summary>Hesap geçmişindeki bir karışımın satışı.</summary>
public class Satis
{
    public int Id { get; set; }
    public int HesapId { get; set; }
    /// <summary>Müşteri seçilmediyse veya sonradan silindiyse null.</summary>
    public int? AracId { get; set; }
    public DateTime Tarih { get; set; }
    /// <summary>KDV hariç, TL.</summary>
    public decimal Maliyet { get; set; }
    /// <summary>Yüzde, örn. 20.</summary>
    public decimal KdvOrani { get; set; }
    /// <summary>Müşterinin ödediği KDV dahil tutar, TL.</summary>
    public decimal Fiyat { get; set; }
    public bool StokDustu { get; set; }
    public bool Iptal { get; set; }

    // Aşağıdakiler listelemede doldurulur, kaydederken okunmaz.
    public string Plaka { get; set; } = "";
    public string Musteri { get; set; } = "";
    public string Arac { get; set; } = "";
    public string Renk { get; set; } = "";
    public string BoyaMarkasi { get; set; } = "";
    public decimal Litre { get; set; }
    public bool KendiTarifi { get; set; }

    /// <summary>KDV hariç kâr.</summary>
    public decimal Kar
    {
        get { return Math.Round(Fiyat / (1 + KdvOrani / 100), 2, MidpointRounding.AwayFromZero) - Maliyet; }
    }

    public string Durum
    {
        get { return Iptal ? "İptal" : "Satıldı"; }
    }
}

public class SatisOranlari
{
    public decimal Kar { get; set; }
    public decimal Kdv { get; set; } = 20;
}